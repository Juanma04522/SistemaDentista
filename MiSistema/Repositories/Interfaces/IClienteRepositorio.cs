using MiSistema.DTO;
using MiSistema.Models;

namespace MiSistema.Repositories.Interfaces
{
    public interface IClienteRepositorio
    {
        Task<List<Cliente>> ListarClientes();
        Task<Cliente> ObtenerPorId(int id);
        Task<Cliente> CrearCliente(Cliente cliente);
        Task<Cliente> ActualizarCliente(Cliente cliente);
        Task<bool> EliminarCliente(int id);

        Task<PaginacionRespuesta<Cliente>> ListarClientes(string? busqueda, int pagina, int cantidad);
        Task<bool> ExisteCliente(string nombre, string telefono, int? idExluir = null);
    }
}
