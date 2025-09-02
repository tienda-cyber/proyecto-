using Microsoft.AspNetCore.Mvc;

namespace tienda.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class VentaController : ControllerBase
    {
        // GET: /Venta
        [HttpGet]
        public IActionResult GetVentas()
        {
            // Aquí iría la lógica para obtener las ventas
            return Ok(new { mensaje = "Listado de ventas" });
        }

        // POST: /Venta
        [HttpPost]
        public IActionResult CrearVenta([FromBody] object venta)
        {
            // Aquí iría la lógica para crear una venta
            return Ok(new { mensaje = "Venta creada exitosamente" });
        }
    }
}