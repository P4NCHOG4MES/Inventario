using Microsoft.AspNetCore.Mvc;
using Inventario.Modelo; 

namespace Inventario.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoController : ControllerBase
    {

        public static List<producto> ProductosDB = new List<producto> {
            new producto { Id = 1, Nombre = "Laptop ASUS ROG", Descripcion = "16GB RAM, RTX 4060", Precio = 1250.00m, Stock = 5, Categoria = "Computadoras" },
            new producto { Id = 2, Nombre = "Mouse Logitech G502", Descripcion = "Mouse gaming inalámbrico", Precio = 120.00m, Stock = 15, Categoria = "Periféricos" },
            new producto { Id = 3, Nombre = "Monitor Samsung 24\"", Descripcion = "Monitor FHD 75Hz", Precio = 150.50m, Stock = 12, Categoria = "Periféricos" }
        };


        [HttpGet]
        public IActionResult ObtenerProductos()
        {
            if (ProductosDB == null || ProductosDB.Count == 0)
            {
                return NotFound("No hay productos en el inventario.");
            }
            return Ok(ProductosDB);
        }


        [HttpGet("{id}")]
        public IActionResult ObtenerProductoPorId(int id)
        {
            var producto = ProductosDB.FirstOrDefault(p => p.Id == id);

            if (producto == null)
            {
                return NotFound($"El producto con ID {id} no existe.");
            }
            return Ok(producto);
        }
        [HttpPost]
        public IActionResult AgregarProducto(producto nuevoProducto)
        {
  
            nuevoProducto.Id = ProductosDB.Count > 0 ? ProductosDB.Max(p => p.Id) + 1 : 1;

            ProductosDB.Add(nuevoProducto);

            return Ok(nuevoProducto);
        }


        [HttpPut("{id}")]
        public IActionResult EditarProducto(int id, producto productoActualizado)
        {
            var productoExistente = ProductosDB.FirstOrDefault(p => p.Id == id);

            if (productoExistente == null)
            {
                return NotFound("Producto no encontrado para editar.");
            }

  
            productoExistente.Nombre = productoActualizado.Nombre;
            productoExistente.Descripcion = productoActualizado.Descripcion;
            productoExistente.Precio = productoActualizado.Precio;
            productoExistente.Stock = productoActualizado.Stock;
            productoExistente.Categoria = productoActualizado.Categoria;

            return Ok(productoExistente);
        }


        [HttpDelete("{id}")]
        public IActionResult EliminarProducto(int id)
        {
            var producto = ProductosDB.FirstOrDefault(p => p.Id == id);

            if (producto == null)
            {
                return NotFound("Producto no encontrado para eliminar.");
            }

            ProductosDB.Remove(producto);
            return Ok("Producto eliminado exitosamente.");
        }
    }
}