using MiSistema.Models;

namespace MiSistema.Repositories.Interfaces
{
    public interface ITratamientoRepositorio
    {
        Task<List<Tratamiento>> ListarTratamientos();
        Task<Tratamiento> ObtenerPorId(int id);
        Task<Tratamiento> CrearTratamiento(Tratamiento tratamiento);
        Task<Tratamiento> ActualizarTratamiento(Tratamiento tratamiento);
        Task<bool> EliminarTratamiento(int id);
        Task<bool> TieneCitasAsociadas(int tratamientoId);
    }
}
