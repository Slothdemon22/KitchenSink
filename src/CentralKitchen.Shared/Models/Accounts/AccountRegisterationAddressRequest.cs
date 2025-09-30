using System.ComponentModel.DataAnnotations;

namespace CentralKitchen.Shared.Models.Accounts;

public class AccountRegisterationAddressRequest
{
    public string TypeOfProperty { get; set; } = String.Empty;
    [Required]
    public string Street { get; set; } = String.Empty;
    [Required]
    public string City { get; set; } = String.Empty;
    [Required]
    public string State { get; set; } = String.Empty;
    [Required]
    public string ZipCode { get; set; } = String.Empty;
    [Required]
    public string? MobileNumber { get; set; } = String.Empty;
    public string BusinessPhoneNumber { get; set; } = String.Empty;
    public string? BusinessFaxNumber { get; set; } = String.Empty;
    public string? Website { get; set; } = String.Empty;
    public string? Comments { get; set; } = String.Empty;
}