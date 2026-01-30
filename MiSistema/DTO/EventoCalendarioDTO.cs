namespace MiSistema.DTO
{
    public class EventoCalendarioDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string Color { get; set; }
        public string TextColor { get; set; }
        public string Tipo { get; set; }
    }
}
