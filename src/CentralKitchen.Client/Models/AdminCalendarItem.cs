using Heron.MudCalendar;

namespace CentralKitchen.Client.Models;

public class AdminCalendarItem : CalendarItem
{
    public required int AppointmentId {get;set;}
}