namespace ProductosAPI.DTOs
{
    /// <summary>
    /// DTO para actualizar un producto existente.
    /// Todos los campos son opcionales para permitir actualizaciones parciales.
    /// </summary>
    public class ActualizarProductoDTO
    {
        /// <summary>
        /// Nombre del producto (opcional).
        /// </summary>
        public string? Nombre { get; set; }

        /// <summary>
        /// Precio del producto (opcional, debe ser > 0 si se proporciona).
        /// </summary>
        public decimal? Precio { get; set; }

        /// <summary>
        /// Categoría del producto (opcional).
        /// </summary>
        public string? Categoria { get; set; }

        /// <summary>
        /// Stock del producto (opcional).
        /// </summary>
        public int? Stock { get; set; }
    }
}
