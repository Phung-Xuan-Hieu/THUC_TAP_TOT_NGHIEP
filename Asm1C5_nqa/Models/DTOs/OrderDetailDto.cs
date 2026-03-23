namespace Asm1C5_nqa.Models.DTOs
{
    public class OrderDetailDto
    {
        public int? FoodItemID { get; set; }
        public int? ComboID { get; set; }
        public string FoodName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Total => Price * Quantity;
    }
}
