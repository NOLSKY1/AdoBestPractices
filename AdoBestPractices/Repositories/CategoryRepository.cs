using AdoBestPractices.Models;
using Microsoft.Data.SqlClient;

namespace AdoBestPractices.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        IConfiguration _configuration;
        public CategoryRepository( IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public void Add(Category category) {

            SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("nolsky"));
            conn.Open();
            SqlCommand cmd = new SqlCommand("insert into categories values ('" + category.Libelle + "')", conn);
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        public List<Category>GetAll()
        {
            List <Category> list = new List<Category>();
            SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("nolsky"));
            conn.Open();
            SqlCommand cmd = new SqlCommand("select * from categories" , conn);
            SqlDataReader rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                Category c = new Category
                {
                    Id = int.Parse(rd["id"].ToString()),
                    Libelle = rd["libelle"].ToString(),
                };
                list.Add(c);
            }
            conn.Close();
            return list;
            
        }
        public Category GetById(int id)
        {
            SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("nolsky"));
            conn.Open();
            SqlCommand cmd = new SqlCommand("select * from categories where id ='" + id + "'" , conn);
            SqlDataReader rd = cmd.ExecuteReader();
            Category category = new Category();
            while (rd.Read())
            {   
                category.Id = int.Parse(rd["id"].ToString());
                category.Libelle = rd["libelle"].ToString();
            }
            conn.Close();
            return category;
        }
        public void Update(Category category , int id) { 
        
            SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("nolsky"));
            conn.Open();
            SqlCommand cmd = new SqlCommand("update categories set libelle = '" + category.Libelle + "' where id = '" + id + "'" , conn);
            cmd.ExecuteNonQuery();
            conn.Close();

        }
        public void Delete(int id)
        {
            SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("nolsky"));
            conn.Open();
            SqlCommand cmd = new SqlCommand("delete from categories where id = '"+ id+"'", conn);
            cmd.ExecuteNonQuery();
            conn.Close();
        }
    }
}
