using System;
using SmartBuyShared.Enumerations;

namespace SmartBuyShared.Models;

public class RequestSignUpDTO
{
    public int Id { get; set; }
    public RoleEnum Role { get; set; }
    required public string Name { get; set; }
    required public string SecondName { get; set; }
    required public string Patronymic { get; set; }
    required public string Phone { get; set; }
    public bool? IsPersonalityData { get; set; }
    required public string Email { get; set; }
    required public string Password { get; set; }
}
