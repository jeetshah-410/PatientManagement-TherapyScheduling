using AyurSutra.API.Entities;
using AyurSutra.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AyurSutra.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TherapyController : ControllerBase
    {
        private readonly ITherapyService _service;

        public TherapyController(ITherapyService service)
        {
            _service = service;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("create")]
        public async Task<IActionResult> Create(Therapy therapy)
        {
            return Ok(await _service.CreateTherapyAsync(therapy));
        }

        [Authorize]  // both can view
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return result == null ? NotFound() : Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, Therapy therapy)
        {
            var result = await _service.UpdateTherapyAsync(id, therapy);
            return result == null ? NotFound() : Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return await _service.DeleteTherapyAsync(id) ? Ok() : NotFound();
        }
    }
}
