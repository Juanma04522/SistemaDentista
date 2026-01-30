using MiSistema.Models;

namespace MiSistema.Repositories.Interfaces
{
    public interface IGastosRepositorio
    {
        public Task<List<Gastos>> ListarGastos();
        public Task<Gastos> ObtenerPorId(int id);
        public Task<Gastos> CrearGasto(Gastos gasto);
        public Task<Gastos> ActualizarGasto(Gastos gasto);
        public Task<bool> EliminarGasto(int id);
        public Task<decimal> ObtenerTotalGastosPorDia(DateTime fecha);
        public Task<decimal> ObtenerTotalGastosPorMes(int mes, int anio);
        public Task<decimal> ObtenerTotalGastosPorSemana(DateTime fechaInicio, DateTime fechaFin);
    }
}
