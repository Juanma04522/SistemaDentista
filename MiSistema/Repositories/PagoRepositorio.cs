using Microsoft.EntityFrameworkCore;
using MiSistema.Conexion;
using MiSistema.Models;
using MiSistema.Repositories.Interfaces;

namespace MiSistema.Repositories
{
    public class PagoRepositorio : IPagoRepositorio
    {

        private readonly ApplicationDbContext _context;

        public PagoRepositorio(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Pago> ActualizarPago(Pago pago)
        {
            _context.Pagos.Update(pago);
            await _context.SaveChangesAsync();
            return pago;
        }

        public async Task<Pago> CrearPago(Pago pago)
        {
            _context.Pagos.Add(pago);
            await _context.SaveChangesAsync();
            return pago;
        }

        public async Task<bool> EliminarPago(string id)
        {
            return await _context.Pagos
                .Where(p => p.Id == id)
                .ExecuteDeleteAsync() > 0;
        }

        public async Task<List<Pago>> ListarPagos()
        {
            return await _context.Pagos.ToListAsync();
        }

        public async Task<List<Pago>> ObtenerPorCitaId(int citaId)
        {
            return await _context.Pagos
                .Where(p => p.CitaId == citaId)
                .ToListAsync();
        }

        public async Task<List<Pago>> ObtenerPorClienteId(int clienteId)
        {
            return await _context.Pagos
                .Where(p => p.ClienteId == clienteId)
                .ToListAsync();
        }

        public async Task<Pago> ObtenerPorId(string id)
        {
            return await _context.Pagos.FindAsync(id);
        }

        public async Task<decimal> ObtenerTotalPagosPorDia(DateTime fecha)
        {
            return await _context.Pagos
                .Where(p => p.FechaPago.Date == fecha)
                .SumAsync(p => p.Monto);
        }

        public async Task<decimal> ObtenerTotalPagosPorMes(int mes, int anio)
        {
            return await _context.Pagos
                .Where(p => p.FechaPago.Month == mes && p.FechaPago.Year == anio)
                .SumAsync (p => p.Monto);
        }

        public async Task<decimal> ObtenerTotalPagosPorSemana(DateTime fechaInicio, DateTime fechaFin)
        {
            return await _context.Pagos
                .Where(p => p.FechaPago.Date >= fechaInicio.Date && p.FechaPago.Date <= fechaFin.Date)
                .SumAsync(p => p.Monto);
        }
    }
}
