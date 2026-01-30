using Microsoft.AspNetCore.Mvc;
using MiSistema.Services;
using MiSistema.Models;

namespace MiSistema.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GastosController : ControllerBase
    {
        private readonly GastosServicio _gastosServicio;

        public GastosController(GastosServicio gastosServicio)
        {
            _gastosServicio = gastosServicio;
        }

        [HttpGet]
        public async Task<IActionResult> Listar() 
        { 
            return Ok( await _gastosServicio.ListarGastos());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var gasto = await _gastosServicio.ObtenerPorId(id);
            if (gasto == null)
                return NotFound();
            return Ok(gasto);
        }

        [HttpPost]
        public async Task<IActionResult> CrearGasto([FromBody] Gastos gasto)
        {
            try
            {
                var creado = await _gastosServicio.CrearGasto(gasto);
                return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut]
        public async Task<IActionResult> ActualizarGastos([FromBody] Gastos gasto)
        {
            try
            {
                var actualizado = await _gastosServicio.ActualizarGasto(gasto);
                return Ok(actualizado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarGasto(int id)
        { 
            var result = await _gastosServicio.EliminarGasto(id);
            if(result)
                return Ok( new { mensaje = "Gasto eliminado correctamente" });
            return NotFound();
        }

        [HttpGet("total/dia")]
        public async Task<IActionResult> TotalDia([FromQuery] DateTime fecha)
        {
            var total = await _gastosServicio.ObtenerTotalGastosPorDia(fecha);
            return Ok( new { fecha = fecha, total });
        }

        [HttpGet("total/mes")]
        public async Task<IActionResult> TotalMes([FromQuery] int anio, [FromQuery] int mes)
        {
            var total = await _gastosServicio.ObtenerTotalGastosPorMes(mes, anio);
            return Ok( new { anio, mes, total });
        }

    }
}
