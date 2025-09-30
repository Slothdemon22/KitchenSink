using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CentralKitchen.Shared.Models.Appointments
{
    public class DeleteAppointmentResponse
    {
        public required bool IsSuccessful { get; set; }
        public string? Error { get; set; }
    }
}
