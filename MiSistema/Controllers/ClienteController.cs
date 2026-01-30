using Microsoft.AspNetCore.Mvc;
using MiSistema.Models;
using MiSistema.Services;

namespace MiSistema.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private readonly ClienteServicio _clienteServicio;

        public ClienteController(ClienteServicio clienteServicio)
        {
            _clienteServicio = clienteServicio;
        }

        [HttpGet("paginado")]
        public async Task<IActionResult> ListarPaginado([FromQuery] string? busqueda, [FromQuery] int pagina = 1, [FromQuery] int cantidad = 10)
        { 
            var resultado = await _clienteServicio.ListarClientes(busqueda, pagina, cantidad);
            return Ok(resultado);
        }

        [HttpGet]
        public async Task<IActionResult> ListarTodos()
        {
            var clientes = await _clienteServicio.ListarClientes();
            return Ok(clientes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var cliente = await _clienteServicio.ObtenerPorId(id);
            if (cliente == null)
                return NotFound();
            return Ok(cliente);
        }

        [HttpPost]
        public async Task<IActionResult> CrearCliente([FromBody] Cliente cliente)
        {
            try
            {
                var nuevo = await _clienteServicio.CrearCliente(cliente);
                return CreatedAtAction(nameof(ObtenerPorId), new {id = nuevo.Id }, nuevo);   
            }
            catch(Exception e)
            {
                return BadRequest(new { mensaje = e.Message });
            }
        }

        [HttpPut]
        public async Task<IActionResult> ActualizarCliente([FromBody] Cliente cliente)
        {
            try
            {
                var actualizado = await _clienteServicio.ActualizarCliente(cliente);
                return Ok(actualizado);
            }
            catch(Exception e)
            {
                return BadRequest(new {mensaje = e.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarCliente(int id)
        {
            try
            {
                var result = await _clienteServicio.EliminarCliente(id);
                if (result)
                    return Ok(new { mensaje = "Cliente elminado correctamente" });
                return BadRequest(new { mensaje = "No se pudo elminar" });
            }   
            catch(Exception e)
            {
                return BadRequest(new { mensaje = e.Message });
            }
        }
    }
}
