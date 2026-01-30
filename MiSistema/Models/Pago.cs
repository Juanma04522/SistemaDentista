using System.Text.Json.Serialization;

namespace MiSistema.Models
{
    public class Pago
    {
        public string Id { get; set; }
        public int ClienteId { get; set; }
        [JsonIgnore]
        public Cliente Cliente { get; set; }
        public int? CitaId { get; set; }
        [JsonIgnore]
        public Cita Cita { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaPago { get; set; }
        public MetodoPago MetodoPago { get; set; }
        public EstatusPago Estatus { get; set; }
        public string? MpPaymentIntentId { get; set; }

        public string? TipoIntegracion { get; set; }

        public string? DispositivoId { get; set; }

    }
    public enum MetodoPago
    {
        Efectivo,
        TarjetaCredito,
        TarjetaDebito,
        Transferencia,
        Deposito,
        MercadoPago
    }
    public enum EstatusPago
    {
        Pendiente, 
        Aprobado,   
        Rechazado,  
        EnProceso,  
        Cancelado,  
        Reembolsado
    }
}

