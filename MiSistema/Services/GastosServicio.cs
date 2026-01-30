using MiSistema.Models;
using MiSistema.Repositories;
using System.Reflection.Metadata.Ecma335;

namespace MiSistema.Services
{
    public class GastosServicio
    {
        private readonly GastosRepositorio _gastosRepo;

        public GastosServicio(GastosRepositorio gastosRepos)
        {
            _gastosRepo = gastosRepos;
        }

        public async Task<List<Gastos>> ListarGastos()
        {
            return await _gastosRepo.ListarGastos();
        }

        public async Task<Gastos> ObtenerPorId(int id)
        {
            return await _gastosRepo.ObtenerPorId(id);
        }

        public async Task<Gastos> CrearGasto(Gastos gasto)
        {
            return await _gastosRepo.CrearGasto(gasto);
        }

        public async Task<Gastos> ActualizarGasto(Gastos gasto)
        {
            return await _gastosRepo.ActualizarGasto(gasto);
        }

        public async Task<bool> EliminarGasto(int id)
        {
            return await _gastosRepo.EliminarGasto(id);
        }

        public async Task<decimal> ObtenerTotalGastosPorDia(DateTime fecha)
        {
            return await _gastosRepo.ObtenerTotalGastosPorDia(fecha);
        }

        public async Task<decimal> ObtenerTotalGastosPorMes(int mes, int anio)
        {
            return await _gastosRepo.ObtenerTotalGastosPorMes(mes, anio);
        }

        public async Task<decimal> ObtenerTotalGastosPorSemana(DateTime fechaInicio, DateTime fechaFin)
        {
            return await _gastosRepo.ObtenerTotalGastosPorSemana(fechaInicio, fechaFin);
        }
    }
}
