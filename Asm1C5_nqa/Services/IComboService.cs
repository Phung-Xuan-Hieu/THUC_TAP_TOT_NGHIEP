

using Asm1C5_nqa.Models;

namespace Asm1C5_nqa.Services
{
    public interface IComboService
    {
        List<Combo> GetAllCombos();
        Combo GetById(int id);
        List<ComboFoodItem> GetAllComboFoodItems();
    }
}
