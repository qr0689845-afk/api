using Demo.Api.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demo.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HistorialController : ControllerBase
    {
        private readonly DemoDbContext _context;
        public HistorialController(DemoDbContext context) => _context = context;

        [HttpGet("reset-diario-seguro")]
        public async Task<IActionResult> ResetDiario([FromQuery] string token)
        {
            // Solo si el token es correcto se ejecuta el comando
            if (token != "Sopadeñameconqueso326598")
            {
                return Unauthorized("No tienes permiso.");
            }

            var sql = "UPDATE RegistroPersonas SET TieneVehiculo = 0, EstaEnUnet = 0, HaPagado = 0";
            await _context.Database.ExecuteSqlRawAsync(sql);

            return Ok("Base de datos reseteada.");
        }

        // 1. Obtener todo
        [HttpGet]
        public async Task<ActionResult<IEnumerable<HistorialLog>>> GetLogs()
            => await _context.Historial_Logs.ToListAsync(); // Usamos Historial_Logs

        // 2. Obtener por fecha
        [HttpGet("{fecha}")]
        public async Task<ActionResult<HistorialLog>> GetLog(DateTime fecha)
        {
            var log = await _context.Historial_Logs.FindAsync(fecha);
            return log == null ? NotFound() : log;
        }

        // 3. Añadir
        [HttpPost]
        public async Task<ActionResult<HistorialLog>> PostLog(HistorialLog log)
        {
            _context.Historial_Logs.Add(log);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetLog), new { fecha = log.FechaRegistro }, log);
        }

        // 4. Editar por fecha
        [HttpPut("{fecha}")]
        public async Task<IActionResult> PutLog(DateTime fecha, HistorialLog log)
        {
            if (fecha != log.FechaRegistro) return BadRequest();
            _context.Entry(log).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 5. Eliminar
        [HttpDelete("{fecha}")]
        public async Task<IActionResult> DeleteLog(DateTime fecha)
        {
            var log = await _context.Historial_Logs.FindAsync(fecha);
            if (log == null) return NotFound();
            _context.Historial_Logs.Remove(log);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        // 6. OBTENER REGISTROS DE UN DÍA ESPECÍFICO
        // Ejemplo: api/historial/dia/2026/04/05
        [HttpGet("dia/{anio}/{mes}/{dia}")]
        public async Task<ActionResult<IEnumerable<HistorialLog>>> GetLogsPorDia(int anio, int mes, int dia)
        {
            var inicioDia = new DateTime(anio, mes, dia, 0, 0, 0);
            var finDia = new DateTime(anio, mes, dia, 23, 59, 59);

            return await _context.Historial_Logs
                .Where(x => x.FechaRegistro >= inicioDia && x.FechaRegistro <= finDia)
                .OrderByDescending(x => x.FechaRegistro) // Los más recientes primero
                .ToListAsync();
        }
    }
}
