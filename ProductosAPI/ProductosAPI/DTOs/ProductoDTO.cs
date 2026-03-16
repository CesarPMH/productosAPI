namespace ProductosAPI.DTOs
{
    /// <summary>
    /// DTO para transferir datos de un producto en respuestas.
    /// Utilizado para GET y respuestas de creación/actualización.
    /// </summary>
    public class ProductoDTO
    {
        /// <summary>
        /// Identificador único del producto.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nombre del producto.
        /// </summary>
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Precio del producto.
        /// </summary>
        public decimal Precio { get; set; }

        /// <summary>
        /// Categoría del producto.
        /// </summary>
        public string Categoria { get; set; } = string.Empty;

        /// <summary>
        /// Stock disponible del producto.
        /// </summary>
        public int Stock { get; set; }

        /// <summary>
        /// Indica si el producto está disponible.
        /// </summary>
        public bool Disponible { get; set; }

        /// <summary>
        /// Fecha de creación del producto.
        /// </summary>
        public DateTime FechaCreacion { get; set; }

        /// <summary>
        /// Fecha de última actualización del producto.
        /// </summary>
        public DateTime FechaActualizacion { get; set; }
    }
}
