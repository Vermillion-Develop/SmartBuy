using System;
using SmartBuyShared.Enumerations;

namespace SmartBuyShared.Models;

public class OrderDTO
{
    public int Id { get; set; }
    public OrderStatusEnum Status { get; set; }
    public DateTime? DateStatusChanged { get; set; }
    public int? IdBuyer { get; set; }
    public int? IdSeller { get; set; }
    public DateTime? DateOrdered { get; set; }
    public decimal? TotalCost { get; set; }
    public int? ProductQuantity { get; set; }
    public TypeDeliveryEnum Delivery { get; set; }
    public TypePaymentEnum Payment { get; set; }
    public string? Home { get; set; }
    public int? IdStreet { get; set; }
    public AdressDTO? FullAdress { get; set; }
    public string? NameBuyer { get; set; }
    public string? SecondNameBuyer { get; set; }
    public bool? OrderDenied { get; set; }


}
