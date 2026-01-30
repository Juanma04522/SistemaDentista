using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.Identity.Client;
using MiSistema.DTO;
using MiSistema.Models;
using MiSistema.Repositories.Interfaces;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;

namespace MiSistema.Services
{
    public class CitaServicio
    {
        private readonly ICitasRepositorio _citasRepositorio;
        private readonly ITratamientoRepositorio _tratamientoRepositorio;
        private readonly IClienteRepositorio _clienteRepositorio;
        private readonly IHorarioRepositorio _horarioRepositorio;

        public CitaServicio(ICitasRepositorio citasRepositorio, ITratamientoRepositorio tratamientoRepositorio, IClienteRepositorio clienteRepositorio, IHorarioRepositorio horarioRepositorio)
        {
            _citasRepositorio = citasRepositorio;
            _tratamientoRepositorio = tratamientoRepositorio;
            _clienteRepositorio = clienteRepositorio;
            _horarioRepositorio = horarioRepositorio;
        }

        public async Task<List<EventoCalendarioDTO>> ObtenerCitasParaClendario(DateTime inicio, DateTime fin)
        {
            var eventos = new List<EventoCalendarioDTO>();
            var citas = await _citasRepositorio.ObtenerCitasPorRango(inicio, fin);
            var bloqueos = await _horarioRepositorio.ObtenerBloqueosPorRango(inicio, fin);

            foreach (var cita in citas)
            {
                int duracionTotal = cita.Detalles.Any()
                    ? cita.Detalles.Sum(d => d.DuracionMinutos) : 60;

                string color = cita.Estatus switch
                {
                    EstatusCita.Confirmada => "#28a745", // Verde
                    EstatusCita.Cancelada => "#dc3545", // Rojo
                    EstatusCita.Finalizada => "#6c757d", // Gris
                    _ => "#3788d8" // Azul por defecto
                };

                eventos.Add(new EventoCalendarioDTO
                {
                    Id = cita.Id,
                    Title = $"{cita.Cliente.Nombre} ({duracionTotal} min)",
                    Start = cita.FechaCita,
                    End = cita.FechaCita.AddMinutes(duracionTotal),
                    Color = color,
                    TextColor = "#ffffff"
                });
            }

            if(bloqueos != null)
            {
                foreach(var bloqueo in bloqueos)
                {
                    eventos.Add(new EventoCalendarioDTO
                    {
                        Id = bloqueo.Id,
                        Title = $"Bloqueo: {bloqueo.Motivo}",
                        Start = bloqueo.FechaInicio,
                        End = bloqueo.FechaFin,
                        Color = "#6c757d",
                        TextColor = "#ffffff",
                        Tipo = "BloqueoAgenda"
                    });
                }
            }

            return eventos;
        }

        public async Task<List<HorarioDisponibleDTO>> ObtenerHorariosDispoinibles(SolicitudDisponibilidadDTO solicitud)
        {
            var bloqueo = await _horarioRepositorio.ObtenerBloqueo(solicitud.Fecha);

            if(bloqueo != null) return new List<HorarioDisponibleDTO>();

            var diaSemana = solicitud.Fecha.DayOfWeek;
            var config = await _horarioRepositorio.ObtenerConfiguracionDia(diaSemana);

            if(config == null || !config.EsDiaLaboral) 
                return new List<HorarioDisponibleDTO>();

            var inicioJornada = config.HoraApertura;
            var finJornada = config.HoraCierre;
            var inicioDescanso = config.HoraInicioDescanso;
            var finDescanso = config.HoraFinDescanso;



            int duracionRequerida = 0;
            foreach (var id in solicitud.TratamientoIds)
            {
                var trat = await _tratamientoRepositorio.ObtenerPorId(id);
                if (trat != null) duracionRequerida += trat.DuracionMinutos;
            }

            if (duracionRequerida == 0) duracionRequerida = 30;

            var citasDelDia = await _citasRepositorio.ObtenerPorFecha(solicitud.Fecha);

            var horarios = new List<HorarioDisponibleDTO>();
            var intervalo = TimeSpan.FromMinutes(30);
            var horaActual = inicioJornada;

            while (horaActual < finJornada)
            {
                var inicioSolicitado = solicitud.Fecha.Date + horaActual;
                var finSolicitado = inicioSolicitado.AddMinutes(duracionRequerida);

                if (finSolicitado.TimeOfDay > finJornada) break;

                bool caeEnDescanso = false;
                if(inicioDescanso.HasValue && finDescanso.HasValue)
                {
                    if(horaActual < finDescanso.Value && finSolicitado.TimeOfDay >inicioDescanso.Value)
                        caeEnDescanso = true;
                }

                if (caeEnDescanso)
                {
                    horaActual = horaActual.Add(intervalo);
                    continue;
                }



                bool ocupado = false;

                foreach (var cita in citasDelDia)
                {
                    int duracionCita = cita.Detalles.Any() ? cita.Detalles.Sum(d => d.DuracionMinutos) : 60;

                    var inicioCita = cita.FechaCita;
                    var finCita = inicioCita.AddMinutes(duracionCita);

                    if (inicioSolicitado < finCita && finSolicitado > inicioCita)
                    {
                        ocupado = true;
                        break;
                    }
                }

                if (!ocupado)
                {
                    horarios.Add(new HorarioDisponibleDTO
                    {
                        Hora = horaActual.ToString(@"hh\:mm"),
                        Disponible = true
                    });
                }

                horaActual = horaActual.Add(intervalo);
            }
            return horarios;
        }



