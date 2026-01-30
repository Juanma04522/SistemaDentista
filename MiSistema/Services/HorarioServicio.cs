using MiSistema.Models;
using MiSistema.Repositories.Interfaces;

namespace MiSistema.Services
{
    public class HorarioServicio
    {
        private readonly IHorarioRepositorio _horarioRepositorio;

        public HorarioServicio(IHorarioRepositorio horarioRepositorio)
        {
            _horarioRepositorio = horarioRepositorio;
        }   

        public async Task<List<ConfiguracionHorario>> ObtenerConfiguracionSemanal()
        {
            var semana = await _horarioRepositorio.ListarConfiguracionSemanal();
            return semana;
        }

        public async Task ActualizarHorarioDia(ConfiguracionHorario config)
        {
            if(config.HoraApertura >= config.HoraCierre)
                throw new Exception("La hora de apertura debe ser anterior a la hora de cierre.");

            if(config.HoraInicioDescanso.HasValue && config.HoraFinDescanso.HasValue)
            { 
                if(config.HoraInicioDescanso.Value >= config.HoraFinDescanso.Value)
                    throw new Exception("La hora de inicio del descanso debe ser anterior a la hora de fin del descanso.");

                if (config.HoraInicioDescanso.Value < config.HoraApertura || config.HoraFinDescanso.Value > config.HoraCierre)
                    throw new Exception("El horario de descanso debe de ser dentro del horario laboral.");
            }

            var existente = await _horarioRepositorio.ObtenerConfiguracionDia(config.DiaSemana);
            if (existente == null)
                throw new Exception($"No se encontro configuracion para el dia {config.DiaSemana}");

            existente.EsDiaLaboral = config.EsDiaLaboral;
            existente.HoraApertura = config.HoraApertura;
            existente.HoraCierre = config.HoraCierre;
            existente.HoraInicioDescanso = config.HoraInicioDescanso;
            existente.HoraFinDescanso = config.HoraFinDescanso;

            await _horarioRepositorio.ActualizarConfiguracion(existente);
        }

        public async Task<List<BloqueoAgenda>> ObtenerBloqueosFuturos()
        {
            DateTime hoy = DateTime.Today;
            DateTime futuro = hoy.AddYears(2);

            return await _horarioRepositorio.ObtenerBloqueosPorRango(hoy, futuro);
        }

        public async Task<BloqueoAgenda> CrearBloqueo(BloqueoAgenda bloqueo)
        {
            if (bloqueo.FechaFin < bloqueo.FechaInicio)
                throw new Exception("La fecha de fin no puede ser anterior a la de inicio");

            if (bloqueo.FechaInicio.Date < DateTime.Now.Date)
                throw new Exception("No puedes bloquera fechas en el pasado.");

            return await _horarioRepositorio.CrearBloqueo(bloqueo);
        }

        public async Task EliminarBloqueo(int id)
        {
            await _horarioRepositorio.EliminarBloqueo(id);
        }

    }
}
