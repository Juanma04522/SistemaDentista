using Microsoft.EntityFrameworkCore;
using MiSistema.Conexion;
using MiSistema.Models;
using MiSistema.Repositories.Interfaces;
using System.Runtime.CompilerServices;

namespace MiSistema.Repositories
{
    public class TratamientoRepositorio : ITratamientoRepositorio
    {
        private readonly ApplicationDbContext _context;

        public TratamientoRepositorio(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Tratamiento> ActualizarTratamiento(Tratamiento tratamiento)
        {
            _context.Tratamientos.Update(tratamiento);
            await _context.SaveChangesAsync();
            return tratamiento;
        }

        public async Task<Tratamiento> CrearTratamiento(Tratamiento tratamiento)
        {
            _context.Tratamientos.Add(tratamiento);
            await _context.SaveChangesAsync();
            return tratamiento;
        }

        public async Task<bool> EliminarTratamiento(int id)
        {
            return await _context.Tratamientos
                .Where(t => t.Id == id)
                .ExecuteDeleteAsync() > 0;

        }

        public async Task<List<Tratamiento>> ListarTratamientos()
        {
            return await _context.Tratamientos.ToListAsync();
        }

        public async Task<Tratamiento> ObtenerPorId(int id)
        {
            return await _context.Tratamientos
                .FindAsync(id);
        }

        public async Task<bool> TieneCitasAsociadas(int tratamientoId)
        {
            return await _context.Set<CitaDetalle>()
                .AnyAsync(dc => dc.TratamientoId == tratamientoId);
        }

    }
}
