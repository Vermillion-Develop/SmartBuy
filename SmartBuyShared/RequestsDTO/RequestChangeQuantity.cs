using System;

namespace SmartBuyShared.Models;

public class RequestChangeQuantity
{
    public int IdCart { get; set; }
    public int? IdProduct { get; set; }
}
