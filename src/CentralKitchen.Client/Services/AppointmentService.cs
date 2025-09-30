using System.Net.Http.Json;
using CentralKitchen.Shared.Entity;
using CentralKitchen.Shared.Models.Appointments;
using MudBlazor;

namespace CentralKitchen.Client.Services;

public class AppointmentService : IAppointmentService
{
    private readonly HttpClient _http;
    private readonly ISnackbar _snackbar;

    public AppointmentService(HttpClient http, ISnackbar snackbar)
    {
        _http = http;
        _snackbar = snackbar;
    }

    public event Action? OnChange;
    public List<Appointment> Appointments { get; set; } = new List<Appointment>();
    public async Task GetAppointmentsByUser()
    {
        try
        {
            var result = await _http.GetFromJsonAsync<GetAppointmentsResponse>("api/appointments/GetAppointmentsByUser");

            if (result != null)
            {
                Appointments = result.Appointments;
            }

            OnChange?.Invoke();
        }

        catch (Exception e) 
        {
            throw e;
                    
        }
    }

    public async Task GetAllFutureAppointments()
    {
        try
        {
            var result = await _http.GetFromJsonAsync<GetAppointmentsResponse>("api/appointments/GetAllFutureAppointments");

            if (result != null)
            {
                Appointments = result.Appointments ?? new List<Appointment>();
                Console.WriteLine($"GetAllFutureAppointments: Loaded {Appointments.Count} appointments");
            }
            else
            {
                Appointments = new List<Appointment>();
                Console.WriteLine("GetAllFutureAppointments: Result is null");
            }

            OnChange?.Invoke();
        }

        catch (Exception e) 
        {
            Console.WriteLine($"Error in GetAllFutureAppointments: {e.Message}");
            Appointments = new List<Appointment>();
            throw e;
                    
        }
        
    }

    public async Task GetAllAppointments()
    {
        try
        {
            var result = await _http.GetFromJsonAsync<GetAppointmentsResponse>("api/appointments/GetAllAppointments");

            if (result != null)
            {
                Appointments = result.Appointments;
            }

            OnChange?.Invoke();
        }

        catch (Exception e) 
        {
            throw e;
                    
        }
    }

    
    public async Task CreateAppointment(CreateAppointmentRequest createAppointmentRequest)
    {
        try
        {
            if (createAppointmentRequest.BookingStart < DateTime.Now)
            {
                _snackbar.Add($"Start Date and Time Cannot be less than Current Date and Time", Severity.Error);
                return;
            }
            
            Console.WriteLine($"CreateAppointment: Creating appointment from {createAppointmentRequest.BookingStart} to {createAppointmentRequest.BookingEnd}");
            var response = await _http.PostAsJsonAsync<CreateAppointmentRequest>("api/appointments/CreateAppointment", createAppointmentRequest);
            
            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("CreateAppointment: Appointment created successfully");
                // Trigger refresh of appointments
                OnChange?.Invoke();
            }
            else
            {
                Console.WriteLine($"CreateAppointment: Failed to create appointment - {response.StatusCode}");
                _snackbar.Add($"Failed to create appointment: {response.StatusCode}", Severity.Error);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"CreateAppointment Error: {ex.Message}");
            _snackbar.Add($"Error creating appointment: {ex.Message}", Severity.Error);
            throw;
        }
    }

    public async Task UpdateAppointment(int id, CreateAppointmentRequest createAppointmentRequest)
    {
        await _http.PutAsJsonAsync<CreateAppointmentRequest>($"api/appointment/{id}", createAppointmentRequest);
    }

    public async Task DeleteAppointment(int id)
    {
        await _http.DeleteAsync($"api/appointments/DeleteAppointment/{id}");
    }
}