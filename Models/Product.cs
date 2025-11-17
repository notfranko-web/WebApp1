using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models

{
    public class Product
    {
        public int ID { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [RegularExpression("Food|Clothes|Cosmetics", ErrorMessage = "Type must be Food, Clothes or Cosmetics")]
        public string Type { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int Quantity { get; set; }
    }
}
