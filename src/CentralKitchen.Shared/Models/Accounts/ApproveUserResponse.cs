using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CentralKitchen.Shared.Models.Accounts
{
    public class ApproveUserResponse
    {
        public required bool IsSuccessful { get; set; }
        public string? Error { get; set; }
    }
}
