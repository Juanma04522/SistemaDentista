using MiSistema.Models;
using MiSistema.Repositories.Interfaces;

namespace MiSistema.Services
{
    public class HistorialClinicoServicio
    {
        private readonly IHistorialClinico _historialClinico;
        private readonly IClienteRepositorio _clienteRepositorio;

        public HistorialClinicoServicio(IHistorialClinico historialClinico, IClienteRepositorio clienteRepositorio)
        {
            _historialClinico = historialClinico;
            _clienteRepositorio = clienteRepositorio;
        }

        public async Task<List<HistorialClinico>> ListarHistoriales()
        {
            return await _historialClinico.ListarHistorialesClinicos();
        }

        public async Task<HistorialClinico> ObtenerPorClienteId(int clienteId)
        {
            return await _historialClinico.ObtenerPorClienteId(clienteId);
        }

        public async Task<HistorialClinico> CrearHistorial(HistorialClinico historial)
        {
            var cliente = await _clienteRepositorio.ObtenerPorId(historial.ClienteId);
            if (cliente == null) throw new Exception("Cliente no encontrado");

            var existente = await _historialClinico.ObtenerPorClienteId(historial.ClienteId);

            if (existente != null) throw new Exception("El cliente ya tiene un historial clínico registrado. Use la opcion de ACTUALIZAR");

            return await _historialClinico.CrearHistorialClinico(historial);

        }

        public async Task<HistorialClinico> ActualizarHistorial(HistorialClinico historial)
        {
            var cliente = await _clienteRepositorio.ObtenerPorId(historial.ClienteId);
            if (cliente == null) throw new Exception("Cliente no encontrado");
            
            var existente = await _historialClinico.ObtenerPorClienteId(historial.ClienteId);
            if (existente == null) throw new Exception("El cliente no tiene un historial clínico registrado. Use la opcion de CREAR");

            existente.Alergias = historial.Alergias;
            existente.Enfermedades = historial.Enfermedades;
            existente.MedicamentosActuales = historial.MedicamentosActuales;
            existente.TipoSangre = historial.TipoSangre;
            existente.Observaciones = historial.Observaciones;

            return await _historialClinico.ActualizarHistorialClinico(existente);
        }

        public async Task<bool> EliminarHistorial(int clienteId)
        {
            var cliente = await _clienteRepositorio.ObtenerPorId(clienteId);
            if (cliente == null) throw new Exception("Cliente no encontrado");
            
            var existente = await _historialClinico.ObtenerPorClienteId(clienteId);
            if (existente == null) throw new Exception("El cliente no tiene un historial clínico registrado.");
           
            return await _historialClinico.EliminarHistorialClinico(existente.Id);
        }
    }
}
