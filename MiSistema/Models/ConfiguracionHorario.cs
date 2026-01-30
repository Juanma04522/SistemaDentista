namespace MiSistema.Models
{
    public class ConfiguracionHorario
    {
        public int Id { get; set; }
        public DayOfWeek DiaSemana { get; set; }
        public TimeSpan HoraApertura { get; set; }
        public TimeSpan HoraCierre { get; set; }
        public bool EsDiaLaboral { get; set; }

        public TimeSpan? HoraInicioDescanso { get; set; }
        public TimeSpan? HoraFinDescanso { get; set; }
    }
}
