using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyFinalProject.Contract;
using MyFinalProject.Services;

namespace MyFinalProject.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]  
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _service;

        public AppointmentController(IAppointmentService service) => _service = service;

        // number of patient from token 
        private int? CurrentPatientId =>
            int.TryParse(User.FindFirstValue("patientId"), out var id) ? id : null;

        [HttpPost]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> Book(CreateAppointmentRequest request)
        {
            if (CurrentPatientId is null)
                return StatusCode(StatusCodes.Status403Forbidden, new { error = "No patient profile on this account." });

            var (status, appointment) = await _service.BookAsync(CurrentPatientId.Value, request);

            return status switch
            {
                BookingStatus.PatientNotFound => NotFound(new { error = "Patient not found." }),
                BookingStatus.SlotNotFound => NotFound(new { error = "Time slot not found." }),
                BookingStatus.SlotInPast => BadRequest(new { error = "This time slot has already passed." }),
                BookingStatus.SlotTaken => Conflict(new { error = "This time slot is already booked." }),
                _ => StatusCode(StatusCodes.Status201Created, appointment)
            };
        }

        [HttpGet("my")]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> GetMine()
        {
            if (CurrentPatientId is null)
                return StatusCode(StatusCodes.Status403Forbidden, new { error = "No patient profile on this account." });

            var items = await _service.GetByPatientAsync(CurrentPatientId.Value);
            return items is null ? NotFound() : Ok(items);
        }

        [HttpGet("patient/{patientId}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetByPatient(int patientId)
        {
            var items = await _service.GetByPatientAsync(patientId);
            return items is null ? NotFound(new { error = "Patient not found." }) : Ok(items);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Cancel(int id)
        {
            var status = await _service.CancelAsync(id, CurrentPatientId, User.IsInRole("Admin"));

            return status switch
            {
                BookingStatus.NotFound => NotFound(),
                BookingStatus.Forbidden => StatusCode(StatusCodes.Status403Forbidden,
                    new { error = "You can only cancel your own appointments." }),
                BookingStatus.AlreadyCancelled => Conflict(new { error = "Appointment is already cancelled." }),
                _ => NoContent()
            };
        }
        [HttpGet("report")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Report() => Ok(await _service.GetReportAsync());
    }
}

