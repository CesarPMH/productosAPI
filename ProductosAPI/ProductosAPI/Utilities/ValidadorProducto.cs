namespace ProductosAPI.Utilities
{
    /// <summary>
    /// Clase utilitaria para validaciones comunes.
    /// </summary>
    public static class ValidadorProducto
    {
        /// <summary>
        /// Valida que el nombre sea válido.
        /// </summary>
        public static void ValidarNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del producto es requerido y no puede estar vacío.", nameof(nombre));

            if (nombre.Length > 200)
                throw new ArgumentException("El nombre no puede exceder 200 caracteres.", nameof(nombre));
        }

        /// <summary>
        /// Valida que el precio sea válido.
        /// </summary>
        public static void ValidarPrecio(decimal precio)
        {
            if (precio <= 0)
                throw new ArgumentException("El precio debe ser mayor a 0.", nameof(precio));

            if (precio > 1000000)
                throw new ArgumentException("El precio no puede exceder 1,000,000.", nameof(precio));
        }

        /// <summary>
        /// Valida que el stock sea válido.
        /// </summary>
        public static void ValidarStock(int stock)
        {
            if (stock < 0)
                throw new ArgumentException("El stock no puede ser negativo.", nameof(stock));
        }

        /// <summary>
        /// Valida que el ID sea válido.
        /// </summary>
        public static void ValidarId(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El identificador debe ser mayor a 0.", nameof(id));
        }
    }
}
