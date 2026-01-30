using MiSistema.Models;

namespace MiSistema.Repositories.Interfaces
{
    public interface IHistorialClinico
    {
        Task<List<HistorialClinico>> ListarHistorialesClinicos();
        Task<HistorialClinico> ObtenerPorId(int id);
        Task<HistorialClinico> CrearHistorialClinico(HistorialClinico historialClinico);
        Task<HistorialClinico> ActualizarHistorialClinico(HistorialClinico historialClinico);
        Task<bool> EliminarHistorialClinico(int id);
        Task EliminarHistorialPorClienteId(int clienteId);
        Task<HistorialClinico> ObtenerPorClienteId(int clienteId);
    }
}
