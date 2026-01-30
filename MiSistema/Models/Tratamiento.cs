namespace MiSistema.Models
{
    public class Tratamiento
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal PrecioBase { get; set; }

        public int DuracionMinutos { get; set; }
        public bool Activo { get; set; } = true;

    }
}
