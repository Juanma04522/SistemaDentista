using MiSistema.Models;
using MiSistema.Repositories.Interfaces;

namespace MiSistema.Workers
{
    public class FinalizarCitasWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<FinalizarCitasWorker> _logger;

        public FinalizarCitasWorker(IServiceProvider serviceProvider, ILogger<FinalizarCitasWorker> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Iniciando el servicio de finalización automática de citas...");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var citaRepo = scope.ServiceProvider.GetRequiredService<ICitasRepositorio>();
                        var tratamientoRepo = scope.ServiceProvider.GetRequiredService<ITratamientoRepositorio> ();
                        var todasLasCitas = await citaRepo.ListarCitas();

                        var citasActivas = todasLasCitas
                            .Where(c => c.Estatus == EstatusCita.Confirmada)
                            .ToList();

                        var ahora = DateTime.Now;

                        foreach (var cita in citasActivas)
                        {
                            int duracionTotal = 0;

                            if(cita.Estatus != EstatusCita.Confirmada)
                                continue;

                            if (cita.Detalles != null && cita.Detalles.Any())
                            {
                                duracionTotal = cita.Detalles.Sum(d => d.Tratamiento.DuracionMinutos);
                            }

                            if (duracionTotal == 0) duracionTotal = 60; 

                            var horaFin = cita.FechaCita.AddMinutes(duracionTotal);

                            if (horaFin <= ahora)
                            {
                                cita.Estatus = EstatusCita.Finalizada;
                                await citaRepo.ActualizarCita(cita);
                                _logger.LogInformation($"Cita ID {cita.Id} finalizada automáticamente.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error en el worker de finalización de citas.");
                }

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }
    }

}
