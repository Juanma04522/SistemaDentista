using Microsoft.EntityFrameworkCore;
using MiSistema.Conexion;
using MiSistema.Models;
using MiSistema.Repositories.Interfaces;

namespace MiSistema.Repositories
{
    public class GastosRepositorio : IGastosRepositorio
    {

        private readonly ApplicationDbContext _context;

        public GastosRepositorio(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Gastos> ActualizarGasto(Gastos gasto)
        {
            _context.Gastos.Update(gasto);
            await _context.SaveChangesAsync();
            return gasto;
        }

        public async Task<Gastos> CrearGasto(Gastos gasto)
        {
            _context.Gastos.Add(gasto);
            await _context.SaveChangesAsync();
            return gasto;
        }

        public async Task<bool> EliminarGasto(int id)
        {
            return await _context.Gastos
                .Where(g => g.Id == id)
                .ExecuteDeleteAsync() > 0;
        }

        public async Task<List<Gastos>> ListarGastos()
        {
            return await _context.Gastos.ToListAsync();
        }

        public async Task<Gastos> ObtenerPorId(int id)
        {
            return await _context.Gastos.FindAsync(id);
        }

        public async Task<decimal> ObtenerTotalGastosPorDia(DateTime fecha)
        {
            return await _context.Gastos
                .Where(g => g.FechaGasto.Date == fecha.Date)
                .SumAsync(g => g.Monto);
        }

        public async Task<decimal> ObtenerTotalGastosPorMes(int mes, int anio)
        {
            return await _context.Gastos
                .Where(g => g.FechaGasto.Month == mes && g.FechaGasto.Year == anio)
                .SumAsync(g => g.Monto);

        }

        public async Task<decimal> ObtenerTotalGastosPorSemana(DateTime fechaInicio, DateTime fechaFin)
        {
            return await _context.Gastos
                .Where(g => g.FechaGasto.Date >= fechaInicio.Date && g.FechaGasto.Date <= fechaFin.Date)
                .SumAsync(g => g.Monto);
        }
    }
}
