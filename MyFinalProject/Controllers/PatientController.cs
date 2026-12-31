using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyFinalProject.Contract;
using MyFinalProject.Data;
using Microsoft.AspNetCore.Authorization;
using MyFinalProject.Models;

namespace MyFinalProject.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        private readonly IPatientRepository _service;
        public PatientController(IPatientRepository service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var patients = await _service.GetAllAsync();
            return Ok(patients);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var patient = await _service.GetByIdAsync(id);
            if (patient == null)
                return NotFound();
            return Ok(patient);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreatePatientRequest request)
        {
            var patient = new Patient
            {
                FullName = request.fullName,
                Phone = request.phone,
                Email = request.Email
            };
            await _service.AddAsync(patient);
            await _service.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdatePatientRequest request)
        {
            var patient = await _service.GetByIdAsync(id);
            if (patient == null)
                return NotFound();
            patient.FullName = request.fullName;
            patient.Email = request.Email;
            patient.Phone = request.phone;
            await _service.SaveChangesAsync();
            return Ok(patient);
        }
        [HttpDelete("{id}")]
        public async Task <IActionResult> Delete(int id)
        {
            var patient = await _service.GetByIdAsync(id);
            if (patient == null)
                return NotFound();
            if (await _service.HasAppointmentAsync(id))
                return BadRequest("Cannot delete patient with existing appointments.");
            _service.Remove(patient);
            await _service.SaveChangesAsync();
            return NoContent();
        }
    }
}
