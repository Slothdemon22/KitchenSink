using CentralKitchen.API.Services;
using CentralKitchen.Shared.Models.Appointments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.WebSockets;
using System.Security.Claims;

namespace CentralKitchen.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _AppointmentsService;

        public AppointmentsController(IAppointmentService appointmentsService)
        {
            _AppointmentsService = appointmentsService;
        }

        [Authorize(AuthenticationSchemes = "Bearer")]
        [HttpPost("CreateAppointment")]
        public async Task<ActionResult<CreateAppointmentResponse>> CreateAppointment(CreateAppointmentRequest Request) 
        {
            var NameClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (NameClaim == null)
            {
                BadRequest("Logged out. Please Login again");
            }
            string UserID = NameClaim!.Value;

            var Result = await _AppointmentsService.CreateAppointmentAsync(Request, UserID);

            return Result;
        }
        [Authorize(AuthenticationSchemes = "Bearer")]
        [HttpDelete("DeleteAppointment/{appointmentId}")]
        public async Task<ActionResult<DeleteAppointmentResponse>> DeleteAppointment(int appointmentId)
        {
            var NameClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (NameClaim == null)
            {
                BadRequest("Logged out. Please Login again");
            }
            string UserID = NameClaim!.Value;


            return Ok(await _AppointmentsService.DeleteAppointment(appointmentId, UserID));
        }

        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin, User")]
        [HttpGet("GetAllFutureAppointments")]
        public ActionResult<GetAppointmentsResponse> GetAllFutureAppointments()
        {
            Console.WriteLine("AppointmentsController.GetAllFutureAppointments: API called");
            var result = _AppointmentsService.GetAllFutureAppointment();
            Console.WriteLine($"AppointmentsController.GetAllFutureAppointments: Service returned {result.Appointments?.Count ?? 0} appointments");
            return Ok(result);
        }
        [Authorize(AuthenticationSchemes = "Bearer")]
        [HttpGet("GetAppointmentsByUser")]

        public ActionResult<GetAppointmentsResponse> GetAppointmentsByUser()
        {
            var NameClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (NameClaim == null)
            {
                BadRequest("Logged out. Please Login again");
            }
            string UserID = NameClaim!.Value;

            return Ok(_AppointmentsService.GetAppointmentsByUser(UserID));
        }

        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin")]
        [HttpGet("GetAllAppointments")]
        public ActionResult<GetAppointmentsResponse> GetAllAppointments()
        {
            return Ok(_AppointmentsService.GetAllAppointments());
        }
    }
}
