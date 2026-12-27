using Microsoft.AspNetCore.Mvc;
using MyFinalProject.Models;
using MyFinalProject.Services;
using MyFinalProject.Contract;

namespace MyFinalProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _service;
        public AppointmentController(IAppointmentService service) => _service = service;


        [HttpPost]
        public async Task<IActionResult> Book(CreateAppointmentRequest request)
        {
            var (status, appointment) = await _service.BookAsync(request);

            return status switch
            {
                BookingStatus.PatientNotFound => NotFound(new { error = "Patient not found." }),
                BookingStatus.SlotNotFound => NotFound(new { error = "Time slot not found." }),
                BookingStatus.SlotInPast => BadRequest(new { error = "This time slot has already passed." }),
                BookingStatus.SlotTaken => Conflict(new { error = "This time slot is already booked." }),
                _ => StatusCode(StatusCodes.Status201Created, appointment)
            };
        }
        [HttpGet("patient/{patientId}")]

        public async Task<IActionResult> GetByPatient(int patientId)
        {
            var items = await _service.GetByPatientAsync(patientId);
            return items is null ? NotFound(new { error = "Patient not found." }) : Ok(items);
        }

        [HttpDelete("Id")]
        public async Task<IActionResult> Cancel(int id)
        {
            var status = await _service.CancelAsync(id);

            return status switch
            {
                BookingStatus.NotFound => NotFound(),
                BookingStatus.AlreadyCancelled => Conflict(new { error = "Appointment is already cancelled." }),
                _ => NoContent()
            };
        }










    } 
}

