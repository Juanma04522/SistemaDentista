using Microsoft.EntityFrameworkCore;
using MiSistema.Conexion;
using MiSistema.Models;
using MiSistema.Repositories.Interfaces;

namespace MiSistema.Repositories
{
    public class CitaRepositorio : ICitasRepositorio
    {

        private readonly ApplicationDbContext _context;

        public CitaRepositorio(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Cita>> ListarCitas()
        {
            return await _context.Citas
                .Include(c => c.Cliente)
                .Include(c => c.Detalles)
                .ToListAsync();
        }

        public async Task<List<Cita>> ObtenerPorFecha(DateTime fechaCita)
        {
            var fecha = fechaCita.Date;
            return await _context.Citas
                .Include(c => c.Cliente)
                .Where(c => c.FechaCita.Date == fecha).ToListAsync();
        }

        public async Task<List<Cita>> ObtenerPorClienteId(int clienteId)
        {
            return await _context.Citas
                .Include(c => c.Detalles).ThenInclude(n => n.Tratamiento)
                .Where(c => c.ClienteId == clienteId)
                .ToListAsync();
        }

        public async Task<List<Cita>> ObtenerCitasPorRango(DateTime inicio, DateTime fin)
        {
            return await _context.Citas
                .Include(c => c.Cliente)
                .Where(c => c.FechaCita.Date >= inicio.Date && c.FechaCita.Date <= fin.Date)
                .ToListAsync();
        }

        public async Task<Cita> ObtenerPorId(int id)
        {
            return await _context.Citas
                .Include(c => c.Cliente)
                .Include(c => c.Detalles).ThenInclude(n => n.Tratamiento)
                .FirstOrDefaultAsync(c => c.Id == id);

        }

        public async Task<Cita> CrearCita(Cita cita)
        {
            _context.Citas.Add(cita);
            await _context.SaveChangesAsync();
            return cita;
        }

        public async Task<Cita> ActualizarCita(Cita cita)
        {
            _context.Citas.Update(cita);
            await _context.SaveChangesAsync();
            return cita;
        }

        public async Task<bool> EliminarCita(int id)
        {
            return await _context.Citas
                .Where(c => c.Id == id)
                .ExecuteDeleteAsync() > 0;
        }

        public async Task EliminarCitasPorClienteId(int clienteId)
        {
            await _context.Citas
                  .Where(c => c.ClienteId == clienteId)
                  .ExecuteDeleteAsync();
        }

        public async Task<bool> EsFechaDisponible(DateTime fechaCita)
        {
            return !await _context.Citas.AnyAsync(c => c.FechaCita == fechaCita);
        }

        public async Task<decimal> CalcularTotalCita(int citaId)
        {
            var cita = await _context.Citas
                .Include(c => c.Detalles)
                .ThenInclude(c => c.Tratamiento)
                .FirstOrDefaultAsync(c => c.Id == citaId);

            if (cita == null) return 0;

            return cita.Detalles.Sum(d => d.Tratamiento.PrecioBase);
        }

        public async Task<Cita> ObtenerUltimaDeSerie(Guid serieId)
        {
            return await _context.Citas
                .Where(c => c.SerieTratamientoId == serieId)
                .OrderByDescending(c => c.NumeroSesion)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> ExisteCruceDeHorarios(DateTime inicio, DateTime fin, int? citaIdExcluir = null)
        {
            var query = _context.Citas.Where(c => c.Estatus != EstatusCita.Cancelada);

            if (citaIdExcluir.HasValue)
                query = query.Where(c => c.Id != citaIdExcluir.Value);

            return await query.AnyAsync(C =>
                C.FechaCita < fin &&
                C.FechaCita.AddMinutes(C.Detalles.Any() ? C.Detalles.Sum(d => d.DuracionMinutos) : 30) > inicio);
        }

    }
}
