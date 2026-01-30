using MiSistema.Models;

namespace MiSistema.Repositories.Interfaces
{
    public interface INotaClinica
    {
        Task<List<NotaClinica>> ListarNotasClinicas();
        Task<NotaClinica> ObtenerPorId(int id);
        Task<NotaClinica> CrearNotaClinica(NotaClinica notaClinica);
        Task<NotaClinica> ActualizarNotaClinica(NotaClinica notaClinica);
        Task<bool> EliminarNotaClinica(int id);
        Task EliminarNotasPorClienteId(int clienteId);
        Task<List<NotaClinica>> ObtenerPorClienteId(int clienteId);
    }
}
