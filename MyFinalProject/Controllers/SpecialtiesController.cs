using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyFinalProject.Contract;
using MyFinalProject.Data;
using Microsoft.AspNetCore.Authorization;
using MyFinalProject.Services;

namespace MyFinalProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SpecialtiesController : ControllerBase
    {
        private readonly ISpecialtyService _service;
        public SpecialtiesController(ISpecialtyService service) => _service = service;
        [HttpGet]
        public async Task<ActionResult<List<SpecialtyResponse>>> GetAllAsync()
        {
            var items = await _service.GetAllAsync();
            return Ok(items);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<SpecialtyResponse>> GetByIdAsync(int id)
        {
            var item = await _service.GetByIdAsync(id);
            return item is null ? NotFound() : Ok(item);
        }
        [Authorize(Policy = "AdminOnly")]
        [HttpPost]
        public async Task<ActionResult<SpecialtyResponse>> CreateAsync(CreateSpecialtyRequest request)
        {
            var item = await _service.CreateAsync(request);
            return item is null ? Conflict() : CreatedAtAction(nameof(GetByIdAsync), new { id = item.Id }, item);
        }
    }
    
}
