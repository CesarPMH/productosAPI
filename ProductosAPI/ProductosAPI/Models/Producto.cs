namespace ProductosAPI.Models
{
    /// <summary>
    /// Representa un producto en el sistema de gestión.
    /// Implementa validaciones de negocio y propiedades calculadas.
    /// </summary>
    public class Producto
    {
        /// <summary>
        /// Identificador único del producto (solo lectura después de creación).
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Nombre del producto (requerido).
        /// </summary>
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Precio del producto (debe ser mayor a 0).
        /// </summary>
        public decimal Precio { get; set; }

        /// <summary>
        /// Categoría del producto.
        /// </summary>
        public string Categoria { get; set; } = string.Empty;

        /// <summary>
        /// Stock disponible del producto (privado, solo modificable mediante métodos).
        /// </summary>
        private int _stock = 0;

        /// <summary>
        /// Stock disponible del producto.
        /// </summary>
        public int Stock
        {
            get => _stock;
            private set => _stock = value >= 0 ? value : 0;
        }

        /// <summary>
        /// Propiedad calculada que indica si el producto está disponible (Stock > 0).
        /// </summary>
        public bool Disponible => _stock > 0;

        /// <summary>
        /// Fecha de creación del producto.
        /// </summary>
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Fecha de última actualización del producto.
        /// </summary>
        public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Constructor por defecto.
        /// </summary>
        public Producto() { }

        /// <summary>
        /// Constructor parametrizado para crear un nuevo producto.
        /// </summary>
        /// <param name="nombre">Nombre del producto</param>
        /// <param name="precio">Precio del producto</param>
        /// <param name="categoria">Categoría del producto</param>
        /// <param name="stock">Stock inicial</param>
        public Producto(string nombre, decimal precio, string categoria, int stock = 0)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del producto es requerido.", nameof(nombre));

            if (precio <= 0)
                throw new ArgumentException("El precio debe ser mayor a 0.", nameof(precio));

            Nombre = nombre;
            Precio = precio;
            Categoria = categoria;
            Stock = stock;
            FechaCreacion = DateTime.UtcNow;
            FechaActualizacion = DateTime.UtcNow;
        }

        /// <summary>
        /// Constructor adicional que recibe un Id (usado por el servicio).
        /// </summary>
        /// <param name="id">Identificador del producto</param>
        /// <param name="nombre">Nombre del producto</param>
        /// <param name="precio">Precio del producto</param>
        /// <param name="categoria">Categoría del producto</param>
        /// <param name="stock">Stock del producto</param>
        public Producto(int id, string nombre, decimal precio, string categoria, int stock = 0)
            : this(nombre, precio, categoria, stock)
        {
            Id = id;
        }

        /// <summary>
        /// Actualiza el stock del producto con validación.
        /// </summary>
        /// <param name="cantidad">Cantidad a sumar o restar del stock</param>
        /// <exception cref="InvalidOperationException">Se lanza cuando la operación resultaría en stock negativo.</exception>
        public void ActualizarStock(int cantidad)
        {
            int nuevoStock = _stock + cantidad;

            if (nuevoStock < 0)
                throw new InvalidOperationException(
                    $"No se puede restar {Math.Abs(cantidad)} unidades. Stock actual: {_stock}");

            Stock = nuevoStock;
            FechaActualizacion = DateTime.UtcNow;
        }

        /// <summary>
        /// Establece el Id del producto (usado internamente por el servicio).
        /// </summary>
        /// <param name="id">Nuevo identificador</param>
        internal void SetId(int id)
        {
            Id = id;
        }

        /// <summary>
        /// Actualiza la fecha de última modificación del producto.
        /// </summary>
        internal void ActualizarFechaModificacion()
        {
            FechaActualizacion = DateTime.UtcNow;
        }
    }
}
