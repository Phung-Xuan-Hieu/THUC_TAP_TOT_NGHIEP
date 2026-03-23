using System.ComponentModel.DataAnnotations;

namespace Asm1C5_nqa.Models.Request
{
    public class AddToCartRequestcs
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public int FoodId { get; set; }

        [Required]
        public int? ComboId { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; }
    }
}
