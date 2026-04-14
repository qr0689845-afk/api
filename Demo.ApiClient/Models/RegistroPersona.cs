using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Demo.Shared; // Namespace corto y único

public class RegistroPersona
{
    [System.ComponentModel.DataAnnotations.Key]
    public string Cedula { get; set; } = null!;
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


