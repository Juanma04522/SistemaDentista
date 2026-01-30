using Microsoft.AspNetCore.Mvc;
using MiSistema.Models;
using MiSistema.Services;

namespace MiSistema.Controllers
{
    public class HorarioController : ControllerBase
    {
        private readonly HorarioServicio _horarioServicio;

        public HorarioController(HorarioServicio horarioServicio)
        {
            _horarioServicio = horarioServicio;
        }

        [HttpGet("semanal")]
        public async Task<IActionResult> ObtenerHorarioSemanal()
        {
            var semana = await _horarioServicio.ObtenerConfiguracionSemanal();
            return Ok(semana);
        }

        [HttpPut("actualizar-dia")]
        public async Task<IActionResult> ActualizarDia([FromBody] ConfiguracionHorario config)
        {
            try
            {
                await _horarioServicio.ActualizarHorarioDia(config);
                return Ok(new { mensaje = "Horario actualizado correctamente" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }


        [HttpGet("bloqueos")]
        public async Task<IActionResult> ObtenerBloqueo()
        {
            var bloqueos = await _horarioServicio.ObtenerBloqueosFuturos();
            return Ok(bloqueos);
        }

        [HttpPost("bloqueos")]
        public async Task<IActionResult> CrearBloqueo([FromBody] BloqueoAgenda bloqueo)
        {
            try
            {
                var nuevoBloqueo = await _horarioServicio.CrearBloqueo(bloqueo);
                return Ok(nuevoBloqueo);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }


        }

        [HttpDelete("bloqueos/{id}")]
        public async Task<IActionResult> EliminarBloqueo(int id)
        {
            try
            {
                await _horarioServicio.EliminarBloqueo(id);
                return Ok(new { mensaje = "Bloqueo eliminado correctamente" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });

            }
        }
    }
}
