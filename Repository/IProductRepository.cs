using System;
using BookStore.API.Models;

namespace BookStore.API.Repository;

public interface IProductRepository
{
    IEnumerable<Product> GetAll();
    void Add(Product product);
}
