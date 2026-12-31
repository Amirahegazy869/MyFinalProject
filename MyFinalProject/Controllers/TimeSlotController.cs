using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyFinalProject.Contract;
using Microsoft.AspNetCore.Authorization;
using MyFinalProject.Services;

namespace MyFinalProject.API.Controllers
{
    [ApiController]
    [Route("api/doctor/{doctorId}/timeslots")]
    public class TimeSlotController : ControllerBase
    {
        private readonly ITimeSlotService _service;

        public TimeSlotController(ITimeSlotService service) => _service = service;

        [HttpGet ]
        public async Task<IActionResult> GetAll(int doctorId, [FromQuery] bool onlyAvailable = false)
        {
            var slots = await _service.GetByDoctorAsync(doctorId, onlyAvailable);
            return slots is null ? NotFound(new { error = "Doctor not found." }) : Ok(slots);
        }
        [Authorize(Policy = "AdminOnly")]
        [HttpPost]
        public async Task<IActionResult> Create(int doctorId,[FromBody] CreateTimeSlotRequest request)
        {
            var (status, slot) = await _service.CreateAsync(doctorId, request);

            return status switch
            {
                TimeSlotStatus.DoctorNotFound => NotFound(new { error = "Doctor not found." }),
                TimeSlotStatus.InvalidTime => BadRequest(new { error = "End must be after start, and start must be in the future." }),
                TimeSlotStatus.Overlap => Conflict(new { error = "This slot overlaps with an existing one." }),
                _ => StatusCode(StatusCodes.Status201Created, slot)
            };
        }
        [Authorize(Policy = "AdminOnly")]
        [HttpDelete("{slotId}")]
        public async Task<IActionResult> Delete(int doctorId, int slotId)
        {
            var status = await _service.DeleteAsync(doctorId, slotId);

            return status switch
            {
                TimeSlotStatus.SlotNotFound => NotFound(),
                TimeSlotStatus.Booked => Conflict(new { error = "Slot is booked and cannot be deleted." }),
                _ => NoContent()
            };
        }
        [Authorize(Policy = "AdminOnly")]
        [HttpPut("{slotId}")]
        public async Task<IActionResult> Update(  int doctorId , int slotId , UpdateTimeSlotRequest request)
        {
            var (status, slot) = await _service.UpdateAsync(doctorId, slotId, request);
            return status switch
            {
                TimeSlotStatus.SlotNotFound => NotFound(),
                TimeSlotStatus.Booked => Conflict(new { error = "Slot is booked and cannot be updated." }),
                TimeSlotStatus.InvalidTime => BadRequest(new { error = "End must be after start, and start must be in the future." }),
                TimeSlotStatus.Overlap => Conflict(new { error = "This slot overlaps with an existing one." }),
                _ => Ok(slot)
            };


        }
    }
}

