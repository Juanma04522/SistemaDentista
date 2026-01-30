using Microsoft.AspNetCore.Mvc;
using MiSistema.Models;
using MiSistema.Services;
using System.Runtime.CompilerServices;

namespace MiSistema.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TratamientoController : ControllerBase
    {
        private readonly TratamientoServicio _tratamientoServicio;

        public TratamientoController(TratamientoServicio tratamientoServicio)
        {
            _tratamientoServicio = tratamientoServicio;
        }

        [HttpGet]
        public async Task<IActionResult> ListarTratamientos() 
        {
            var tratamientos = await _tratamientoServicio.ListarTratamientos();
            return Ok(tratamientos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var tratamiento = await _tratamientoServicio.ObtenerPorId(id);
            if (tratamiento == null)
                return NotFound();
            return Ok(tratamiento);
        }

        [HttpPost]
        public async Task<IActionResult> CrearTratamiento([FromBody] Tratamiento tratamiento)
        {
            var nuevo = await _tratamientoServicio.CrearTratamiento(tratamiento);
            return Ok(nuevo);
        }

        [HttpPut]
        public async Task<IActionResult> Actualizar([FromBody] Tratamiento tratamiento)
        {
            var actualizado = await _tratamientoServicio.ActualizarTratamiento(tratamiento);
            return Ok(actualizado);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var resultado = await _tratamientoServicio.EliminarTratamiento(id);
            if(resultado)
                return Ok(new {mensaje = "Tratamiento desactivado correctamente" });

            return NotFound(new {mensaje = "Tratamiento no encontrado" });
        }

    }
}
