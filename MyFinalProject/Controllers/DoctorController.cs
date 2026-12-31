using Microsoft.AspNetCore.Mvc;
//using MyFinalProject.Api.Common;
using MyFinalProject.Contract;
using MyFinalProject.Services;
using Microsoft.AspNetCore.Authorization;
using MyFinalProject.Models;

namespace MyFinalProject.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorController : ControllerBase
    {
        private readonly IDoctorService _Service;
        public DoctorController(IDoctorService Service)
        {
            _Service = Service;
        }
       
        [HttpGet]
        public async Task<IActionResult> GetAllDoctors([FromServices] IDoctorService doctorService)
        {
            var doctors = await _Service.GetAllAsync();
            return Ok(doctors);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult>GetById( int id)
        {
            var doctor = await _Service.GetByIdAsync(id);
            if (doctor == null)
            {
                return NotFound(); //404 Not Found
            }

            return Ok(doctor); //200 OK with the doctor data
        }
        [Authorize(Policy = "AdminOnly")]
        [HttpPost]
        public async Task <IActionResult> CreateDoctor(CreateDoctorRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); //400 Bad Request with validation errors
            }

            var created = await _Service.CreateAsync(request);
            if (created is null )
            return BadRequest(); //400 Bad Request
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created); //201 Created with the new doctor data
        }
        [Authorize(Policy = "AdminOnly")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDoctor(int id, UpdateDoctorRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updated = await _Service.UpdateAsync(id, request);
            if (updated is null)
            {
                return NotFound();
            }

            return Ok(updated);
        }
        [Authorize(Policy = "AdminOnly")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDoctor(int id)
        {
            var doctor = await _Service.GetByIdAsync(id);
            if (doctor == null)
            {
                return NotFound();
            }
            await _Service.DeleteAsync(id);
            return NoContent();
        }
    }
}
