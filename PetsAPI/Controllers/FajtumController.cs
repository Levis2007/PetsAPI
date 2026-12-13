using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using PetsAPI.Models;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;

namespace PetsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FajtumController : ControllerBase
    {
        private readonly PetsContext _context;

        public FajtumController(PetsContext context)
        {
            _context = context;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var fajtak = await _context.Fajta.ToListAsync();
                return Ok(fajtak);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var fajta = await _context.Fajta.FindAsync(id);
                if (fajta == null)
                {
                    return NotFound($"Fajtum with ID {id} not found.");
                }
                return Ok(fajta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("Post")]
        public async Task<IActionResult> Post(Fajtum fajta) 
        {
            try
            {
                _context.Fajta.Add(fajta);
                await _context.SaveChangesAsync();
                return Ok(fajta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("Put/{id}")]
        public async Task<IActionResult> Put(int id, Fajtum fajta) 
        {
            try
            {
                if (fajta == null)
                {
                    return BadRequest("Hiányzó adatok");
                }
                Fajtum fajtum = _context.Fajta.FirstOrDefault(f => f.Id == id);
                if (fajtum == null)
                {
                    return NotFound("Hiányzó fajta");
                }
                _context.ChangeTracker.Clear();
                _context.Fajta.Update(fajta);
                await _context.SaveChangesAsync();
                return Ok(fajta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id, Fajtum fajta) 
        {
            try
            {
                if (fajta == null)
                {
                    return BadRequest("Hiányzó adatok");
                }
                Fajtum fajtum = _context.Fajta.FirstOrDefault(f => f.Id == id);
                if (fajtum == null)
                {
                    return NotFound("Hiányzó fajta");
                }
                _context.Fajta.Remove(fajtum);
                await _context.SaveChangesAsync();
                return Ok("Sikeres törlés");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

    }
}