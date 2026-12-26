using System;

namespace SmartBuyShared.Models;

public class AdressDTO
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public int? IdDistrict { get; set; }
    public string? NameDistrict { get; set; }
    public string? NameTown { get; set; }
}
