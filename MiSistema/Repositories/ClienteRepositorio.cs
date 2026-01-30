using Microsoft.EntityFrameworkCore;
using MiSistema.Conexion;
using MiSistema.DTO;
using MiSistema.Models;
using MiSistema.Repositories.Interfaces;


namespace MiSistema.Repositories
{
    public class ClienteRepositorio : IClienteRepositorio
    {
        private readonly ApplicationDbContext _context;

        public ClienteRepositorio(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PaginacionRespuesta<Cliente>> ListarClientes(string? busqueda, int pagina, int cantidad)
        {
            var query = _context.Clientes.AsQueryable();
            if (!string.IsNullOrEmpty(busqueda))
            {
                query = query.Where(c => c.Nombre.Contains(busqueda) || c.Telefono.Contains(busqueda));
            }
            var totalRegistros = await query.CountAsync();
            var totalPaginas = (int)Math.Ceiling(totalRegistros / (double)cantidad);
            var clientes = await query
                .Skip((pagina - 1) * cantidad)
                .Take(cantidad)
                .ToListAsync();
            return new PaginacionRespuesta<Cliente>
            {
                Items = clientes,
                PaginaActual = pagina,
                TotalPaginas = totalPaginas,
                TotalRegistros = totalRegistros
            };
        }

        public async Task<List<Cliente>> ListarClientes()
        {
            return await _context.Clientes.ToListAsync();
        }

        public async Task<Cliente> ObtenerPorId(int id)
        {
            return await _context.Clientes
                .Include(c => c.HistorialClinico)
                .Include(c => c.Citas)
                .Include(c => c.Pagos)
                .Include(c => c.NotasClinicas).ThenInclude(n => n.Fotos)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Cliente> CrearCliente(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            return cliente;
        }

        public async Task<Cliente> ActualizarCliente(Cliente cliente)
        {
            _context.Clientes.Update(cliente);
            await _context.SaveChangesAsync();
            return cliente;
        }

        public async Task<bool> EliminarCliente(int id)
        {
            return await _context.Clientes
                .Where(c => c.Id == id)
                .ExecuteDeleteAsync() > 0;
        }

        public async Task<bool> ExisteCliente(string nombre, string telefono, int? idExcluir = null)
        {
            var query = _context.Clientes.AsQueryable();
            query = query.Where(c => c.Nombre.Trim().ToLower() == nombre.Trim().ToLower() && c.Telefono.Trim() == telefono.Trim());

            if(idExcluir.HasValue)
                query = query.Where(c => c.Id != idExcluir.Value);

            return await query.AnyAsync();
        }
    }
}
