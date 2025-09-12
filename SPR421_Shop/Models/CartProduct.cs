using System.ComponentModel.DataAnnotations;

namespace SPR421_Shop.Models
{
    public class CartProduct
    {
        
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public double Price { get; set; }
        public string? Image { get; set; }
        public int Amount { get; set; }



    }
}
