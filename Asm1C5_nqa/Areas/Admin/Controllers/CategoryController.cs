using Asm1C5_nqa.Areas.Admin.Services;
using Asm1C5_nqa.Models;
using Microsoft.AspNetCore.Mvc;

namespace Asm1C5_nqa.Areas.Admin.Controllers
{        
    [Area("Admin")]
    public class CategoryController : Controller
    {

        private readonly IAdminCategoryService _categoryService;

        public CategoryController(IAdminCategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // GET: /Admin/Category
        public IActionResult Index()
        {
            var categories = _categoryService.GetAll();
            return View(categories);
        }

        // GET: /Admin/Category/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Admin/Category/Create
        [HttpPost]
        public IActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
                _categoryService.Add(category);
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: /Admin/Category/Edit/5
        public IActionResult Edit(int id)
        {
            var category = _categoryService.GetById(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        // POST: /Admin/Category/Edit/5
        [HttpPost]
        public IActionResult Edit(Category category)
        {
            if (ModelState.IsValid)
            {
                _categoryService.Update(category);
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: /Admin/Category/Deactivate/5
        public IActionResult Deactivate(int id)
        {
            _categoryService.Deactivate(id);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Admin/Category/Activate/5
        public IActionResult Activate(int id)
        {
            _categoryService.Activate(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
