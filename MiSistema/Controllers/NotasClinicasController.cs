using Microsoft.AspNetCore.Mvc;
using MiSistema.DTO;
using MiSistema.Models;
using MiSistema.Services;
using System.Runtime.CompilerServices;

namespace MiSistema.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotasClinicasController : ControllerBase
    {
        private readonly NotaClinicaServicio _notaClinicaServicio;
        public NotasClinicasController(NotaClinicaServicio notaClinicaServicio)
        {
            _notaClinicaServicio = notaClinicaServicio;
        }

        [HttpGet("cliente/{clienteId}")]
        public async Task<IActionResult> ObtenerProCliente(int clienteId)
        {
            var notas = await _notaClinicaServicio.ObtenerPorClienteId(clienteId);
            return Ok(notas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var nota = await _notaClinicaServicio.ObtenerPorID(id);
            if (nota == null)
                return NotFound();
            return Ok(nota);
        }

        [HttpPost]
        public async Task<IActionResult> CrearNota([FromForm] NotaCrearDto dto)
        {
            try
            {
                var nota = new NotaClinica
                {
                    ClienteId = dto.ClienteId,
                    Observaciones = dto.Observaciones ?? ""
                };

                var creada = await _notaClinicaServicio.CrearNota(nota, dto.Fotos);
                return CreatedAtAction(nameof(ObtenerPorId), new { id = creada.Id }, creada);
            }
            catch(Exception ex)
            {
                var mensajeError = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return BadRequest(new { mensaje = mensajeError });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarNota(int id, [FromBody] string observaciones, [FromForm] List<IFormFile> nuevasFotos )
        {
            try
            {
                var actualizada = await _notaClinicaServicio.ActualizarNota(id, observaciones, nuevasFotos);
                return Ok(actualizada);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarNota(int id)
        {
            try
            {
                var result = await _notaClinicaServicio.EliminarNota(id);
                if(result)
                    return Ok(new { mensaje = "Nota clínica eliminada correctamente" });
                
                return BadRequest(new { mensaje = "Nota clínica no encontrada" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
