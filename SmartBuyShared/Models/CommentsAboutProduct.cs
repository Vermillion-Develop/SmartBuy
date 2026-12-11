using System;

namespace SmartBuyShared.Models;

public class CommentsAboutProduct
{
    public int IdProduct { get; set; }
    public int IdComment { get; set; }
    public int IdUser { get; set; }
}
