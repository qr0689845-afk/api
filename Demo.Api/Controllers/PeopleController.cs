using Demo.Api.Data;
using Demo.Api.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demo.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonasController : ControllerBase
    {
        private readonly DemoDbContext _context;

        public PersonasController(DemoDbContext context)
        {
            _context = context;
        }

        // GET: api/personas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RegistroPersona>>> GetPersonas()
        {
            // Esta línea va al servidor SQL de site4now y trae la lista
            return await _context.RegistroPersonas.ToListAsync();
        }

        // POST: api/personas (Para CREAR nuevas personas desde el cuestionario de MAUI)
        [HttpPost]
        public async Task<ActionResult<RegistroPersona>> PostPersona(RegistroPersona persona)
        {
            _context.RegistroPersonas.Add(persona);
            try
            {
                await _context.SaveChangesAsync(); // Guarda en SQL Server de site4now
            }
            catch (DbUpdateException)
            {
                if (PersonaExists(persona.Cedula)) return Conflict(); // Evita cédulas duplicadas
                else throw;
            }

            return CreatedAtAction(nameof(GetPersonas), new { id = persona.Cedula }, persona);
        }

        // DELETE: api/personas/12345 (Para ELIMINAR por Cédula)
        [HttpDelete("{cedula}")]
        public async Task<IActionResult> DeletePersona(string cedula)
        {
            var persona = await _context.RegistroPersonas.FindAsync(cedula);
            if (persona == null) return NotFound();

            _context.RegistroPersonas.Remove(persona);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Método auxiliar para verificar si existe la cédula
        private bool PersonaExists(string cedula)
        {
            return _context.RegistroPersonas.Any(e => e.Cedula == cedula);
        }
        // GET: api/personas/12345 (Buscar uno solo)
        [HttpGet("{cedula}")]
        public async Task<ActionResult<RegistroPersona>> GetPersona(string cedula)
        {
            var persona = await _context.RegistroPersonas.FindAsync(cedula);
            if (persona == null) return NotFound();
            return persona;
        }

        // PUT: api/personas/12345 (Actualizar)
        [HttpPut("{cedula}")]
        public async Task<IActionResult> PutPersona(string cedula, RegistroPersona persona)
        {
            if (cedula != persona.Cedula) return BadRequest();

            _context.Entry(persona).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PersonaExists(cedula)) return NotFound();
                else throw;
            }

            return NoContent();
        }

    }
}
