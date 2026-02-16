using System;
using BookStore.API.DTOs;
using BookStore.API.Models;

namespace BookStore.API.Services;

public interface ICustomerService
{
    IEnumerable<CustomerDto> GetCustomers();
    void AddCustomer(Customer customer);
}
