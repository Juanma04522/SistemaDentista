namespace MiSistema.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string FechaNacimiento { get; set; }
        public List<Cita> Citas { get; set; } = new List<Cita>();
        public List<Pago> Pagos { get; set; } = new List<Pago>();

        public HistorialClinico? HistorialClinico { get; set; }
        public List<NotaClinica> NotasClinicas { get; set; } = new List<NotaClinica>();

    }
}
