using System.Text.Json.Serialization;

namespace MiSistema.Models
{
    public class FotoNota
    {
        public int Id { get; set; }
        public string UrlFoto { get; set; }
        public string? Descripcion { get; set; }
        public DateTime FechaSubida { get; set; }
        public int NotaClinicaId { get; set; }
        [JsonIgnore]
        public NotaClinica NotaClinica { get; set; }

    }
}
