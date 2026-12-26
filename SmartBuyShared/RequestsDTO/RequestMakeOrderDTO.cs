using System;
using SmartBuyShared.Enumerations;

namespace SmartBuyShared.Models;

public class RequestMakeOrderDTO
{
    public int? IdBuyer { get; set; }
    public int? IdSeller { get; set; }
    public decimal? TotalCost { get; set; }
    public int? ProductQuantity { get; set; }
    public TypeDeliveryEnum Delivery { get; set; }
    public TypePaymentEnum Payment { get; set; }
    public string? Home { get; set; }
    public int? IdStreet { get; set; }
    public List<int>? Products {get; set;}
}