        public async Task<Cita> CrearCita(Cita cita)
        {
            var bloqueo = await _horarioRepositorio.ObtenerBloqueo(cita.FechaCita);
            if (bloqueo != null)
            {
                throw new Exception($"No se puede agendar: El doctor tiene un bloqueo agendado ({bloqueo.Motivo}).");
            }

            var diaSemana = cita.FechaCita.DayOfWeek;
            var configHorario = await _horarioRepositorio.ObtenerConfiguracionDia(diaSemana);

            if (configHorario == null || !configHorario.EsDiaLaboral)
            {
                throw new Exception("El consultorio está cerrado este día.");
            }

            int duracionEstimada = 0;
            foreach (var d in cita.Detalles)
            {
                var t = await _tratamientoRepositorio.ObtenerPorId(d.TratamientoId);
                if (t != null)
                {   
                    duracionEstimada += t.DuracionMinutos;
                    if(d.Precio <= 0)
                        d.Precio = t.PrecioBase;
                }
            }
            if (duracionEstimada == 0) duracionEstimada = 30;



            TimeSpan horaInicioCita = cita.FechaCita.TimeOfDay;
            TimeSpan horaFinCita = horaInicioCita.Add(TimeSpan.FromMinutes(duracionEstimada));
            TimeSpan horaTopeEntrada = configHorario.HoraCierre.Subtract(TimeSpan.FromHours(1));

            if (horaInicioCita < configHorario.HoraApertura)
            {
                throw new Exception($"El consultorio abre a las {configHorario.HoraApertura}.");
            }

            if (horaInicioCita > horaTopeEntrada)
                throw new Exception($"El consultorio cierra a las {configHorario.HoraCierre}");

            if (horaFinCita > configHorario.HoraCierre)
            {
                throw new Exception($"La cita excede el horario de cierre ({configHorario.HoraCierre}).");
            }

            if (configHorario.HoraInicioDescanso.HasValue && configHorario.HoraFinDescanso.HasValue)
            {
                if (horaInicioCita < configHorario.HoraFinDescanso.Value && horaFinCita > configHorario.HoraInicioDescanso.Value)
                {
                    throw new Exception("La cita choca con el horario de descanso del doctor.");
                }
            }

            if (cita.FechaCita < DateTime.Now)
                throw new Exception("No puedes agendar citas en el pasado");

            var cliente = await _clienteRepositorio.ObtenerPorId(cita.ClienteId);
            if (cliente == null) throw new Exception("Cliente no encontrado");

            var miInicio = cita.FechaCita;
            var miFin = miInicio.AddMinutes(duracionEstimada);

            bool hayCurce = await _citasRepositorio.ExisteCruceDeHorarios(miInicio, miFin);

            if(hayCurce)
                throw new Exception("El horario seleccionado ya esta ocupado por otra cita.");

            if (cita.SerieTratamientoId.HasValue)
            {
                var ultimaCita = await _citasRepositorio.ObtenerUltimaDeSerie(cita.SerieTratamientoId.Value);
                if (ultimaCita != null)
                {
                    cita.NumeroSesion = ultimaCita.NumeroSesion + 1;
                    cita.TotalSesiones = ultimaCita.TotalSesiones;
                }
            }
            else if (cita.TotalSesiones > 1)
            {
                cita.SerieTratamientoId = Guid.NewGuid();
                cita.NumeroSesion = 1;
            }

            cita.Total = cita.Detalles.Sum(d => d.Precio);
            cita.SaldoPendiente = cita.Total;
            cita.Estatus = EstatusCita.Pendiente;

            return await _citasRepositorio.CrearCita(cita);
        }

