using System;

namespace SmartBuyShared.Models;

public class ProductInCartDTO
{
    public int IdOrder { get; set; }
    public int IdProduct { get; set; }
    public int IdUser { get; set; }
    public int? Quantity { get; set; }
    public bool? IsSelected { get; set; }
    public decimal? TotalCost { get; set; }

    public string? ProductName {get; set;}
    public decimal? ProductCost {get; set;}
}
