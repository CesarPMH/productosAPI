using Microsoft.AspNetCore.Mvc;
using ProductosAPI.DTOs;
using ProductosAPI.Models;
using ProductosAPI.Services;

namespace ProductosAPI.Controllers
{
    /// <summary>
    /// Controlador para la gestión de productos.
    /// Proporciona endpoints RESTful para operaciones CRUD.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoService _productoService;
        private readonly ILogger<ProductosController> _logger;

        /// <summary>
        /// Constructor que inyecta las dependencias necesarias.
        /// </summary>
        /// <param name="productoService">Servicio de productos</param>
        /// <param name="logger">Logger para registrar operaciones</param>
        public ProductosController(IProductoService productoService, ILogger<ProductosController> logger)
        {
            _productoService = productoService;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene todos los productos disponibles.
        /// </summary>
        /// <returns>Lista de todos los productos</returns>
        /// <response code="200">Retorna la lista de productos</response>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductoDTO>>> ObtenerTodos()
        {
            try
            {
                _logger.LogInformation("Obteniendo todos los productos");
                var productos = await _productoService.ObtenerTodosAsync();
                var productosDTO = MapearProductosADTO(productos);
                
                _logger.LogInformation($"Se obtuvieron {productosDTO.Count()} productos");
                return Ok(productosDTO);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al obtener productos: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { mensaje = "Error interno del servidor", detalles = ex.Message });
            }
        }

        /// <summary>
        /// Obtiene un producto específico por su identificador.
        /// </summary>
        /// <param name="id">Identificador del producto</param>
        /// <returns>El producto solicitado</returns>
        /// <response code="200">Retorna el producto encontrado</response>
        /// <response code="404">El producto no fue encontrado</response>
        /// <response code="400">Identificador inválido</response>
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductoDTO>> ObtenerPorId(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { mensaje = "El identificador debe ser mayor a 0" });

                _logger.LogInformation($"Obteniendo producto con Id {id}");
                var producto = await _productoService.ObtenerPorIdAsync(id);

                if (producto == null)
                {
                    _logger.LogWarning($"Producto no encontrado: {id}");
                    return NotFound(new { mensaje = $"No se encontró un producto con Id {id}" });
                }

