using AdoBestPractices.Mappers;
using AdoBestPractices.Models;
using AdoBestPractices.Repositories;
using AdoBestPractices.ViewModels.Categories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.ComponentModel;

namespace AdoBestPractices.Controllers
{
    public class CategoriesController : Controller
    {
        ICategoryRepository _categoryRepository;
        public CategoriesController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public IActionResult Index()
        {
            List<CategoriesListVm> categories = _categoryRepository.GetAll().Select(c => CategoryMapper.switchCategoryModelToCategoryListVM(c)).ToList();
            return View(categories);
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(CategoriesAddVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            Category category = CategoryMapper.switchCategoryAddVmToCategoryModel(vm);
            _categoryRepository.Add(category);
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit(int id)
        {
            Category category = _categoryRepository.GetById(id);
            CategoriesEditVm categoryToEdit = CategoryMapper.switchCategoryModelToCategoryEditVm(category);
            return View(categoryToEdit);
        }
        [HttpPost]
        public IActionResult Edit(int id , CategoriesEditVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            Category category = CategoryMapper.switchCategoryEditVmToCategoryModel(vm);
            _categoryRepository.Update(category, id);
            return RedirectToAction(nameof(Index));

        }
        public IActionResult Delete(int id )
        {
            _categoryRepository.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
