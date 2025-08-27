using System.ComponentModel.DataAnnotations.Schema;

namespace CrudTest.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = null!;


        public decimal Price { get; set; }

        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public Category Category { get; set; }
    }
}
