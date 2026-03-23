using Asm1C5_nqa.Models;

namespace Asm1C5_nqa.Areas.Admin.Services
{
    public interface IAdminFoodService
    {
        List<FoodItem> GetAll();
        FoodItem GetById(int id);
        void Add(FoodItem food);
        void Update(FoodItem food);
        void Deactivate(int id);
        void Activate(int id);
    }
}
