using MiSistema.Models;

namespace MiSistema.Repositories.Interfaces
{
    public interface IHorarioRepositorio
    {
        Task<ConfiguracionHorario> ObtenerConfiguracionDia(DayOfWeek dia);
        Task<BloqueoAgenda> ObtenerBloqueo(DateTime fecha);
        Task<List<BloqueoAgenda>> ObtenerBloqueosPorRango(DateTime inicio, DateTime fin);
        Task EliminarBloqueo(int id);

        Task<List<ConfiguracionHorario>> ListarConfiguracionSemanal();
        Task ActualizarConfiguracion(ConfiguracionHorario configuracion);
        Task<BloqueoAgenda> CrearBloqueo(BloqueoAgenda bloqueo);
    }
}