                var productoDTO = MapearProductoADTO(producto);
                return Ok(productoDTO);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning($"Error de validación: {ex.Message}");
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al obtener producto: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { mensaje = "Error interno del servidor", detalles = ex.Message });
            }
        }

        /// <summary>
        /// Crea un nuevo producto en el sistema.
        /// </summary>
        /// <param name="crearProductoDTO">Datos del producto a crear</param>
        /// <returns>El producto creado con su Id asignado</returns>
        /// <response code="201">El producto fue creado exitosamente</response>
        /// <response code="400">Datos inválidos</response>
        [HttpPost]
        public async Task<ActionResult<ProductoDTO>> Crear([FromBody] CrearProductoDTO crearProductoDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new { mensaje = "Datos inválidos", errores = ModelState });

                if (string.IsNullOrWhiteSpace(crearProductoDTO.Nombre))
                    return BadRequest(new { mensaje = "El nombre del producto es requerido" });

                if (crearProductoDTO.Precio <= 0)
                    return BadRequest(new { mensaje = "El precio debe ser mayor a 0" });

                if (crearProductoDTO.Stock < 0)
                    return BadRequest(new { mensaje = "El stock no puede ser negativo" });

                _logger.LogInformation($"Creando nuevo producto: {crearProductoDTO.Nombre}");

                var nuevoProducto = new Producto(
                    crearProductoDTO.Nombre,
                    crearProductoDTO.Precio,
                    crearProductoDTO.Categoria,
                    crearProductoDTO.Stock
                );

                var productoCreado = await _productoService.CrearAsync(nuevoProducto);
                var productoDTO = MapearProductoADTO(productoCreado);

                _logger.LogInformation($"Producto creado exitosamente con Id {productoCreado.Id}");

                return CreatedAtAction(nameof(ObtenerPorId), new { id = productoCreado.Id }, productoDTO);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning($"Error de validación al crear producto: {ex.Message}");
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al crear producto: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { mensaje = "Error interno del servidor", detalles = ex.Message });
            }
        }

        /// <summary>
        /// Actualiza completamente un producto existente (PUT).
        /// </summary>
        /// <param name="id">Identificador del producto a actualizar</param>
        /// <param name="actualizarProductoDTO">Nuevos datos del producto</param>
        /// <returns>El producto actualizado</returns>
        /// <response code="200">El producto fue actualizado exitosamente</response>
        /// <response code="404">El producto no fue encontrado</response>
        /// <response code="400">Datos inválidos</response>
        [HttpPut("{id}")]
        public async Task<ActionResult<ProductoDTO>> Actualizar(int id, [FromBody] ActualizarProductoDTO actualizarProductoDTO)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { mensaje = "El identificador debe ser mayor a 0" });

                if (!ModelState.IsValid)
                    return BadRequest(new { mensaje = "Datos inválidos", errores = ModelState });

                if (actualizarProductoDTO == null || (
                    string.IsNullOrEmpty(actualizarProductoDTO.Nombre) &&
                    actualizarProductoDTO.Precio == null &&
                    string.IsNullOrEmpty(actualizarProductoDTO.Categoria) &&
                    actualizarProductoDTO.Stock == null))
                {
                    return BadRequest(new { mensaje = "Debe proporcionar al menos un campo a actualizar" });
                }

                if (actualizarProductoDTO.Precio != null && actualizarProductoDTO.Precio <= 0)
                    return BadRequest(new { mensaje = "El precio debe ser mayor a 0" });

                if (actualizarProductoDTO.Stock != null && actualizarProductoDTO.Stock < 0)
                    return BadRequest(new { mensaje = "El stock no puede ser negativo" });

                _logger.LogInformation($"Actualizando producto con Id {id}");

                var productoExistente = await _productoService.ObtenerPorIdAsync(id);
                if (productoExistente == null)
                {
                    _logger.LogWarning($"Producto no encontrado para actualizar: {id}");
                    return NotFound(new { mensaje = $"No se encontró un producto con Id {id}" });
                }

                var productoActualizado = new Producto(
                    id,
                    actualizarProductoDTO.Nombre ?? productoExistente.Nombre,
                    actualizarProductoDTO.Precio ?? productoExistente.Precio,
                    actualizarProductoDTO.Categoria ?? productoExistente.Categoria,
                    actualizarProductoDTO.Stock ?? productoExistente.Stock
                );

                var resultado = await _productoService.ActualizarAsync(id, productoActualizado);
                var productoDTO = MapearProductoADTO(resultado);

                _logger.LogInformation($"Producto actualizado exitosamente: {id}");
                return Ok(productoDTO);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning($"Producto no encontrado: {ex.Message}");
                return NotFound(new { mensaje = ex.Message });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning($"Error de validación: {ex.Message}");
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al actualizar producto: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { mensaje = "Error interno del servidor", detalles = ex.Message });
            }
        }

        /// <summary>
        /// Elimina un producto del sistema.
        /// </summary>
        /// <param name="id">Identificador del producto a eliminar</param>
        /// <returns>Mensaje de confirmación</returns>
        /// <response code="204">El producto fue eliminado exitosamente</response>
        /// <response code="404">El producto no fue encontrado</response>
        /// <response code="400">Identificador inválido</response>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { mensaje = "El identificador debe ser mayor a 0" });

                _logger.LogInformation($"Eliminando producto con Id {id}");

                var resultado = await _productoService.EliminarAsync(id);
                if (!resultado)
                {
                    _logger.LogWarning($"Producto no encontrado para eliminar: {id}");
                    return NotFound(new { mensaje = $"No se encontró un producto con Id {id}" });
                }

                _logger.LogInformation($"Producto eliminado exitosamente: {id}");
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning($"Error de validación: {ex.Message}");
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al eliminar producto: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { mensaje = "Error interno del servidor", detalles = ex.Message });
            }
        }

        /// <summary>
        /// Actualiza el stock de un producto (PATCH).
        /// Permite incrementar o decrementar el stock.
        /// </summary>
        /// <param name="id">Identificador del producto</param>
        /// <param name="cantidad">Cantidad a sumar o restar del stock (negativa para restar)</param>
        /// <returns>El producto con stock actualizado</returns>
        /// <response code="200">El stock fue actualizado exitosamente</response>
        /// <response code="404">El producto no fue encontrado</response>
        /// <response code="400">Datos inválidos o operación imposible</response>
        [HttpPatch("{id}/stock")]
        public async Task<ActionResult<ProductoDTO>> ActualizarStock(int id, [FromQuery] int cantidad)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { mensaje = "El identificador debe ser mayor a 0" });

                _logger.LogInformation($"Actualizando stock del producto {id} con cantidad {cantidad}");

                var productoActualizado = await _productoService.ActualizarStockAsync(id, cantidad);
                var productoDTO = MapearProductoADTO(productoActualizado);

                _logger.LogInformation($"Stock actualizado exitosamente para producto {id}");
                return Ok(productoDTO);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning($"Producto no encontrado: {ex.Message}");
                return NotFound(new { mensaje = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning($"Operación inválida: {ex.Message}");
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning($"Error de validación: {ex.Message}");
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al actualizar stock: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { mensaje = "Error interno del servidor", detalles = ex.Message });
            }
        }

        /// <summary>
        /// Mapea un objeto Producto a ProductoDTO.
        /// </summary>
        private ProductoDTO MapearProductoADTO(Producto producto)
        {
            return new ProductoDTO
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                Precio = producto.Precio,
                Categoria = producto.Categoria,
                Stock = producto.Stock,
                Disponible = producto.Disponible,
                FechaCreacion = producto.FechaCreacion,
                FechaActualizacion = producto.FechaActualizacion
            };
        }

        /// <summary>
        /// Mapea una colección de Productos a ProductosDTOs.
        /// </summary>
        private List<ProductoDTO> MapearProductosADTO(IEnumerable<Producto> productos)
        {
            return productos.Select(MapearProductoADTO).ToList();
        }
    }
}
