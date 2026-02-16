using BookStore.API.DTOs;
using BookStore.API.Models;
using BookStore.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService){
            _customerService = customerService;
        }

        [HttpGet]
        public IActionResult GetAllCustomer(){
            return Ok(_customerService.GetCustomers());
        }

        [HttpPost]
        public IActionResult AddCustomer(Customer customer){
            _customerService.AddCustomer(customer);
            return Ok(new {
                message = "User Added Successfully..!"
            });
        }
    }
}
