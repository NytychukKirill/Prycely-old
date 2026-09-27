using System.ComponentModel.DataAnnotations;

namespace Prycely.Models
{
    public class ProductBarcode
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        public Guid ProductId { get; set; }
        public Product Product { get; set; } = new Product();
    }
}
