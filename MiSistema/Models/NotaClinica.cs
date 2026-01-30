using System.Text.Json.Serialization;

namespace MiSistema.Models
{
    public class NotaClinica
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        [JsonIgnore]
        public Cliente Cliente { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string? Procedimiento { get; set; }
        public string? Observaciones { get; set; }

        public List<FotoNota> Fotos { get; set; } = new();

    }
}
