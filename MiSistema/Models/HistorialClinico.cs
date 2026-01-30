namespace MiSistema.Models
{
    public class HistorialClinico
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public Cliente? Cliente { get; set; }
        public string Alergias { get; set; }
        public string Enfermedades { get; set; }
        public string MedicamentosActuales { get; set; }
        public string TipoSangre { get; set; }
        public string? Observaciones { get; set; }
        
    }
}
