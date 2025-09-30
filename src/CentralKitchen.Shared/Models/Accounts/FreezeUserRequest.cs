using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CentralKitchen.Shared.Models.Accounts
{
    public class FreezeUserRequest
    {
        public required string UserID { get; set; }
    }
}
