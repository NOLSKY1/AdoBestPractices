using AdoBestPractices.Models;
using AdoBestPractices.ViewModels.Categories;

namespace AdoBestPractices.Mappers
{
    public class CategoryMapper
    {
        static public Category switchCategoryAddVmToCategoryModel(CategoriesAddVm vm)
        {
            //Category category = new Category();
            //category.Libelle = vm.Libelle;
            //return category;
            return new Category
            {
                Libelle = vm.Libelle
            };
        }
        static public CategoriesListVm switchCategoryModelToCategoryListVM(Category category)
        {
            return new CategoriesListVm
            {
                Id = category.Id,
                Libelle = category.Libelle,
            };
        }
        static public CategoriesEditVm switchCategoryModelToCategoryEditVm(Category category)
        {
            return new CategoriesEditVm
            {
                Id = category.Id,
                Libelle = category.Libelle,
            };
        }
        static public Category switchCategoryEditVmToCategoryModel(CategoriesEditVm vm)
        {
            return new Category
            {
                Id = vm.Id,
                Libelle = vm.Libelle
            };

        }
    }
}
