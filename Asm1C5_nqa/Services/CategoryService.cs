using Asm1C5_nqa.Context;
using Asm1C5_nqa.Models;

namespace Asm1C5_nqa.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _dbContext;
        public CategoryService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public List<Category> GetAll()
        {
            return _dbContext.Categories.ToList();
        }

    }
}
