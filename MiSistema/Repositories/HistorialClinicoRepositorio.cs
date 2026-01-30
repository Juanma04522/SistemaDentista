using Microsoft.EntityFrameworkCore;
using MiSistema.Conexion;
using MiSistema.Models;
using MiSistema.Repositories.Interfaces;

namespace MiSistema.Repositories
{
    public class HistorialClinicoRepositorio : IHistorialClinico
    { 
        
        private readonly ApplicationDbContext _context;

        public HistorialClinicoRepositorio(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<HistorialClinico> ActualizarHistorialClinico(HistorialClinico historialClinico)
        {
            _context.HistorialesClinicos.Update(historialClinico);
            await _context.SaveChangesAsync();
            return historialClinico;

        }

        public async Task<HistorialClinico> CrearHistorialClinico(HistorialClinico historialClinico)
        {
            _context.HistorialesClinicos.Add(historialClinico);
            await _context.SaveChangesAsync();
            return historialClinico;
        }

        public async Task<bool> EliminarHistorialClinico(int id)
        {
            return await _context.HistorialesClinicos
                .Where(h => h.Id == id)
                .ExecuteDeleteAsync() > 0;
        }

        public async Task EliminarHistorialPorClienteId(int clienteId)
        {
             await _context.HistorialesClinicos
                .Where(h => h.ClienteId == clienteId)
                .ExecuteDeleteAsync();

        }

        public async Task<List<HistorialClinico>> ListarHistorialesClinicos()
        {
            return await _context.HistorialesClinicos
                .Include(h => h.Cliente)
                .ToListAsync();
        }

        public async Task<HistorialClinico> ObtenerPorId(int id)
        {
            return await _context.HistorialesClinicos
                .Include(h => h.Cliente)
                .FirstOrDefaultAsync(h => h.Id == id);
        }

        public async Task<HistorialClinico> ObtenerPorClienteId(int clienteId)
        {
            return await _context.HistorialesClinicos
                .Include(h => h.Cliente)
                .FirstOrDefaultAsync(h => h.ClienteId == clienteId);
        }
    }
}
