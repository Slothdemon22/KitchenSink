using CentralKitchen.API.Data;
using CentralKitchen.Shared.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Reflection.Metadata.Ecma335;

namespace CentralKitchen.API.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly DataContext _Context;

        public AppointmentRepository(DataContext context)
        {
            _Context = context;
        }

        public async Task<Appointment> CreateAppointmentAsync(string UserID, DateTime BookingStart, DateTime BookingEnd)
        {
            var User = _Context.Users.Find(UserID);
            if (User == null)
            {
                throw new Exception("UserID is invalid");
            }

            var UserRole = _Context.Roles.Find(UserID);

            bool available = await IsTimeSlotAvailable(BookingStart, BookingEnd);

            TimeSpan Duration = BookingEnd - BookingStart;

            if (Duration > TimeSpan.FromMinutes(180) && UserRole!.Name != "Admin")
            {
                throw new Exception("Unable to create Booking for more than 3 hours if user is not an admin");
            }

            if (!available)
            {
                throw new Exception($"Booking starting at {BookingStart} and ending at {BookingEnd} is not available.");
            }

            var NewAppointment = new Appointment
            {
                BookingStart = DateTime.SpecifyKind(BookingStart, DateTimeKind.Utc),
                BookingEnd = DateTime.SpecifyKind(BookingEnd, DateTimeKind.Utc),
                UserID = UserID,
                BookedOn = DateTime.UtcNow,
                IsDeleted = false,
            };

            Console.WriteLine($"CreateAppointmentAsync: Creating appointment - Start: {BookingStart}, End: {BookingEnd}, UserID: {UserID}");
            _Context.Add(NewAppointment);
            await _Context.SaveChangesAsync();
            Console.WriteLine($"CreateAppointmentAsync: Appointment saved with ID: {NewAppointment.ID}");
            return NewAppointment;
        }

        public async Task DeleteAppointmentAsync(string UserID, int ID)
        {
            var User = _Context.Users.Find(UserID);
            if (User == null)
            {
                throw new Exception("UserID is invalid");
            }

            var Appointment = _Context.Appointments.Find(ID);
            if (Appointment == null)
            {
                throw new Exception("Appointment ID is invalid");
            }

            Appointment.DeletedOn = DateTime.UtcNow;
            Appointment.IsDeleted = true;
            Appointment.DeletedBy = UserID;
            await _Context.SaveChangesAsync();
            return;
        }

        public List<Appointment> DeleteAppointmentsByUser(string UserID, string AdminID)
        {
            var Appointments = _Context.Appointments.Where(a => a.UserID == UserID).ToList();
            var Admin = _Context.Users.Find(AdminID);

            if (Admin == null)
            {
                throw new Exception("Admin is invalid");
            }

            foreach (var appointment in Appointments)
            {
                appointment.IsDeleted = true;
                appointment.DeletedBy = AdminID;
                appointment.DeletedOn = DateTime.UtcNow;
            }

            _Context.SaveChanges();

            return Appointments;
        }

        public List<Appointment> GetAllAppointments()
        {
            return _Context.Appointments.ToList();
        }

        public List<Appointment> GetAllFutureAppointments()
        {
            var now = DateTime.UtcNow;
            Console.WriteLine($"GetAllFutureAppointments: Querying for appointments after {now}");
            
            var Appointments = _Context.Appointments
                .Include(a => a.User)
                .Where(a => a.BookingStart >= now.AddMinutes(-5) && a.IsDeleted == false) // Add 5 minute buffer
                .ToList();
                
            Console.WriteLine($"GetAllFutureAppointments: Found {Appointments.Count} appointments");
            foreach (var apt in Appointments)
            {
                Console.WriteLine($"  - Appointment ID: {apt.ID}, Start: {apt.BookingStart}, User: {apt.User?.UserName}");
            }
            
            return Appointments;
        }

        public List<Appointment> GetAppointmentsByUser(string UserID)
        {
            var Appointments = _Context.Appointments
                .Include(a => a.User)
                .Where(a => a.UserID == UserID && a.IsDeleted == false)
                .ToList();
            return Appointments;
        }


        public async Task<bool> IsTimeSlotAvailable(DateTime start, DateTime end)
        {
            // Convert input parameters to UTC
            var startUtc = DateTime.SpecifyKind(start, DateTimeKind.Utc);
            var endUtc = DateTime.SpecifyKind(end, DateTimeKind.Utc);
            
            return !await _Context.Appointments.AnyAsync(a =>
                ((startUtc < a.BookingEnd && endUtc > a.BookingStart) ||
                 (startUtc >= a.BookingStart && startUtc < a.BookingEnd) ||
                 (endUtc > a.BookingStart && endUtc <= a.BookingEnd) ||
                 (startUtc <= a.BookingStart && endUtc >= a.BookingEnd))
                && a.IsDeleted == false
            );
        }
    }
}