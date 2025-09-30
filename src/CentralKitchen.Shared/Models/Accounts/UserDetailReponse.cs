using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CentralKitchen.Shared.Models.Accounts
{
    public class UserDetailReponse
    {
        public bool IsSuccessful { get; set; }
        public string? Error { get; set; }
        public string? BusinessName { get; set; }
        public string? EmailAddress { get; set; }
        public string? TypeOfBusiness { get; set; }
        public string? SubTypeOfBusiness { get; set; }
        public string? PreferredLocation { get; set; }
        public string? ContactName { get; set; }
        public string? ContactTitle { get; set; }
        public string? TypeOfProperty { get; set; }
        public string? Street { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? ZipCode { get; set; }
        public string? MobileNumber { get; set; }
        public string? BusinessPhoneNumber { get; set; }
        public string? BusinessFaxNumber { get; set; }
        public string? Website { get; set; }
        public string? Comments { get; set; }
    }
}
