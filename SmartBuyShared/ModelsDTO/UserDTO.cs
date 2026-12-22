using System;
using SmartBuyShared.Enumerations;

namespace SmartBuyShared.Models;

public class UserDTO
{
    public int Id { get; set; }
    public AccountStatusEnum Status { get; set; }
    public RoleEnum Role { get; set; }
    public DateTime? LastSeenAt { get; set; }
    public bool? IsOnline { get; set; }
    public int? Datalogs { get; set; }
    public string? Name { get; set; }
    public string? SecondName { get; set; }
    public string? Patronymic { get; set; }
    public string? Phone { get; set; }
    public byte[]? Image { get; set; }
    public DateTime? CreatedAt { get; set; }
    public bool? IsPersonalityData { get; set; }

    public string? Email { get; set; }
}
