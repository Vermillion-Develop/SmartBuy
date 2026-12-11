using System;
using SmartBuyShared.Enumerations;

namespace SmartBuyShared.Models;

public class CardsUser
{
    public int Id { get; set; }
    public int? IdUser { get; set; }
    public string? PaymentToken { get; set; }
    public string? LastFourDigits { get; set; }
    public PaymentSystemEnum PaymentSystem { get; set; }
    public string? BankCode { get; set; }
    public CardTypeEnum CardType { get; set; }
    public CardStatusEnum Status { get; set; }
    public bool? IsDefault { get; set; }
    public string? ExpirationDate { get; set; }
}
