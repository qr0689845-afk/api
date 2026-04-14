using Demo.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema; // <--- Agrega este para el [Table]

using System.ComponentModel.DataAnnotations;


namespace Demo.Api.Data
{
    public class DemoDbContext : DbContext
    {
        public DemoDbContext(DbContextOptions<DemoDbContext> options) : base(options)
        {
        }
        public DbSet<RegistroPersona> RegistroPersonas { get; set; }

        public DbSet<HistorialLog> Historial_Logs { get; set; }

    }

    public class RegistroPersona
    {
        [Key]
        public string Cedula { get; set; } = null!; // llave primaria lo mas duro del sistema
        public string NombreCompleto { get; set; } = null!;
        public bool EsVisitante { get; set; }
        public bool TieneVehiculo { get; set; }
        public bool EstaEnUnet { get; set; }
        public bool HaPagado { get; set; }

    }

    [Table("Historial_log")] // <--- ESTO ES VITAL para que conecte a la tabla real
    public class HistorialLog
    {
        [Key]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
        public string? DatosJSON { get; set; } = null!;
    }

}
