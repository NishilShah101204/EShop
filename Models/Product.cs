using System;
using System.ComponentModel.DataAnnotations;

namespace BookStore.API.Models;

public class Product
{
    [Key]
    public int Id {get; set;}
    [Required]
    public string? Name {get; set;}
    [Required]
    public decimal Price {get; set;}
    // This foreign Key is for database side.
    public int CustomerId {get; set;}
    // This foreign Key is for Object Side.
    public Customer? Customer{get; set;}
}
