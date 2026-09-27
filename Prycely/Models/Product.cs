using System.ComponentModel.DataAnnotations;

namespace Prycely.Models
{
    public class Product
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(50)]
        public string ExternalId { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Title { get; set; } = string.Empty;

        public Guid? CategoryId { get; set; }
        public Category Category { get; set; } = new Category();

        public ICollection<ProductBarcode> Barcodes { get; set; } = new List<ProductBarcode>();
        public ICollection<PriceRecord> Prices { get; set; } = new List<PriceRecord>();
    }
}
