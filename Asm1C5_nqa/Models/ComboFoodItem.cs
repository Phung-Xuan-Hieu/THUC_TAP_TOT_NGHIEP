namespace Asm1C5_nqa.Models
{
    public class ComboFoodItem
    {
        public int ComboID { get; set; }
        public virtual Combo Combo { get; set; }

        public int FoodItemID { get; set; }
        public virtual FoodItem FoodItem { get; set; }

        public int Quantity { get; set; }
    }
}
