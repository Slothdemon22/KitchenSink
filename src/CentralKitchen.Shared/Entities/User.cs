using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CentralKitchen.Shared.Entity
{
    public class User : IdentityUser 
    {
        public bool Approved { get; set; } = false;
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public bool Active { get; set; } = true;
        public string? FrozenBy { get; set; }
        public DateTime? FrozenDate { get; set; }

        public bool IsFirstTime { get; set; } = true;
    }
}
