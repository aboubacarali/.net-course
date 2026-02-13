using System.ComponentModel.DataAnnotations;

namespace ProductWebApi.Models;

public class Product
{
    public int Id { get; set; }

    [Required] [StringLength(50)] public string Name { get; set; } = string.Empty;

    [Range(0.01, 10000)]
    public decimal Price { get; set; }

    [Range(0, 1000)]
    public int Stock { get; set; }
}