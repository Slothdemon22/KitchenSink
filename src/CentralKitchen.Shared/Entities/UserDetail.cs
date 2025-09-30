using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CentralKitchen.Shared.Entity
{
    public class UserDetail
    {
        public int Id { get; set; }
        public required string UserID { get; set; }
        public required string BusinessName { get; set; }
        public string TypeOfBusiness { get; set; } = string.Empty;
        public string SubTypeOfBusiness { get; set; } = string.Empty;
        public string PreferredLocation { get; set; } = string.Empty;
        public string ContactName { get; set; } = string.Empty;
        public string? ContactTitle { get; set; }
        public string TypeOfProperty { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
        public string? MobileNumber { get; set; }
        public string BusinessPhoneNumber { get; set; } = string.Empty;
        public string? BusinessFaxNumber { get; set; }
        public string? Website { get; set; }
        public string? Comments { get; set; }

    }
}
