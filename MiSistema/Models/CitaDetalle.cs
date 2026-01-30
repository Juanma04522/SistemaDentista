using System.Text.Json.Serialization;

namespace MiSistema.Models
{
    public class CitaDetalle
    {
        public int Id { get; set; }
        public int CitaId { get; set; }

        [JsonIgnore]
        public Cita? Cita { get; set; }
        public int TratamientoId { get; set; }
        [JsonIgnore]
        public Tratamiento? Tratamiento { get; set; }

        public decimal Precio { get; set; }
        public int DuracionMinutos { get; set; }
        public string? Observaciones { get; set; }
    }
}
