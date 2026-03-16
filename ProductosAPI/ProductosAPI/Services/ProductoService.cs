using ProductosAPI.Models;

namespace ProductosAPI.Services
{
    /// <summary>
    /// Servicio que implementa la lógica de negocio para gestión de productos.
    /// Utiliza una colección en memoria (List) para almacenar los productos.
    /// En producción, se reemplazaría con acceso a base de datos.
    /// </summary>
    public class ProductoService : IProductoService
    {
        private static List<Producto> _productos = new List<Producto>();
        private static int _proximoId = 1;

        public ProductoService()
        {
            // Inicializar con algunos productos de ejemplo si está vacío
            if (!_productos.Any())
            {
                // Agregar productos directamente sin usar CrearAsync (que es async)
                AgregarProductoInicial("Laptop Dell", 1200.50m, "Electrónica", 5);
                AgregarProductoInicial("Mouse Logitech", 25.99m, "Accesorios", 50);
                AgregarProductoInicial("Teclado Mecánico", 89.99m, "Accesorios", 15);
                AgregarProductoInicial("Monitor LG 27", 350.00m, "Electrónica", 8);
                AgregarProductoInicial("Auriculares Sony", 199.99m, "Audio", 20);
            }
        }

        /// <summary>
        /// Agrega un producto inicial durante la construcción del servicio.
        /// </summary>
        private void AgregarProductoInicial(string nombre, decimal precio, string categoria, int stock)
        {
            var producto = new Producto(nombre, precio, categoria, stock);
            producto.SetId(_proximoId++);
            _productos.Add(producto);
        }

        /// <summary>
        /// Obtiene todos los productos disponibles.
        /// </summary>
        public async Task<IEnumerable<Producto>> ObtenerTodosAsync()
        {
            // Simular operación asíncrona
            await Task.Delay(10);
            return _productos.OrderBy(p => p.Nombre).ToList();
        }

        /// <summary>
        /// Obtiene un producto por su identificador.
        /// </summary>
        public async Task<Producto?> ObtenerPorIdAsync(int id)
        {
            // Simular operación asíncrona
            await Task.Delay(10);

            if (id <= 0)
                throw new ArgumentException("El identificador debe ser mayor a 0.", nameof(id));

            return _productos.FirstOrDefault(p => p.Id == id);
        }

        /// <summary>
        /// Crea un nuevo producto en el sistema.
        /// </summary>
        public async Task<Producto> CrearAsync(Producto producto)
        {
            // Simular operación asíncrona
            await Task.Delay(10);

            // Validaciones de negocio
            if (producto == null)
                throw new ArgumentNullException(nameof(producto), "El producto no puede ser nulo.");

            if (string.IsNullOrWhiteSpace(producto.Nombre))
                throw new ArgumentException("El nombre del producto es requerido.", nameof(producto.Nombre));

            if (producto.Precio <= 0)
                throw new ArgumentException("El precio debe ser mayor a 0.", nameof(producto.Precio));

            // Generar Id único
            producto.SetId(_proximoId++);
            producto.ActualizarFechaModificacion();

            _productos.Add(producto);

            return producto;
        }

        /// <summary>
        /// Actualiza un producto existente.
        /// </summary>
        public async Task<Producto> ActualizarAsync(int id, Producto productoDatos)
        {
            // Simular operación asíncrona
            await Task.Delay(10);

            // Validación de Id
            if (id <= 0)
                throw new ArgumentException("El identificador debe ser mayor a 0.", nameof(id));

            // Buscar el producto existente
            var productoExistente = _productos.FirstOrDefault(p => p.Id == id);
            if (productoExistente == null)
                throw new KeyNotFoundException($"No se encontró un producto con Id {id}.");

            // Validar datos de actualización
            if (productoDatos == null)
                throw new ArgumentNullException(nameof(productoDatos), "Los datos del producto no pueden ser nulos.");

            if (string.IsNullOrWhiteSpace(productoDatos.Nombre))
                throw new ArgumentException("El nombre del producto es requerido.", nameof(productoDatos.Nombre));

            if (productoDatos.Precio <= 0)
                throw new ArgumentException("El precio debe ser mayor a 0.", nameof(productoDatos.Precio));

            // Actualizar propiedades
            productoExistente.Nombre = productoDatos.Nombre;
            productoExistente.Precio = productoDatos.Precio;
            productoExistente.Categoria = productoDatos.Categoria;

            // Actualizar stock si se proporciona
            if (productoDatos.Stock != productoExistente.Stock)
            {
                int diferencia = productoDatos.Stock - productoExistente.Stock;
                productoExistente.ActualizarStock(diferencia);
            }

            productoExistente.ActualizarFechaModificacion();

            return productoExistente;
        }

        /// <summary>
        /// Elimina un producto del sistema.
        /// </summary>
        public async Task<bool> EliminarAsync(int id)
        {
            // Simular operación asíncrona
            await Task.Delay(10);

            if (id <= 0)
                throw new ArgumentException("El identificador debe ser mayor a 0.", nameof(id));

            var producto = _productos.FirstOrDefault(p => p.Id == id);
            if (producto == null)
                return false;

            return _productos.Remove(producto);
        }

        /// <summary>
        /// Actualiza el stock de un producto específico.
        /// </summary>
        public async Task<Producto> ActualizarStockAsync(int id, int cantidad)
        {
            // Simular operación asíncrona
            await Task.Delay(10);

            if (id <= 0)
                throw new ArgumentException("El identificador debe ser mayor a 0.", nameof(id));

            var producto = _productos.FirstOrDefault(p => p.Id == id);
            if (producto == null)
                throw new KeyNotFoundException($"No se encontró un producto con Id {id}.");

            // Utilizar el método del producto que valida la operación
            producto.ActualizarStock(cantidad);

            return producto;
        }
    }
}
