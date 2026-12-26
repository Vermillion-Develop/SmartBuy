using System;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;

namespace SmartBuyShared.Models;

public  partial class ProductInCartUI : ObservableObject
{
    public int Id { get; set; }
    public int? IdOrder { get; set; }
    public int IdProduct { get; set; }
    public int IdUser { get; set; }
    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TotalCost))]
    private int? _quantity;
    public bool? IsSelected { get; set; }
    public decimal? TotalCost => (ProductCost ?? 0) * (Quantity ?? 0);

    public string? ProductName {get; set;}
    public decimal? ProductCost {get; set;}
    public string? Description {get; set;}
    public bool? IsAvailable {get; set;}
    public string? SecondCategoryName {get; set;}
    public string? SellerName {get; set;}
    public byte[]? BytedImage {get; set;}
    public Bitmap? ReadyImage {get; set;}
}
