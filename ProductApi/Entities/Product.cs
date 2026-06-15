using System.ComponentModel.DataAnnotations;

namespace ProductApi.Entities
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(50)]    
        public string   Name { get; set; }

        public decimal Price { get; set; }

        public int Stock { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

    }
}
