using ProductosAPI.Models;

namespace ProductosAPI.Services
{
    /// <summary>
    /// Interfaz que define las operaciones CRUD para la gestión de productos.
    /// Sigue el patrón de contrato de servicio para inyección de dependencias.
    /// </summary>
    public interface IProductoService
    {
        /// <summary>
        /// Obtiene todos los productos del sistema.
        /// </summary>
        /// <returns>Lista de todos los productos.</returns>
        Task<IEnumerable<Producto>> ObtenerTodosAsync();

        /// <summary>
        /// Obtiene un producto específico por su identificador.
        /// </summary>
        /// <param name="id">Identificador del producto</param>
        /// <returns>El producto si existe, null en caso contrario.</returns>
        Task<Producto?> ObtenerPorIdAsync(int id);

        /// <summary>
        /// Crea un nuevo producto en el sistema.
        /// </summary>
        /// <param name="producto">Objeto Producto con los datos a crear</param>
        /// <returns>El producto creado con su Id asignado.</returns>
        /// <exception cref="ArgumentException">Se lanza si los datos del producto son inválidos.</exception>
        Task<Producto> CrearAsync(Producto producto);

        /// <summary>
        /// Actualiza un producto existente.
        /// </summary>
        /// <param name="id">Identificador del producto a actualizar</param>
        /// <param name="productoDatos">Datos nuevos del producto</param>
        /// <returns>El producto actualizado.</returns>
        /// <exception cref="KeyNotFoundException">Se lanza si el producto no existe.</exception>
        /// <exception cref="ArgumentException">Se lanza si los datos de actualización son inválidos.</exception>
        Task<Producto> ActualizarAsync(int id, Producto productoDatos);

        /// <summary>
        /// Elimina un producto del sistema.
        /// </summary>
        /// <param name="id">Identificador del producto a eliminar</param>
        /// <returns>true si el producto fue eliminado, false si no existía.</returns>
        Task<bool> EliminarAsync(int id);

        /// <summary>
        /// Actualiza el stock de un producto.
        /// </summary>
        /// <param name="id">Identificador del producto</param>
        /// <param name="cantidad">Cantidad a sumar o restar del stock</param>
        /// <returns>El producto con stock actualizado.</returns>
        /// <exception cref="KeyNotFoundException">Se lanza si el producto no existe.</exception>
        /// <exception cref="InvalidOperationException">Se lanza si la operación es inválida.</exception>
        Task<Producto> ActualizarStockAsync(int id, int cantidad);
    }
}
