using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using TechnicianService.models;
using TechnicianService.Repository;

namespace TechnicianService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
  
    public class TechniciansController : ControllerBase
    {
        private readonly TechnicianRepository _repository;

        public TechniciansController(TechnicianRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Technician>>> GetAll()
        {
            var items = await _repository.GetAllAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Technician>> GetById(string id)
        {
            var item = await _repository.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpGet("e/{id}")]
        public async Task<ActionResult<Technician>> GetByIde(string id)
        {
            var ite = await _repository.GetByIdeAsync(id);
            if (ite == null) return NotFound();
            return Ok(ite);
        }

        [HttpPost]
        public async Task<ActionResult<Technician>> Create(Technician technician)
        {
            var created = await _repository.AddAsync(technician);
            return CreatedAtAction(nameof(GetById), new { id = created.TechnicianId }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, Technician technician)
        {
            if (id != technician.TechnicianId) return BadRequest();

            var updated = await _repository.UpdateAsync(technician);
            if (updated == null) return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repository.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }

        [HttpGet("getid/{email}")]
        public IActionResult GetTechnicianId([FromRoute] string email)
        {
            if (string.IsNullOrEmpty(email))
                return BadRequest("Email is required.");

            var techId = _repository.GetTechnicianIdByEmail(email);

            if (techId == null)
                return NotFound("Technician not found.");

            return Ok(techId);
        }
    }
}
