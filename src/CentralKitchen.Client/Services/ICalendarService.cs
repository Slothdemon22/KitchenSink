using CentralKitchen.Client.Models;
using CentralKitchen.Shared.Entity;
using Heron.MudCalendar;
using Microsoft.AspNetCore.Components;

namespace CentralKitchen.Client.Services;

public interface ICalendarService
{
    event Action? OnChange;
    public List<MyCalendarItem> CalendarItems { get; set; }
    Task GetAllFurtherAppointments();
    Task GetAllFurtherAppointmentsAdmin();
    Task GetAllAppointments();
    Task GetAllHolidays();

}