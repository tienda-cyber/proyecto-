using Microsoft.AspNetCore.Mvc;

namespace tienda.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ClienteController : ControllerBase
    {
        // GET: /Cliente
        [HttpGet]
        public IActionResult GetClientes()
        {
            // Aquí iría la lógica para obtener los clientes
            return Ok(new { mensaje = "Lista de clientes" });
        }

        // GET: /Cliente/{id}
        [HttpGet("{id}")]
        public IActionResult GetCliente(int id)
        {
            // Aquí iría la lógica para obtener un cliente por id
            return Ok(new { mensaje = $"Cliente con id {id}" });
        }

        // POST: /Cliente
        [HttpPost]
        public IActionResult CrearCliente([FromBody] object cliente)
        {
            // Aquí iría la lógica para crear un cliente
            return Created("", new { mensaje = "Cliente creado" });
        }

        // PUT: /Cliente/{id}
        [HttpPut("{id}")]
        public IActionResult ActualizarCliente(int id, [FromBody] object cliente)
        {
            // Aquí iría la lógica para actualizar un cliente
            return Ok(new { mensaje = $"Cliente con id {id} actualizado" });
        }

        // DELETE: /Cliente/{id}
        [HttpDelete("{id}")]
        public IActionResult EliminarCliente(int id)
        {
            // Aquí iría la lógica para eliminar un cliente
            return Ok(new { mensaje = $"Cliente con id {id} eliminado" });
        }
    }
}