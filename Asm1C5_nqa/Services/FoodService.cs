

using Asm1C5_nqa.Context;
using Asm1C5_nqa.Models;
using Microsoft.EntityFrameworkCore;

namespace Asm1C5_nqa.Services
{
    public class FoodService : IFoodService
    {
        private readonly ApplicationDbContext _dbContext;
        public FoodService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public IEnumerable<FoodItem> GetAll()
        {
            return _dbContext.FoodItems
                           .Include(f => f.Category);
        }

        public FoodItem GetById(int id)
        {
            return _dbContext.FoodItems.FirstOrDefault(fi => fi.FoodItemID == id);
        }
    }
}
