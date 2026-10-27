using Prycely.Models;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Prycely.Shared.Data;

namespace Prycely.Parser.Services
{
    public class SilpoParserService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly AppDbContext _context;

        private const string PivdenneBranchId = "1edb733f-6c09-67d6-b291-198a97b604e9";
        private const string CityName = "Південне";

        public SilpoParserService(IHttpClientFactory httpClientFactory, AppDbContext context)
        {
            _httpClientFactory = httpClientFactory;
            _context = context;
        }

        public async Task ParsePivdenneCatalogAsync()
        {
            var client = _httpClientFactory.CreateClient("SilpoClient");

            var city = await _context.Cities.FirstOrDefaultAsync(c => c.Name == CityName);
            if (city == null)
            {
                city = new City { Name = CityName };
                _context.Cities.Add(city);
                await _context.SaveChangesAsync();
            }

            var store = await _context.Stores.FirstOrDefaultAsync(s => s.Name == "Silpo" && s.CityId == city.Id);
            if (store == null)
            {
                store = new Store { Name = "Silpo", CityId = city.Id };
                _context.Stores.Add(store);
                await _context.SaveChangesAsync();
            }

            string categoriesUrl = $"https://sf-ecom-api.silpo.ua/v1/branches/{PivdenneBranchId}/categories/tree?deliveryType=SelfPickup";
            var catResponse = await client.GetAsync(categoriesUrl);
            if (!catResponse.IsSuccessStatusCode)
            {
                throw new Exception("Не вдалося завантажити дерево категорій Сільпо.");
            }

            var catJson = await catResponse.Content.ReadAsStringAsync();

            Console.WriteLine($"=== JSON SNIPPET: {catJson.Substring(0, Math.Min(500, catJson.Length))} ===");

            using var catDoc = JsonDocument.Parse(catJson);

            var categoryIds = new List<string>();
            ExtractCategoryIds(catDoc.RootElement, categoryIds);

            Console.WriteLine($"=== ЗНАЙДЕНО КАТЕГОРІЙ: {categoryIds.Count} ===");

            foreach (var categoryId in categoryIds)
            {
                int limit = 50;
                int offset = 0;
                bool hasMore = true;

                while (hasMore)
                {
                    string url = $"https://sf-ecom-api.silpo.ua/v1/uk/branches/{PivdenneBranchId}/products?limit={limit}&offset={offset}&category={categoryId}&deliveryType=SelfPickup";

                    var response = await client.GetAsync(url);
                    if (!response.IsSuccessStatusCode)
                    {
                        break;
                    }

                    var jsonString = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(jsonString);
                    var root = doc.RootElement;

                    var itemsElement = root.TryGetProperty("data", out var dataProp) && dataProp.TryGetProperty("items", out var itemsProp)
                        ? itemsProp
                        : (root.TryGetProperty("items", out var it) ? it : default);

                    if (itemsElement.ValueKind != JsonValueKind.Array)
                    {
                        break;
                    }

                    int count = 0;
                    foreach (var item in itemsElement.EnumerateArray())
                    {
                        count++;
                        string externalId = item.TryGetProperty("externalProductId", out var extId) ? extId.ToString() : "0";
                        string title = item.TryGetProperty("title", out var titleProp) ? titleProp.GetString() ?? "Без назви" : "Без назви";
                        decimal price = item.TryGetProperty("price", out var priceProp) ? priceProp.GetDecimal() : 0;

                        decimal? oldPrice = item.TryGetProperty("oldPrice", out var op) && op.ValueKind != JsonValueKind.Null
                            ? op.GetDecimal()
                            : null;

                        var barcodes = new List<string>();
                        if (item.TryGetProperty("barcodes", out var barcodesElement))
                        {
                            foreach (var b in barcodesElement.EnumerateArray())
                            {
                                var code = b.GetString();
                                if (!string.IsNullOrEmpty(code)) barcodes.Add(code);
                            }
                        }

                        var product = await _context.Products
                            .Include(p => p.Barcodes)
                            .Include(p => p.Prices)
                            .FirstOrDefaultAsync(p => p.ExternalId == externalId);

                        if (product == null)
                        {
                            product = new Product
                            {
                                ExternalId = externalId,
                                Title = title
                            };

                            foreach (var code in barcodes)
                            {
                                bool barcodeExists = await _context.Barcodes.AnyAsync(b => b.Code == code);
                                if (!barcodeExists)
                                {
                                    product.Barcodes.Add(new ProductBarcode { Code = code });
                                }
                            }

                            _context.Products.Add(product);
                            await _context.SaveChangesAsync();
                        }
                        else
                        {
                            product.Title = title;
                        }

                        var priceRecord = product.Prices.FirstOrDefault(p => p.StoreId == store.Id);
                        if (priceRecord == null)
                        {
                            _context.Prices.Add(new PriceRecord
                            {
                                ProductId = product.Id,
                                StoreId = store.Id,
                                CurrentPrice = price,
                                OldPrice = oldPrice,
                                IsAvailable = true,
                                UpdatedAt = DateTime.UtcNow
                            });
                        }
                        else
                        {
                            priceRecord.CurrentPrice = price;
                            priceRecord.OldPrice = oldPrice;
                            priceRecord.UpdatedAt = DateTime.UtcNow;
                            priceRecord.IsAvailable = true;
                        }
                    }

                    await _context.SaveChangesAsync();

                    if (count < limit)
                    {
                        hasMore = false;
                    }
                    else
                    {
                        offset += limit;
                    }
                }
            }
        }

        private void ExtractCategoryIds(JsonElement element, List<string> categoryIds)
        {
            if (element.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in element.EnumerateArray())
                {
                    ExtractCategoryIds(item, categoryIds);
                }
            }
            else if (element.ValueKind == JsonValueKind.Object)
            {
                if (element.TryGetProperty("id", out var idProp) && (idProp.ValueKind == JsonValueKind.String || idProp.ValueKind == JsonValueKind.Number))
                {
                    var val = idProp.ToString();
                    if (!string.IsNullOrEmpty(val) && !categoryIds.Contains(val))
                    {
                        categoryIds.Add(val);
                    }
                }
                else if (element.TryGetProperty("slug", out var slugProp) && slugProp.ValueKind == JsonValueKind.String)
                {
                    var val = slugProp.GetString();
                    if (!string.IsNullOrEmpty(val) && !categoryIds.Contains(val))
                    {
                        categoryIds.Add(val);
                    }
                }

                foreach (var property in element.EnumerateObject())
                {
                    if (property.Value.ValueKind == JsonValueKind.Array || property.Value.ValueKind == JsonValueKind.Object)
                    {
                        ExtractCategoryIds(property.Value, categoryIds);
                    }
                }
            }
        }
    }
}