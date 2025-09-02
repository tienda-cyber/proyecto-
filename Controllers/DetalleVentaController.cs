using Microsoft.AspNetCore.Mvc;

namespace tienda.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DetalleVentaController : ControllerBase
    {
        // GET: /DetalleVenta
        [HttpGet]
        public IActionResult GetAll()
        {
            // Aquí iría la lógica para obtener todos los detalles de venta
            return Ok(new { mensaje = "Listado de detalles de venta" });
        }

        // GET: /DetalleVenta/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            // Aquí iría la lógica para obtener un detalle de venta por id
            return Ok(new { mensaje = $"Detalle de venta con id {id}" });
        }

        // POST: /DetalleVenta
        [HttpPost]
        public IActionResult Create([FromBody] object detalleVenta)
        {
            // Aquí iría la lógica para crear un nuevo detalle de venta
            return Created("", new { mensaje = "Detalle de venta creado" });
        }

        // PUT: /DetalleVenta/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] object detalleVenta)
        {
            // Aquí iría la lógica para actualizar un detalle de venta
            return Ok(new { mensaje = $"Detalle de venta con id {id} actualizado" });
        }

        // DELETE: /DetalleVenta/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            // Aquí iría la lógica para eliminar un detalle de venta
            return Ok(new { mensaje = $"Detalle de venta con id {id} eliminado" });
        }
    }
}