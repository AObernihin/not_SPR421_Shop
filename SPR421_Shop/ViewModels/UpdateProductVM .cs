using SPR421_Shop.Models;
using System.ComponentModel.DataAnnotations;

namespace SPR421_Shop.ViewModels
{

    public class UpdateProductVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Вкажіть назву продукту")]
        [MaxLength(50, ErrorMessage = "Максимальна довжина 50 символів")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Вкажіть опис продукту")]
        [MaxLength(500, ErrorMessage = "Максимальна довжина 500 символів")]
        public string? Description { get; set; }
        [Required(ErrorMessage = "Вкажіть ціну продукту")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Ціна повинна бути більша за 0")]
        public double Price { get; set; }

        [Required(ErrorMessage = "Enter Amount of prosucts")]
        [Range(0.01, int.MaxValue, ErrorMessage = "Amount повинна бути більша за 0")]
        public int Amount { get; set; }

        [Required(ErrorMessage = "Enter Category id")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "enter category")]
        public Category? category { get; set; }


    }
}
