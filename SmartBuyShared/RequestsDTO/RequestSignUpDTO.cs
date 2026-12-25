using System;
using System.ComponentModel.DataAnnotations;
using SmartBuyShared.Enumerations;

namespace SmartBuyShared.Models;

public class RequestSignUpDTO
{
    public int Id { get; set; }

    [Required]
    required public RoleEnum Role { get; set; }
    
    [Required]
    required public string Name { get; set; }

    [Required]
    required public string SecondName { get; set; }

    [Required]
    required public string Patronymic { get; set; }

    [Required]
    required public string Phone { get; set; }

    public bool? IsPersonalityData { get; set; }

    [Required]
    required public string Email { get; set; }

    [Required]
    required public string Password { get; set; }
}
