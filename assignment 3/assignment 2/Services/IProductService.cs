using assignment_2.Models;

namespace assignment_2.Services
{
    public interface IProductService
    {
        public bool AddProduct(Product product);
        public bool UpdateProduct(int id, Product product);
        public bool DeleteProduct(int id);
        public bool updatename(int id, string name);
        public Product getproductbyid(int id);
        public List<Product> getallproducts();
    }
}
