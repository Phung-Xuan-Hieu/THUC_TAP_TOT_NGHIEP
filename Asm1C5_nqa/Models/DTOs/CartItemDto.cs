namespace Asm1C5_nqa.Models.DTOs
{
    public class CartItemDto
    {
        public int CartItemId { get; set; }
        public int? FoodItemID { get; set; }
        public int? ComboID { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
