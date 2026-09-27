using System.ComponentModel.DataAnnotations;

namespace Prycely.Models
{
    public class Category
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;
        public Guid? ParentId { get; set; }
        public Category Parent { get; set; } = new Category();
        public ICollection<Category> SubCategories { get; set; } = new List<Category>();

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
