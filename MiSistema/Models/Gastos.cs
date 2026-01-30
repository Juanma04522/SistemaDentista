namespace MiSistema.Models
{
    public class Gastos
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaGasto { get; set; }

    }
}
