using Microsoft.EntityFrameworkCore;
using MiSistema.Conexion;
using MiSistema.Models;
using MiSistema.Repositories.Interfaces;

namespace MiSistema.Repositories
{
    public class HorarioRepositorio : IHorarioRepositorio

    {
        private readonly ApplicationDbContext _context;

        public HorarioRepositorio(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ConfiguracionHorario> ObtenerConfiguracionDia(DayOfWeek dia)
        {
            return await _context.ConfiguracionHorarios
                .FirstOrDefaultAsync(c => c.DiaSemana == dia);
        }

        public async Task<BloqueoAgenda> ObtenerBloqueo(DateTime fecha)
        {
            return await _context.BloqueosAgenda
                .FirstOrDefaultAsync(b => fecha.Date >= b.FechaInicio.Date && fecha.Date <= b.FechaFin.Date);
        }

        public async Task<List<BloqueoAgenda>> ObtenerBloqueosPorRango(DateTime inicio, DateTime fin)
        {
            return await _context.BloqueosAgenda
                .Where(b => b.FechaInicio < fin && b.FechaFin > inicio)
                .ToListAsync();
        }

        public async Task EliminarBloqueo(int id)
        {
            var bloqueo = await _context.BloqueosAgenda.FindAsync(id);
            if(bloqueo != null)
            {
                _context.BloqueosAgenda.Remove(bloqueo);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<ConfiguracionHorario>> ListarConfiguracionSemanal()
        {
            return await _context.ConfiguracionHorarios
                .OrderBy(c => c.DiaSemana)
                .ToListAsync();
        }

        public async Task ActualizarConfiguracion(ConfiguracionHorario configuracion)
        {
            _context.ConfiguracionHorarios.Update(configuracion);
            await _context.SaveChangesAsync();
        }

        public async Task<BloqueoAgenda> CrearBloqueo(BloqueoAgenda bloqueo)
        {
            _context.BloqueosAgenda.Add(bloqueo);
            await _context.SaveChangesAsync();
            return bloqueo;
        }   
    }
}
