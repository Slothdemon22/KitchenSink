using CentralKitchen.Shared.Entity;

namespace CentralKitchen.API.Repositories
{
    public interface IAppointmentRepository
    {
        List<Appointment> DeleteAppointmentsByUser(string UserID, string AdminID);

        Task<Appointment> CreateAppointmentAsync(string UserID, DateTime BookingStart, DateTime BookingEnd);

        Task DeleteAppointmentAsync(string UserID, int ID);

        List<Appointment> GetAppointmentsByUser(string UserID);
        List<Appointment> GetAllFutureAppointments();

        List<Appointment> GetAllAppointments();
    }
}
