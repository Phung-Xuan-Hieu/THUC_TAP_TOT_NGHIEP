namespace Asm1C5_nqa.Models.DTOs
{
    public class FoodDto
    {
        public int FoodItemID { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        public string ImagePath { get; set; }

        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
    }
}