        public async Task<Cita> ObtenerCitaPorId(int id)
        {
            return await _citasRepositorio.ObtenerPorId(id);
        }

        public async Task<List<Cita>> ListarCitas()
        {
            return await _citasRepositorio.ListarCitas();
        }

        public async Task<List<Cita>> ObtenerCitasPorCliente(int clienteId)
        {
            return await _citasRepositorio.ObtenerPorClienteId(clienteId);

        }

        public async Task<Cita> ActualizarCita(Cita cita)
        { 
            var citaExistente = await _citasRepositorio.ObtenerPorId(cita.Id);
            if(citaExistente == null)
                throw new Exception("Cita no encontrada");

            int duracionTotal = 0;

            var detallesParaCalculo = cita.Detalles != null && cita.Detalles.Any() ? cita.Detalles : citaExistente.Detalles;

            foreach (var detalle in detallesParaCalculo)
            {
                var tratamiento = await _tratamientoRepositorio.ObtenerPorId(detalle.TratamientoId);
                if (tratamiento != null)
                {
                    duracionTotal += tratamiento.DuracionMinutos;
                }
            }
            if(duracionTotal == 0)
                duracionTotal = 30;

            var miInicio = cita.FechaCita;
            var miFin = miInicio.AddMinutes(duracionTotal);

            bool hayCurce = await _citasRepositorio.ExisteCruceDeHorarios(miInicio, miFin, cita.Id);
            
            if(hayCurce)
                throw new Exception("El horario seleccionado ya esta ocupado por otra cita.");

            citaExistente.FechaCita = cita.FechaCita;
            citaExistente.ClienteId = cita.ClienteId;
            citaExistente.Estatus = cita.Estatus;

            return await _citasRepositorio.ActualizarCita(citaExistente);
        }

        public async Task<bool> EliminarCita(int citaId)
        {
            var cita = await _citasRepositorio.ObtenerPorId(citaId);
            if (cita == null)
                throw new Exception("Cita no encontrada");

            if (cita.Estatus == EstatusCita.Finalizada)
                throw new Exception("No se puede eliminar una cita ya finalizada.");
            
            return await _citasRepositorio.EliminarCita(citaId);
        }

        public async Task<Cita> CancelarCita(int citaId)
        {
            var cita = await _citasRepositorio.ObtenerPorId(citaId);
            if (cita == null)
                throw new Exception("Cita no encontrada");
            
            if (cita.Estatus == EstatusCita.Finalizada)
                throw new Exception("No se pueden cancelar citas finalizadas");
            
            cita.Estatus = EstatusCita.Cancelada;
            return await _citasRepositorio.ActualizarCita(cita);
        }

        public async Task<Cita> CambiarEstatus(int citaId, EstatusCita nuevoEstatus)
        {
            var cita = await _citasRepositorio.ObtenerPorId(citaId);
            if (cita == null)
                throw new Exception("Cita no encontrada");

            switch (nuevoEstatus)
            {
                case EstatusCita.Confirmada:
                    if (cita.Estatus != EstatusCita.Pendiente)
                        throw new Exception("Solo se pueden confirmar citas pendientes");
                    break;
                
                case EstatusCita.Finalizada:
                    if (cita.Estatus != EstatusCita.Confirmada)
                        throw new Exception("Solo se pueden finalizar citas confirmadas");
                    break;

                case EstatusCita.Cancelada:
                    if(cita.Estatus == EstatusCita.Finalizada)
                        throw new Exception("No se pueden cancelar citas finalizadas");
                    break;
            }

            cita.Estatus = nuevoEstatus;
            return await _citasRepositorio.ActualizarCita(cita);
        }

    }
}
