namespace ProductosAPI.DTOs
{
    /// <summary>
    /// DTO para crear un nuevo producto.
    /// Recibe solo los datos necesarios para la creación.
    /// </summary>
    public class CrearProductoDTO
    {
        /// <summary>
        /// Nombre del producto (requerido).
        /// </summary>
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Precio del producto (debe ser > 0, requerido).
        /// </summary>
        public decimal Precio { get; set; }

        /// <summary>
        /// Categoría del producto.
        /// </summary>
        public string Categoria { get; set; } = string.Empty;

        /// <summary>
        /// Stock inicial del producto.
        /// </summary>
        public int Stock { get; set; } = 0;
    }
}
