using MiSistema.Models;

namespace MiSistema.Repositories.Interfaces
{
    public interface IPagoRepositorio
    {
        Task<List<Pago>> ListarPagos();
        Task<Pago> ObtenerPorId(string id);
        Task<Pago> CrearPago(Pago pago);
        Task<List<Pago>> ObtenerPorClienteId(int clienteId);
        Task<List<Pago>> ObtenerPorCitaId(int citaId);
        Task<Pago> ActualizarPago(Pago pago);
        Task<bool> EliminarPago(string id);
        Task<decimal> ObtenerTotalPagosPorDia(DateTime fecha);
        Task<decimal> ObtenerTotalPagosPorMes(int mes, int anio);
        Task<decimal> ObtenerTotalPagosPorSemana(DateTime fechaInicio, DateTime fechaFin);
    }
}
