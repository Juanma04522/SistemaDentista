using Microsoft.AspNetCore.Mvc;
using MiSistema.DTO;
using MiSistema.Models;
using MiSistema.Services;

namespace MiSistema.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CitasController : ControllerBase
    {
        private readonly CitaServicio _citaServicio;

        public CitasController(CitaServicio citaServicio)
        {
            _citaServicio = citaServicio;
        }

        [HttpGet("calendario")]
        public async Task<IActionResult> ObtenerParaCalendario([FromQuery] DateTime start, [FromQuery] DateTime end)
        {
            var eventos = await _citaServicio.ObtenerCitasParaClendario(start, end);
            return Ok(eventos);
        }

        [HttpPost("disponibilidad")]
        public async Task<IActionResult> VerificarDisponibilidad([FromBody] SolicitudDisponibilidadDTO solicitud)
        {
            var horarios = await _citaServicio.ObtenerHorariosDispoinibles(solicitud);
            return Ok(horarios);
        }

        [HttpGet]
        public async Task<IActionResult> ListarCitas()
        {
            var citas = await _citaServicio.ListarCitas();
            return Ok(citas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var cita = await _citaServicio.ObtenerCitaPorId(id);
            if (cita == null) return NotFound();
            return Ok(cita);
        }

        [HttpGet("cliente/{clienteId}")]
        public async Task<IActionResult> ObtenerPorCliente(int clienteId)
        {
            var citas = await _citaServicio.ObtenerCitasPorCliente(clienteId);
            return Ok(citas);
        }

        [HttpPost]
        public async Task<IActionResult> CrearCita([FromBody] Cita cita)
        {
            try
            {
                var nuevaCita = await _citaServicio.CrearCita(cita);
                return CreatedAtAction(nameof(ObtenerPorId), new { id = nuevaCita.Id }, nuevaCita);
            }
            catch(Exception e)
            {
                return BadRequest(new { mensaje = e.Message });
            }
        }

        [HttpPut]
        public async Task<IActionResult> ActualizarCita([FromBody] Cita cita)
        {
            try
            {
                var actualizada = await _citaServicio.ActualizarCita(cita);
                return Ok(actualizada);
            }
            catch(Exception e)
            {
                return BadRequest(new { mensaje = e.Message });
            }
        }

        [HttpPut("cancelar/{id}")]
        public async Task<IActionResult> CancelarCita(int id)
        {
            try
            {
                var cita = await _citaServicio.CancelarCita(id);
                return Ok(new { mensaje = "Cita cancelada", cita });
            }
            catch(Exception e)
            {
                return BadRequest(new { mensaje = e.Message });
            }
        }

        [HttpPut("estatus")]
        public async Task<IActionResult> CambiarEstatus([FromBody] CambiarEstatusDTO dto)
        {
            try
            {
                var cita = await _citaServicio.CambiarEstatus(dto.CitaId, dto.NuevoEstatus);
                return Ok(cita);
            }
            catch(Exception e)
            {
                return BadRequest(new { mensaje = e.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarCita(int id)
        {
            try
            {
                var resultado = await _citaServicio.EliminarCita(id);
                if (resultado) 
                    return Ok(new { mensaje = "Cita eliminada" });

                return BadRequest(new { mensaje = "No se pudo eliminar la cita" });
            }
            catch(Exception e)
            {
                return BadRequest(new { mensaje = e.Message });
            }
        }
    }
}
