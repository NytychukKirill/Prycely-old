using System.ComponentModel.DataAnnotations;

namespace Prycely.Models
{
    public class Store
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public Guid CityID { get; set; }
        public City City { get; set; } = new City();

        public ICollection<PriceRecord> Prices { get; set; } = new List<PriceRecord>();
    }
}
