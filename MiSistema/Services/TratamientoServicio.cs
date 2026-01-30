using MiSistema.Models;
using MiSistema.Repositories.Interfaces;

namespace MiSistema.Services
{
    public class TratamientoServicio
    {
        private readonly ITratamientoRepositorio _tratamientoRepositorio;

        public TratamientoServicio(ITratamientoRepositorio tratamientoRepositorio)
        {
            _tratamientoRepositorio = tratamientoRepositorio;
        }

        public async Task<Tratamiento> CrearTratamiento(Tratamiento tratamiento)
        {
            tratamiento.Activo = true;
            return await _tratamientoRepositorio.CrearTratamiento(tratamiento);
        }

        public async Task<Tratamiento> ActualizarTratamiento(Tratamiento tratamiento)
        {
            var existente = await _tratamientoRepositorio.ObtenerPorId(tratamiento.Id);
            if (existente == null)
                throw new Exception("Tratamiento no encontrado");

            existente.Nombre = tratamiento.Nombre;
            existente.PrecioBase = tratamiento.PrecioBase;
            existente.DuracionMinutos = tratamiento.DuracionMinutos;

            return await _tratamientoRepositorio.ActualizarTratamiento(tratamiento);
        }

        public async Task<bool> EliminarTratamiento(int id)
        { 

            var tratamiento = await _tratamientoRepositorio.ObtenerPorId(id);
            if(tratamiento == null)
                return false;

            bool tieneCitas = await _tratamientoRepositorio.TieneCitasAsociadas(id);

            if (tieneCitas)
            { 
                if(tratamiento != null)
                {
                    tratamiento.Activo = false;
                    await _tratamientoRepositorio.ActualizarTratamiento(tratamiento);
                }
            }
            else
                await _tratamientoRepositorio.EliminarTratamiento(id);
            return true;
        }

        public async Task<List<Tratamiento>> ListarTratamientos(bool verTodos = false)
        {
            var todos = await _tratamientoRepositorio.ListarTratamientos();

            if(verTodos)
                return todos;
            else
                return todos.Where(t => t.Activo == true).ToList();
        }
        public async Task<Tratamiento> ObtenerPorId(int id)
        {
            return await _tratamientoRepositorio.ObtenerPorId(id);
        }

        public async Task<bool> ReactivarTratamiento(int id)
        {
            var tratamiento = await _tratamientoRepositorio.ObtenerPorId(id);
            if (tratamiento == null) return false;

            tratamiento.Activo = true;
            await _tratamientoRepositorio.ActualizarTratamiento(tratamiento);
            return true;
        }

    }
}
