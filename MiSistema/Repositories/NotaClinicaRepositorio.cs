using Microsoft.EntityFrameworkCore;
using MiSistema.Conexion;
using MiSistema.Models;
using MiSistema.Repositories.Interfaces;

namespace MiSistema.Repositories
{
    public class NotaClinicaRepositorio : INotaClinica
    {
        private readonly ApplicationDbContext _context;
        public NotaClinicaRepositorio(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<NotaClinica> ActualizarNotaClinica(NotaClinica notaClinica)
        {
            _context.NotasClinicas.Update(notaClinica);
            await  _context.SaveChangesAsync();
            return notaClinica;
        }

        public async Task<NotaClinica> CrearNotaClinica(NotaClinica notaClinica)
        {
            _context.NotasClinicas.Add(notaClinica);
            await _context.SaveChangesAsync();
            return notaClinica;
        }

        public async Task<bool> EliminarNotaClinica(int id)
        {
            return await _context.NotasClinicas
                .Where(n => n.Id == id)
                .ExecuteDeleteAsync() > 0;
        }

        public async Task EliminarNotasPorClienteId(int clienteId)
        {
            await _context.NotasClinicas
                .Where(n => n.ClienteId == clienteId)
                .ExecuteDeleteAsync();
        }

        public async Task<List<NotaClinica>> ListarNotasClinicas()
        {
            return await _context.NotasClinicas
                .Include(n => n.Cliente)
                .Include(n => n.Fotos)
                .ToListAsync();
        }

        public async Task<List<NotaClinica>> ObtenerPorClienteId(int clienteId)
        {
            return await _context.NotasClinicas
                .Where(n => n.ClienteId == clienteId)
                .Include(n => n.Cliente)
                .Include(n => n.Fotos)
                .ToListAsync();

        }

        public async Task<NotaClinica> ObtenerPorId(int id)
        {
            return await _context.NotasClinicas
                .Include(n => n.Cliente)
                .Include(n => n.Fotos)
                .FirstOrDefaultAsync(n => n.Id == id);
        }
    }
}
