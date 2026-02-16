using System;

namespace BookStore.API.DTOs;

public class CustomerDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public List<ProductDto>? Products { get; set; }
}

