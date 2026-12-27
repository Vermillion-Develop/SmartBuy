using System;
using SmartBuyShared.Enumerations;

namespace SmartBuyShared.RequestsDTO;

public class RequestChangeStatusOrder
{
    public int? OrderId { get; set; }
    public OrderStatusEnum NewStatus { get; set; }
}
