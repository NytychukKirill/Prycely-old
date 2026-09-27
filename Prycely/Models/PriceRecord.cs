using System.ComponentModel.DataAnnotations.Schema;

namespace Prycely.Models
{
    public class PriceRecord
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Column(TypeName = "decimal(18,2)")]
        public decimal CurrentPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? OldPrice { get; set; }

        public bool IsAvailable { get; set; } = true;

        public Guid ProductId { get; set; }
        public Product Product { get; set; } = new Product();

        public Guid StoreId { get; set; }
        public Store Store { get; set; } = new Store();
    }
}
