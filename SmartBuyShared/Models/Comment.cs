using System;
using SmartBuyShared.Enumerations;
namespace SmartBuyShared.Models;

public class Comment
{
    public int Id { get; set; }
    public string? Description { get; set; }
    public DateTime? CreatedAt { get; set; }
    public CommentStatusEnum Status { get; set; }
    public CommentTypeEnum TypeComment { get; set; }
    public decimal? Rate { get; set; }
    public int Likes { get; set; }
}
