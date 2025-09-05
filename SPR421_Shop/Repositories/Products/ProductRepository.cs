using Microsoft.EntityFrameworkCore;
using SPR421_Shop.Models;

namespace SPR421_Shop.Repositories.Products
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public IQueryable<Product> Products => _context.Products;

        public void Create(Product model)
        {
            _context.Products.Add(model);
            _context.SaveChanges();
        }

        public void Update(Product model)
        {
            _context.Products.Update(model);
            _context.SaveChanges();
        }

        public void Delete(Product model)
        {
            _context.Products.Remove(model);
            _context.SaveChanges();
        }

        public Product? GetById(int id)
        {
            return _context.Products.FirstOrDefault(c=> c.Id == id);
        }

        public Product? GetByPrice(double price)
        {
            return _context.Products.FirstOrDefault(c => c.Price == price);
        }

        public Product? GetByCategory(string Category)
        {
            return _context.Products.FirstOrDefault(c => c.Category.Name == Category);

        }

        public bool IsExists(string name)
        {
            return _context.Products
                .Any(c => c.Name.ToLower() == name.ToLower());
        }












    }
}
