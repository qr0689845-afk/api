namespace Demo.Shared; // Namespace corto y único

using System.ComponentModel.DataAnnotations.Schema;

public class RegistroPersona
{
    [System.ComponentModel.DataAnnotations.Key]
    public string Cedula { get; set; } = null!;
    public string NombreCompleto { get; set; } = null!;
    public bool EsVisitante { get; set; }
    public bool TieneVehiculo { get; set; }
}

[Table("Historial_log")]
public class HistorialLog // <-- Asegúrate de que se llame EXACTAMENTE así
{
    [Key]
    public DateTime FechaRegistro { get; set; } = DateTime.Now;
    public string DatosJSON { get; set; } = null!;
}

