using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CentralKitchen.Shared.Entity
{
    public class Appointment
    {
        public int ID { get; set; }

        // ✅ Nullable so compiler stops complaining
        public string? UserID { get; set; }

        public DateTime BookedOn { get; set; }
        public DateTime BookingStart { get; set; }
        public DateTime BookingEnd { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedOn { get; set; }
        public string? DeletedBy { get; set; }
        
        // ✅ Nullable navigation property
        public User? User { get; set; }
    }
}
