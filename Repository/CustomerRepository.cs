using System;
using BookStore.API.Data;
using BookStore.API.DTOs;
using BookStore.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.API.Repository;

public class CustomerRepository : ICustomerRepository
{
    ApplicationDBContext _context;
    public CustomerRepository(ApplicationDBContext context)
    {
        _context = context;
    }

    public IEnumerable<CustomerDto> GetAll()
    {
        return _context.Customers
        .Include(c => c.Products)
        .Select(c => new CustomerDto
        {
            Id = c.Id,
            Name = c.Name,
            Email = c.Email,
            Products = c.Products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price
            }
            ).ToList()
        }
        )
        .ToList();
    }

    public void Add(Customer customer)
    {
        _context.Customers.Add(customer);
        _context.SaveChanges();
    }
}
