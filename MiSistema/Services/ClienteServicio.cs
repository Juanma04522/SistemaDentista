using System.Runtime.CompilerServices;
using MiSistema.Repositories.Interfaces;
using MiSistema.Models;
using MiSistema.DTO;
using MiSistema.Conexion;

namespace MiSistema.Services
{
    public class ClienteServicio
    {
        private readonly IClienteRepositorio _clienteRepositorio;
        private readonly ICitasRepositorio _citasRepositorio;
        private readonly IHistorialClinico _historialClinicoRepositorio;
        private readonly INotaClinica _notaClinicaRepositorio;
        private readonly ApplicationDbContext _context;
        public ClienteServicio(IClienteRepositorio clienteRepositorio, ICitasRepositorio citasRepositorio, IHistorialClinico historialClinico, INotaClinica notaClinica, ApplicationDbContext context)
        {
            _clienteRepositorio = clienteRepositorio;
            _citasRepositorio = citasRepositorio;
            _historialClinicoRepositorio = historialClinico;
            _notaClinicaRepositorio = notaClinica;
            _context = context;
        }
        
        public async Task<PaginacionRespuesta<Cliente>> ListarClientes(string? busqueda, int pagina, int cantidad)
        {
            if (pagina < 1) pagina = 1;
            if (cantidad < 1) cantidad = 10;

            return await _clienteRepositorio.ListarClientes(busqueda, pagina, cantidad);
        }


        public async Task<List<Cliente>> ListarClientes()
        {
            return await _clienteRepositorio.ListarClientes();
        }

        public async Task<Cliente> ObtenerPorId(int id)
        {
            return await _clienteRepositorio.ObtenerPorId(id);
        }

        public async Task<Cliente> CrearCliente(Cliente cliente)
        {
            bool existeNombre = await _clienteRepositorio.ExisteCliente(cliente.Nombre, cliente.Telefono);
            if (existeNombre)
                throw new Exception($"El cliente '{cliente.Nombre}' con telefono {cliente.Telefono} ya esta registrado.");

            return await _clienteRepositorio.CrearCliente(cliente);
        }

        public async Task<Cliente> ActualizarCliente(Cliente cliente)
        {
            var existeCliente = await _clienteRepositorio.ObtenerPorId(cliente.Id);
            if (existeCliente == null)
            {
                throw new Exception($"El cliente con id '{cliente.Id}' no existe.");
            }

            bool existeOtroCliente = await _clienteRepositorio.ExisteCliente(cliente.Nombre, cliente.Telefono, cliente.Id);
            if (existeOtroCliente)
            {
                throw new Exception($"El cliente '{cliente.Nombre}' con telefono {cliente.Telefono} ya esta registrado.");
            }

            existeCliente.Nombre = cliente.Nombre;
            existeCliente.Telefono = cliente.Telefono;
            existeCliente.FechaNacimiento = cliente.FechaNacimiento;

            return await _clienteRepositorio.ActualizarCliente(existeCliente);
        }

        public async Task<bool> EliminarCliente(int id)
        {
            var existeCliente = await _clienteRepositorio.ObtenerPorId(id);
            if (existeCliente == null)
            {
                throw new Exception($"El cliente con id '{id}' no existe.");
            }

            bool tieneCitas = existeCliente.Citas.Any(c => c.Estatus == EstatusCita.Pendiente || c.Estatus == EstatusCita.Confirmada);

            if(tieneCitas)
                throw new Exception("No se puede eliminar el cliente porque tiene citas pendientes o confirmadas.");

            decimal saldoPendientes = existeCliente.Citas.Sum(c => c.SaldoPendiente);

            if(saldoPendientes > 0)
                throw new Exception($"No se puede eliminar: Tiene una deuda de ${saldoPendientes} pendiente.");

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                await _citasRepositorio.EliminarCitasPorClienteId(id);
                await _notaClinicaRepositorio.EliminarNotasPorClienteId(id);
                await _historialClinicoRepositorio.EliminarHistorialPorClienteId(id);

                var resultado = await _clienteRepositorio.EliminarCliente(id);
                await transaction.CommitAsync();
                return resultado;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
