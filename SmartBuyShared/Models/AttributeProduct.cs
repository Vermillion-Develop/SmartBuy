using System;
using SmartBuyShared.Enumerations;

namespace SmartBuyShared.Models;

public class AttributeProduct
{
    public int Id { get; set; }
    public int Name { get; set; }
    public NunitEnum Nunit { get; set; }
}
