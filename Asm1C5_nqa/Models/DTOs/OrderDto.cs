namespace Asm1C5_nqa.Models.DTOs
{
    public class OrderDto
    {
        public int OrderID { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderDetailDto> Items { get; set; }
    }
}
