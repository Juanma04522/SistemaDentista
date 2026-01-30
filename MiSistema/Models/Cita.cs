using System.Text.Json.Serialization;

namespace MiSistema.Models
{
    public class Cita
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        [JsonIgnore]
        public Cliente? Cliente { get; set; }

        public Guid? SerieTratamientoId { get; set; }

        public int NumeroSesion { get; set; } = 1;

        public int TotalSesiones { get; set; } = 1;
        public DateTime FechaCita { get; set; }
        public List<CitaDetalle>? Detalles { get; set; } = new List<CitaDetalle>();
        public decimal Total { get; set; } = 0;
        public decimal SaldoPendiente { get; set; }
        public EstatusCita Estatus { get; set; } = EstatusCita.Pendiente;


    }
    public enum EstatusCita
    {
        Pendiente,
        Confirmada,
        Finalizada,
        Pagada,
        Cancelada
    }
}
