using CentralKitchen.Shared.Models.Appointments;

namespace CentralKitchen.API.Services
{
    public interface IAppointmentService
    {
        Task<CreateAppointmentResponse> CreateAppointmentAsync(CreateAppointmentRequest request, string UserID);
        Task<DeleteAppointmentResponse> DeleteAppointment(int ID, string UserID);
        GetAppointmentsResponse GetAppointmentsByUser(string UserID);
        GetAppointmentsResponse GetAllFutureAppointment();
        GetAppointmentsResponse GetAllAppointments();
    }
}
