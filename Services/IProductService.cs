using System;
using BookStore.API.Models;

namespace BookStore.API.Services;

public interface IProductService
{
    IEnumerable<Product> GetAll();
    void Add(Product product);
}
