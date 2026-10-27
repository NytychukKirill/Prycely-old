using System.ComponentModel.DataAnnotations;

namespace Prycely.Shared.Models
{
    public class City
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        public ICollection<Store> Stores { get; set; } = new List<Store>();
    }
}
