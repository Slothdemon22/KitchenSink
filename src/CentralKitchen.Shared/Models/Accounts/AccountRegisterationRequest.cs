using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CentralKitchen.Shared.Models.Accounts
{
    public class AccountRegisterationRequest
    {
        
            public string BusinessName { get; set; } = String.Empty;
            [Required]
            public string EmailAddress { get; set; }  = String.Empty;
            public string TypeOfBusiness { get; set; }  = String.Empty; 
            public string SubTypeOfBusiness { get; set; }  = String.Empty;
            public string PreferredLocation { get; set; }  = String.Empty;
            [Required]
            public string ContactName { get; set; } = String.Empty;
            public string? ContactTitle { get; set; } = String.Empty;
            public string TypeOfProperty { get; set; } = String.Empty;
            public string Street { get; set; } = String.Empty;
            public string City { get; set; } = String.Empty;
            public string State { get; set; } = String.Empty;
            public string ZipCode { get; set; } = String.Empty;
            public string? MobileNumber { get; set; } = String.Empty;
            public string BusinessPhoneNumber { get; set; } = String.Empty;
            public string? BusinessFaxNumber { get; set; } = String.Empty;
            public string? Website { get; set; } = String.Empty;
            public string? Comments { get; set; } = String.Empty;
            public string CaptchaResponse { get; set; } = String.Empty;
            public string Question { get; set; } = String.Empty;

    }
}
