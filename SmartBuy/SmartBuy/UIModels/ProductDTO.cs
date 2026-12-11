using System;
using System.Collections.Generic;
using Avalonia.Media.Imaging;
using SmartBuyShared.Models;

namespace SmartBuyShared.ModelsDTO;

public class ProductUI
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public decimal? Cost { get; set; }
    public string? Description { get; set; }
    public bool? IsAvailable { get; set; }
    public int? SecondCategory { get; set; }
    public bool? IsAdult { get; set; }
    public int? Seller { get; set; }

    public string? SecondCategoryName { get; set; }
    public string? CategoryName { get; set; }
    public int? CategoryId { get; set; }
    public string? SellerName { get; set; }
    public List<ProductImage> ImagesProd {get; set;}
    public List<Bitmap> ReadyImages {get; set;}
    public Bitmap PrimaryImage {get; set;}
}
