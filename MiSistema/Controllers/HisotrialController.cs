using Microsoft.AspNetCore.Mvc;
using MiSistema.Models;
using MiSistema.Services;

namespace MiSistema.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HistorialController : ControllerBase
    {
        private readonly HistorialClinicoServicio _historialServicio;

        public HistorialController(HistorialClinicoServicio historialServicio)
        {
            _historialServicio = historialServicio;
        }

        [HttpGet("cliente/{clienteId}")]
        public async Task<IActionResult> ObtenerPorCliente(int clienteId)
        {
            var hisotrial = await _historialServicio.ObtenerPorClienteId(clienteId);
            if (hisotrial == null)
                return NotFound();
            return Ok(hisotrial);
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] HistorialClinico historial)
        {
            try
            {
                var nuevo = await _historialServicio.CrearHistorial(historial);
                return Ok(nuevo);
            }
            catch(Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut]
        public async Task<IActionResult> Actualizar([FromBody] HistorialClinico historial)
        {
            try
            {
                var actualizado = await _historialServicio.ActualizarHistorial(historial);
                return Ok(actualizado);
            }
            catch(Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpDelete("cliente/{clienteId}")]
        public async Task<IActionResult> Eliminar(int clienteId)
        {
            try
            {
                var result = await _historialServicio.EliminarHistorial(clienteId);
                if (result)
                    return Ok(new { mensaje = "Hisotiral Clinico eliminado correctamente" });
                return NotFound();
            }
            catch(Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
