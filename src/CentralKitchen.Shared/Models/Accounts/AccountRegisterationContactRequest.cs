using System.ComponentModel.DataAnnotations;

namespace CentralKitchen.Shared.Models.Accounts;

public class AccountRegisterationContactRequest
{
    [Required]
    public string BusinessName { get; set; } = String.Empty;
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    public string EmailAddress { get; set; }  = String.Empty;
    [Required]
    public string TypeOfBusiness { get; set; }  = String.Empty; 
    public string SubTypeOfBusiness { get; set; }  = String.Empty;
    public string PreferredLocation { get; set; }  = String.Empty;
    [Required]
    public string ContactName { get; set; } = String.Empty;
    public string? ContactTitle { get; set; } = String.Empty;

}