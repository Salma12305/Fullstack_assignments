using assignment_2.Models;
using assignment_2.Repository;

namespace assignment_2.Services
{
    public class ProductService : IProductService
    {
        private IProductRepository repository;

        public ProductService(IProductRepository repository)
        {
            this.repository = repository;
        }

        public bool AddProduct(Product product)
        {
            return repository.AddProduct(product);
        }

        public bool UpdateProduct(int id, Product product)
        {
            return repository.UpdateProduct(id, product);
        }

        public bool DeleteProduct(int id)
        {
            return repository.DeleteProduct(id);
        }

        public Product getproductbyid(int id)
        {
            return repository.getproductbyid(id);
        }

        public bool updatename(int id, string name)
        {
            return repository.updatename(id, name);
        }

        public List<Product> getallproducts()
        {
            return repository.getallproducts();
        }
    }
}
