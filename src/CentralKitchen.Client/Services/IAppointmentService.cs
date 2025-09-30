using CentralKitchen.Shared.Entity;
using CentralKitchen.Shared.Models.Appointments;

namespace CentralKitchen.Client.Services;

public interface IAppointmentService
{
    event Action? OnChange;
    public List<Appointment> Appointments { get; set; }
    Task GetAppointmentsByUser();
    Task GetAllFutureAppointments();
    Task GetAllAppointments();
    Task CreateAppointment(CreateAppointmentRequest createAppointmentRequest);
    Task UpdateAppointment(int id, CreateAppointmentRequest createAppointmentRequest);
    Task DeleteAppointment(int id);
}