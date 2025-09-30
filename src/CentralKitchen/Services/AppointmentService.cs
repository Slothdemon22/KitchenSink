using CentralKitchen.API.Repositories;
using CentralKitchen.Shared.Entity;
using CentralKitchen.Shared.Models.Appointments;

namespace CentralKitchen.API.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _AppointmentRepository;

        public AppointmentService(IAppointmentRepository appointmentRepository)
        {
            _AppointmentRepository = appointmentRepository;
        }

        public async Task<CreateAppointmentResponse> CreateAppointmentAsync(CreateAppointmentRequest request, string UserID)
        {
            try
            {
                var NewAppointment = await _AppointmentRepository.CreateAppointmentAsync(UserID, request.BookingStart, request.BookingEnd);
            }
            catch (Exception ex)
            {
                return new CreateAppointmentResponse { IsSuccessful = false, Error = ex.Message };
            }
            return new CreateAppointmentResponse { IsSuccessful = true };
        }

        public async Task<DeleteAppointmentResponse> DeleteAppointment(int ID, string UserID)
        {
            try
            {
                await _AppointmentRepository.DeleteAppointmentAsync(UserID, ID);
            }
            catch (Exception ex)
            {
                return new DeleteAppointmentResponse { IsSuccessful = false, Error = ex.Message };
            }
            return new DeleteAppointmentResponse { IsSuccessful = true };

        }

        public GetAppointmentsResponse GetAllFutureAppointment()
        {
            List<Appointment> Result;
            try
            {
                Console.WriteLine("AppointmentService.GetAllFutureAppointment: Calling repository...");
                Result = _AppointmentRepository.GetAllFutureAppointments();
                Console.WriteLine($"AppointmentService.GetAllFutureAppointment: Repository returned {Result.Count} appointments");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"AppointmentService.GetAllFutureAppointment: Error - {ex.Message}");
                return new GetAppointmentsResponse { IsSuccessful = false, Error = ex.Message };
            }
            return new GetAppointmentsResponse { IsSuccessful = true, Error = "", Appointments = Result };
        }

        public GetAppointmentsResponse GetAppointmentsByUser(string UserID)
        {
            List<Appointment> Result;
            try
            {
                Result = _AppointmentRepository.GetAppointmentsByUser(UserID);
            }
            catch (Exception ex)
            {
                return new GetAppointmentsResponse { IsSuccessful = false, Error = ex.Message };
            }
            return new GetAppointmentsResponse { IsSuccessful = true, Error = "", Appointments = Result };
        }

        public GetAppointmentsResponse GetAllAppointments()
        {
            var Result = _AppointmentRepository.GetAllAppointments();
            return new GetAppointmentsResponse { IsSuccessful = true, Error = "", Appointments = Result };
        }
    }
}
