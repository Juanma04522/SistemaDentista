namespace MiSistema.Models
{
    public class BloqueoAgenda
    {
        public int Id { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string Motivo { get; set; }
    }
}
