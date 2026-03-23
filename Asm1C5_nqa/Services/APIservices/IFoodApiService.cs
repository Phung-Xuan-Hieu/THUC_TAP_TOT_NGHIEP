using Asm1C5_nqa.Models;

namespace Asm1C5_nqa.Services.APIservices
{
    public interface IFoodApiService
    {
        IEnumerable<FoodItem> GetAll();
        FoodItem GetById(int id);
    }
}
