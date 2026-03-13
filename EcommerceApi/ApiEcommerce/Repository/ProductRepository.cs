using System;
using ApiEcommerce.Data;
using ApiEcommerce.Models;
using ApiEcommerce.Repository.IRepository;
using Microsoft.EntityFrameworkCore;

namespace ApiEcommerce.Repository;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _dbContext;

    public ProductRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public bool BuyProduct(string name, int quantity)
    {
        if(string.IsNullOrWhiteSpace(name) || quantity <= 0)
        {
            return false;
        }

        var product = _dbContext.Products.FirstOrDefault(product => product.Name.ToLower().Trim() == name);

        if(product == null || product.Stock < quantity)
        {
            return false;
        }

        product.Stock -= quantity;
        _dbContext.Products.Update(product);
        return Save();
    }

    public bool CreateProduct(Product product)
    {
        if(product == null)
        {
            return false;
        }

        product.CreationDate = DateTime.Now;
        product.UpdateDate = DateTime.Now;
        _dbContext.Products.Add(product);
        return Save();
    }

    public bool DeleteProduct(Product product)
    {
        if(product == null)
        {
            return false;
        }

        _dbContext.Products.Remove(product);
        return Save();
    }

    public Product? GetProduct(int id)
    {
        if(id <= 0)
        {
            return null;
        }

        return _dbContext.Products.Include(p => p.Category).FirstOrDefault(product => product.ProductId == id);
    }

    public ICollection<Product> GetProducts()
    {
        return _dbContext.Products.OrderBy(product => product.Name).ToList();
    }

    public ICollection<Product> GetProductsForCategory(int categoryId)
    {
        if(categoryId <= 0)
        {
            return new List<Product>();
        }

        return _dbContext.Products.Include(p => p.Category).Where(product => product.CategoryId == categoryId).OrderBy(product => product.Name).ToList();
    }

    public bool ProductExists(int id)
    {
        if(id <= 0)
        {
            return false;
        }

        return _dbContext.Products.Any(product => product.ProductId == id);
    }

    public bool ProductExists(string name)
    {

        if (string.IsNullOrWhiteSpace(name))
        {
            return false;
        }

        return _dbContext.Products.Any(product => product.Name.ToLower().Trim() == name.ToLower().Trim());
    }

    public bool Save()
    {
        return _dbContext.SaveChanges() >= 0;
    }

    public ICollection<Product> SearchProduct(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return new List<Product>();
        }

        IQueryable<Product> query = _dbContext.Products;

        query = query.Where(product => product.Name.ToLower().Trim() == name);

        return query.OrderBy(product => product.Name).ToList();
    }

    public bool UpdateProduct(Product product)
    {
        if(product == null)
        {
            return false;
        }

        product.UpdateDate = DateTime.Now;
        _dbContext.Products.Update(product);
        return Save();
    }
}
