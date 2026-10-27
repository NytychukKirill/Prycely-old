using System.ComponentModel.DataAnnotations.Schema;

namespace Prycely.Shared.Models
{
    public class PriceRecord
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Column(TypeName = "decimal(18,2)")]
        public decimal CurrentPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? OldPrice { get; set; }

        public bool IsAvailable { get; set; } = true;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public Guid ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public Guid StoreId { get; set; }
        public Store Store { get; set; } = null!;
    }
}
