using MiSistema.Models;

namespace MiSistema.Repositories.Interfaces
{
    public interface ICitasRepositorio
    {
        Task<List<Cita>> ListarCitas();
        Task<List<Cita>> ObtenerPorFecha(DateTime fechaCita);
        Task<List<Cita>> ObtenerPorClienteId(int clienteId);
        Task<List<Cita>> ObtenerCitasPorRango(DateTime inicio, DateTime fin);
        Task<Cita> ObtenerPorId(int id);
        Task<Cita> CrearCita(Cita cita);
        Task<Cita> ActualizarCita(Cita cita);
        Task<bool> EliminarCita(int id);
        Task EliminarCitasPorClienteId(int clienteId);
        Task<bool> EsFechaDisponible(DateTime fechaCita);
        Task<decimal> CalcularTotalCita(int citaId);
        Task<Cita> ObtenerUltimaDeSerie(Guid serieId);
        Task<bool> ExisteCruceDeHorarios(DateTime inicio, DateTime fin, int? cidaIdExcluir = null);
    }
}
