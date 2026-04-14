namespace Demo.ApiClient.Models.ApiModels
{
    public class RegistroPersona
    {
        public string Cedula { get; set; } = null!; // llave primaria lo mas duro del sistema
        public string NombreCompleto { get; set; } = null!;
        public bool EsVisitante { get; set; }
        public bool TieneVehiculo { get; set; }
        public bool EstaEnUnet { get; set; }
        public bool HaPagado { get; set; }

    }
}
