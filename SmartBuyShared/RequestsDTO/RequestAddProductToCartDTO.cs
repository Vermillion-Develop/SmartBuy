using System;

namespace SmartBuyShared.Models;

public class RequestAddProductToCartDTO
{
    public int IdProduct { get; set; }
    public int IdUser { get; set; }
    public int? Quantity { get; set; }
    public decimal? TotalCost { get; set; }

}
