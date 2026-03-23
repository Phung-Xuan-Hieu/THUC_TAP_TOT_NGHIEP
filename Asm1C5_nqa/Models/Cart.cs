using System.ComponentModel.DataAnnotations;

namespace Asm1C5_nqa.Models
{
    public class Cart
    {
        public int CartID { get; set; }

        [Required]
        public int UserID { get; set; }
        public virtual User User { get; set; }

        public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
 