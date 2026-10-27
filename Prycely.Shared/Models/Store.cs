using System.ComponentModel.DataAnnotations;

namespace Prycely.Shared.Models
{
    public class Store
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public Guid CityId { get; set; }
        public City City { get; set; } = null!;

        public ICollection<PriceRecord> Prices { get; set; } = new List<PriceRecord>();
    }
}
