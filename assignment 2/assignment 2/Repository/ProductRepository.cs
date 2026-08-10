using System.Collections.Generic;
using System.Linq;
using assignment_2.Models;

namespace assignment_2.Repository
{
    public class ProductRepository : IProductRepository
    {
        private static List<Product> _products = new List<Product>();

        public bool AddProduct(Product product)
        {
            if (!_products.Any(p => p.Id == product.Id))
            {
                _products.Add(product);
                return true;
            }
            else
            {
                return false; 
            }
        }

        public bool UpdateProduct(int id, Product product)
        {
            var existingProduct = _products.FirstOrDefault(p => p.Id == id);
            if (existingProduct != null)
            {
                _products[_products.IndexOf(existingProduct)] = product;
                return true;
            }
            return false;
        }

        public bool DeleteProduct(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
                return true;
            }
            return false;
        }

        public bool updatename(int id, string name)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                product.Name = name;
                return true;
            }
            return false;
        }

        public Product getproductbyid(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public List<Product> getallproducts()
        {
            return _products;
        }
    }
}
