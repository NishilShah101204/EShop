using System;
using BookStore.API.Data;
using BookStore.API.Models;

namespace BookStore.API.Repository;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDBContext _context;

    public ProductRepository(ApplicationDBContext context){
        _context = context;
    }

    public IEnumerable<Product> GetAll(){
        return _context.Products.ToList();
    }

    public void Add(Product product){
        _context.Products.Add(product);
        _context.SaveChanges();
    }
}
