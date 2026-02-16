using System;
using BookStore.API.DTOs;
using BookStore.API.Models;

namespace BookStore.API.Repository;

public interface ICustomerRepository
{
    IEnumerable<CustomerDto> GetAll();
    void Add(Customer customer);
}
