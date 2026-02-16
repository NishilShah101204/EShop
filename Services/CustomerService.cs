using System;
using BookStore.API.DTOs;
using BookStore.API.Models;
using BookStore.API.Repository;

namespace BookStore.API.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepo;

    public CustomerService(ICustomerRepository customerRepo){
        _customerRepo = customerRepo;
    }

    public IEnumerable<CustomerDto> GetCustomers(){
        return _customerRepo.GetAll();
    }

    public void AddCustomer(Customer customer){
        _customerRepo.Add(customer);
    }
}
