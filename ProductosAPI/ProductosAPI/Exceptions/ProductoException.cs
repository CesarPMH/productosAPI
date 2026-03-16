namespace ProductosAPI.Exceptions
{
    /// <summary>
    /// Excepción base personalizada para la API de productos.
    /// </summary>
    public class ProductoException : Exception
    {
        /// <summary>
        /// Constructor con mensaje.
        /// </summary>
        public ProductoException(string mensaje) : base(mensaje) { }

        /// <summary>
        /// Constructor con mensaje e excepción interna.
        /// </summary>
        public ProductoException(string mensaje, Exception excepcionInterna) 
            : base(mensaje, excepcionInterna) { }
    }

    /// <summary>
    /// Excepción lanzada cuando un producto no es encontrado.
    /// </summary>
    public class ProductoNoEncontradoException : ProductoException
    {
        /// <summary>
        /// Constructor con ID del producto.
        /// </summary>
        public ProductoNoEncontradoException(int id) 
            : base($"No se encontró un producto con Id {id}.") { }
    }

    /// <summary>
    /// Excepción lanzada cuando hay validación de datos inválida.
    /// </summary>
    public class ProductoValidacionException : ProductoException
    {
        /// <summary>
        /// Constructor con mensaje de validación.
        /// </summary>
        public ProductoValidacionException(string mensaje) 
            : base($"Error de validación: {mensaje}") { }
    }

    /// <summary>
    /// Excepción lanzada cuando se intenta una operación inválida de stock.
    /// </summary>
    public class StockInsuficienteException : ProductoException
    {
        /// <summary>
        /// Constructor con detalles de stock.
        /// </summary>
        public StockInsuficienteException(int stockActual, int cantidadRequerida) 
            : base($"Stock insuficiente. Stock actual: {stockActual}, requerido: {cantidadRequerida}") { }
    }
}
