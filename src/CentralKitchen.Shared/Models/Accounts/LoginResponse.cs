using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CentralKitchen.Shared.Models.Accounts
{
    public class LoginResponse
    {
        public bool IsSuccessful { get; set; } = false;
        public string? Error { get; set; } = null;
        public string? Token { get; set; } = null;
    }
}
