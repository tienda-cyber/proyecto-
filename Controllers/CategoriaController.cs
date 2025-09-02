using Microsoft.AspNetCore.Mvc;

namespace tienda.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CategoriaController : ControllerBase
    {
        // GET: /Categoria
        [HttpGet]
        public IActionResult GetCategorias()
        {
            // Ejemplo de categorías estáticas
            var categorias = new[]
            {
                new { Id = 1, Nombre = "Electrónica" },
                new { Id = 2, Nombre = "Ropa" },
                new { Id = 3, Nombre = "Hogar" }
            };

            return Ok(categorias);
        }

        // POST: /Categoria
        [HttpPost]
        public IActionResult CrearCategoria([FromBody] CategoriaDto categoria)
        {
            // Aquí iría la lógica para guardar la categoría
            // Retornamos la categoría recibida como ejemplo
            return CreatedAtAction(nameof(GetCategorias), categoria);
        }
    }

    public class CategoriaDto
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
    }
}