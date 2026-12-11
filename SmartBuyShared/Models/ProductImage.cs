using System;

namespace SmartBuyShared.Models;

public class ProductImage
{
    public int Id { get; set; }
    public int? IdProduct { get; set; }
    public byte[]? CodedImage { get; set; }
    public bool IsPrimary { get; set; }
}
