using System;

namespace SmartBuyShared.Models;

public class ProductInCart
{
    public int Id { get; set; } 
    public int? IdOrder { get; set; }
    public int IdProduct { get; set; }
    public int IdUser { get; set; }
    public int? Quantity { get; set; }
    public bool? IsSelected { get; set; }
    public decimal? TotalCost { get; set; }
}
