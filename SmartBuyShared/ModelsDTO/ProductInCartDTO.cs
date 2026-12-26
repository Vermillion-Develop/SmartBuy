using System;

namespace SmartBuyShared.Models;

public class ProductInCartDTO
{
    public int Id { get; set; }
    public int? IdOrder { get; set; }
    public int IdProduct { get; set; }
    public int IdUser { get; set; }
    public int? Quantity { get; set; }
    public bool? IsSelected { get; set; }
    public decimal? TotalCost { get; set; }

    public string? ProductName {get; set;}
    public decimal? ProductCost {get; set;}
    public string? Description {get; set;}
    public bool? IsAvailable {get; set;}
    public string? SecondCategoryName {get; set;}
    public string? SellerName {get; set;}
    public byte[]? BytedImage {get; set;}
}
