using System;
using BookStore.API.Models;
using BookStore.API.Repository;

namespace BookStore.API.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepo;

    public ProductService(IProductRepository productRepo){
        _productRepo = productRepo;
    }

    public IEnumerable<Product> GetAll(){
        return _productRepo.GetAll();
    }

    public void Add(Product product){
        _productRepo.Add(product);
    }
}
