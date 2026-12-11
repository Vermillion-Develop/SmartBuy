using System;

namespace SmartBuyShared.Models;

public class Product
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public decimal? Cost { get; set; }
    public string? Description { get; set; }
    public bool? IsAvailable { get; set; }
    public int? SecondCategory { get; set; }
    public bool? IsAdult { get; set; }
    public int? Seller { get; set; }
}
