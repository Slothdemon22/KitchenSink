using CentralKitchen.Client.Models;
using CentralKitchen.Shared.Entity;
using Heron.MudCalendar;
namespace CentralKitchen.Client.Services;

public class CalendarService : ICalendarService
{
    private readonly IAppointmentService _appointmentService;

    public CalendarService(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;



    }

    public event Action? OnChange;
    public List<MyCalendarItem> CalendarItems { get; set; } = new List<MyCalendarItem>();
    public List<AdminCalendarItem> AdminCalendarItems { get; set; } = new List<AdminCalendarItem>();

    private List<Appointment> Appointments = new List<Appointment>();
    
    public async Task GetAllFurtherAppointments()
    {
        CalendarItems = new List<MyCalendarItem>();
        try
        {
            await _appointmentService.GetAllFutureAppointments();
            Appointments = _appointmentService.Appointments ?? new List<Appointment>();
        }

        catch (Exception e)
        {
            Console.WriteLine($"Error in GetAllFurtherAppointments: {e.Message}");
            Appointments = new List<Appointment>();
            throw e;

        }

        if (Appointments != null)
        {
            Console.WriteLine($"CalendarService: Processing {Appointments.Count} appointments");
            foreach (var appointment in Appointments)
            {
                if (appointment != null)
                {
                    Console.WriteLine($"CalendarService: Adding appointment {appointment.ID} - {appointment.BookingStart} to {appointment.BookingEnd}");
                    CalendarItems.Add(new MyCalendarItem
                    {
                        Start = appointment.BookingStart,
                        End = appointment.BookingEnd,
                        Text = appointment.User?.UserName ?? "Unknown User",
                        AppointmentId = appointment.ID
                    });
                }
            }
        }

        Console.WriteLine($"CalendarService: Created {CalendarItems.Count} calendar items");
        // Notify after calendar items are populated
        OnChange?.Invoke();
    }
    
    public async Task GetAllFurtherAppointmentsAdmin()
    {
        AdminCalendarItems = new List<AdminCalendarItem>();
        try
        {
            await _appointmentService.GetAllFutureAppointments();
            Appointments = _appointmentService.Appointments ?? new List<Appointment>();
        }

        catch (Exception e)
        {
            Console.WriteLine($"Error in GetAllFurtherAppointmentsAdmin: {e.Message}");
            Appointments = new List<Appointment>();
            throw e;

        }

        if (Appointments != null)
        {
            foreach (var appointment in Appointments)
            {
                if (appointment != null)
                {
                    AdminCalendarItems.Add(new AdminCalendarItem
                    {
                        Start = appointment.BookingStart,
                        End = appointment.BookingEnd,
                        Text = appointment.User?.UserName ?? "Unknown User",
                        AppointmentId = appointment.ID
                    });
                }
            }
        }

        // Notify after calendar items are populated
        OnChange?.Invoke();
        
    }
    

    public Task GetAllAppointments()
    {
        throw new NotImplementedException();
    }
    
    
    public async Task GetAllHolidays()
    {
        CalendarItems = new List<MyCalendarItem>();
        
        DateTime _currentDate = DateTime.Now.Date;
        DateTime _selectedDate = _currentDate;
        
        TimeSpan _startTime =  new TimeSpan(0, 0, 0);
        TimeSpan _endTime = new TimeSpan(24, 0, 0);
        
// Find the next Friday
        while (_selectedDate.DayOfWeek != DayOfWeek.Friday)
        {
            _selectedDate = _selectedDate.AddDays(1);
        }

// Add calendar items for each appointment

            CalendarItems.Add(new MyCalendarItem
            {
                Start = _selectedDate + _startTime,
                End = _selectedDate + _endTime,
                Text = "Holiday",
                AppointmentId = 0
            });
        
    }
}