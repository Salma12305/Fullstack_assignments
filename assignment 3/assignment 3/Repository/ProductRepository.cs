using assignment_2.Exceptions;
using assignment_2.Models;
using System.Collections.Generic;
using System.Linq;


namespace assignment_2.Repository
{
    public class ProductRepository : IProductRepository
    {
        private static List<Product> _products = new List<Product>();

        public bool AddProduct(Product product)
        {
            if (_products.Any(p => p.Id == product.Id))
                throw new ConflictException($"A product with id '{product.Id}' already exists.");

            if (_products.Any(p => p.Name == product.Name))
                throw new ConflictException($"A product with the name '{product.Name}' already exists.");

            _products.Add(product);
            return true;
        }

        public bool UpdateProduct(int id, Product product)
        {
            var existingProduct = _products.FirstOrDefault(p => p.Id == id);
            if (existingProduct == null)
                throw new NotFoundException($"Product with id {id} was not found.");

            _products[_products.IndexOf(existingProduct)] = product;
            return true;
        }

        public bool DeleteProduct(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                throw new NotFoundException($"Product with id {id} was not found.");

            _products.Remove(product);
            return true;
        }

        public bool updatename(int id, string name)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                throw new NotFoundException($"Product with id {id} was not found.");

            product.Name = name;
            return true;
        }

        public Product getproductbyid(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                throw new NotFoundException($"Product with id {id} was not found.");

            return product;
        }
        public List<Product> getallproducts()
        {
            return _products;
        }
    }
}
