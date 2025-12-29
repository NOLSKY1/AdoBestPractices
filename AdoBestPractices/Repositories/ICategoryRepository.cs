using AdoBestPractices.Models;

namespace AdoBestPractices.Repositories
{
    public interface ICategoryRepository
    {
        public void Add(Category category);
        public List<Category> GetAll();
        public Category GetById(int id);
        public void Update(Category category , int id);
        public void Delete(int id);
    }
}
