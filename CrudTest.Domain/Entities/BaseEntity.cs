using System.ComponentModel.DataAnnotations;

namespace CrudTest.Domain.Entities
{
    public class BaseEntity
    {
        [Key]
        public int Id { get; set; }

        public bool IsDelete { get; set; }


    }
}
