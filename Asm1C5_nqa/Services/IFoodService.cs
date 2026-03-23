

using Asm1C5_nqa.Models;

namespace Asm1C5_nqa.Services
{
    public interface IFoodService
    {
        IEnumerable<FoodItem> GetAll();
        FoodItem GetById(int id);
    }
}
