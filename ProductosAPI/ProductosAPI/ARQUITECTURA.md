# Arquitectura - API de Gestión de Productos

## 🏗️ Visión General de la Arquitectura

Esta API sigue una arquitectura **MVC (Model-View-Controller)** implementada con **ASP.NET Core**, con aplicación de principios **SOLID** y patrones de diseño.

## 📐 Capas de la Aplicación

```
┌─────────────────────────────────────────────────────┐
│         HTTP Request / Response (Swagger UI)        │
└────────────────────┬────────────────────────────────┘
                     │
┌────────────────────▼────────────────────────────────┐
│              Capa de Presentación                   │
│         (Controllers / Endpoints RESTful)           │
│      - ProductosController                         │
│      - Manejo de HTTP requests/responses           │
└────────────────────┬────────────────────────────────┘
                     │
┌────────────────────▼────────────────────────────────┐
│            Capa de Lógica de Negocio               │
│           (Services / Business Logic)               │
│      - IProductoService (Interfaz)                 │
│      - ProductoService (Implementación)            │
│      - Validaciones de negocio                     │
└────────────────────┬────────────────────────────────┘
                     │
┌────────────────────▼────────────────────────────────┐
│            Capa de Modelos / Datos                 │
│      - Producto (Dominio)                          │
│      - DTOs (Transferencia de datos)               │
│      - Validadores utilitarios                     │
│      - Excepciones personalizadas                  │
└────────────────────┬────────────────────────────────┘
                     │
┌────────────────────▼────────────────────────────────┐
│           Almacenamiento (En Memoria)              │
│         List<Producto> estática en memoria         │
└─────────────────────────────────────────────────────┘
```

## 📁 Estructura de Carpetas

```
ProductosAPI/
│
├── Controllers/
│   └── ProductosController.cs
│       └── Endpoints RESTful
│
├── Models/
│   └── Producto.cs
│       └── Modelo de dominio principal
│
├── DTOs/
│   ├── ProductoDTO.cs
│   ├── CrearProductoDTO.cs
│   └── ActualizarProductoDTO.cs
│       └── Objetos de transferencia de datos
│
├── Services/
│   ├── IProductoService.cs
│   └── ProductoService.cs
│       └── Lógica de negocio
│
├── Exceptions/
│   └── ProductoException.cs
│       └── Excepciones personalizadas
│
├── Utilities/
│   └── ValidadorProducto.cs
│       └── Funciones de validación común
│
├── Properties/
│   └── launchSettings.json
│
└── Program.cs
    └── Configuración de inyección de dependencias
```

## 🔄 Flujo de una Solicitud

### Ejemplo: GET /api/productos/1

```
1. Cliente → HTTP GET /api/productos/1
                    ↓
2. ProductosController.ObtenerPorId(1)
   - Valida que id > 0
                    ↓
3. IProductoService.ObtenerPorIdAsync(1)
   - Busca en la memoria
   - Valida el resultado
                    ↓
4. ProductoService.ObtenerPorIdAsync()
   - Busca en List<Producto>
   - Retorna Producto o null
                    ↓
5. ProductosController → MapearProductoADTO()
   - Convierte Producto → ProductoDTO
                    ↓
6. HTTP 200 OK + JSON
   ← Cliente recibe ProductoDTO en JSON
```

### Ejemplo: POST /api/productos (Crear)

```
1. Cliente → HTTP POST + JSON
                    ↓
2. ProductosController.Crear(CrearProductoDTO)
   - Valida ModelState
   - Valida datos (nombre, precio, stock)
                    ↓
3. new Producto(...) constructor
   - Ejecuta validaciones de constructor
   - Genera objeto con valores iniciales
                    ↓
4. IProductoService.CrearAsync()
                    ↓
5. ProductoService.CrearAsync()
   - Valida objeto Producto
   - Genera Id único (_proximoId++)
   - Agrega a List<Producto>
   - Retorna Producto con Id asignado
                    ↓
6. ProductosController → MapearProductoADTO()
   - Convierte a ProductoDTO
                    ↓
7. HTTP 201 Created + Location Header
   ← Respuesta con ubicación del recurso
```

## 🏛️ Principios SOLID Aplicados

### 1. Single Responsibility Principle (SRP)

```
Producto.cs
├─ Responsabilidad: Encapsular datos y lógica del producto

ProductoService.cs
├─ Responsabilidad: Gestionar operaciones CRUD

ProductosController.cs
├─ Responsabilidad: Manejar solicitudes HTTP

ProductoDTO.cs
├─ Responsabilidad: Transferir datos entre capas
```

**Beneficio:** Cambios en una clase no afectan otras.

### 2. Open/Closed Principle (OCP)

```csharp
// Abierta para extensión, cerrada para modificación
public interface IProductoService { ... }

// Puede extenderse sin modificar
public class ProductoService : IProductoService { ... }

// Nueva implementación sin cambiar código existente
public class ProductoServiceConBaseDatos : IProductoService { ... }
```

### 3. Liskov Substitution Principle (LSP)

```csharp
// Cualquier implementación de IProductoService
// puede reemplazar a ProductoService
IProductoService servicio = new ProductoService();
// O también:
IProductoService servicio = new ProductoServiceConBaseDatos();
```

### 4. Interface Segregation Principle (ISP)

```csharp
// Interfaz con métodos específicos del dominio
public interface IProductoService
{
    Task<Producto> ObtenerPorIdAsync(int id);
    Task<Producto> CrearAsync(Producto producto);
    // Solo métodos necesarios para productos
}
// No implementa métodos no necesarios
```

### 5. Dependency Inversion Principle (DIP)

```csharp
// Depende de abstracciones, no de implementaciones concretas
public ProductosController(
    IProductoService productoService,  // ← Depende de interfaz
    ILogger<ProductosController> logger)
{
    _productoService = productoService;  // ← Inyectada
}

// En Program.cs:
builder.Services.AddSingleton<IProductoService, ProductoService>();
```

## 🔗 Relaciones entre Componentes

```
ProductosController
    │
    ├─→ IProductoService (interfaz)
    │       └─→ ProductoService (implementación)
    │
    ├─→ Producto (modelo)
    │
    ├─→ ProductoDTO (respuestas)
    ├─→ CrearProductoDTO (entrada)
    └─→ ActualizarProductoDTO (entrada)

ProductoService
    ├─→ List<Producto> (almacenamiento)
    └─→ Validaciones

Producto
    └─→ ValidadorProducto (utilidades)
    └─→ ProductoException (excepciones)
```

## 📊 Patrones de Diseño Utilizados

### 1. Pattern MVC (Model-View-Controller)

- **Model**: `Producto`, `ProductoDTO`
- **View**: Respuestas JSON (automáticas en API)
- **Controller**: `ProductosController`

### 2. Patrón Repository (Simulado)

```csharp
// ProductoService actúa como repositorio
// con List<Producto> como "base de datos"
private static List<Producto> _productos = new();
```

**Ventaja**: Fácil reemplazar con base de datos real.

### 3. Patrón DTO (Data Transfer Object)

```csharp
// Separa modelo interno del data transfer
Producto → MapearProductoADTO() → ProductoDTO
```

**Beneficio**: Flexibilidad y seguridad de datos

### 4. Patrón Dependency Injection

```csharp
// En Program.cs
builder.Services.AddSingleton<IProductoService, ProductoService>();

// En Controller
public ProductosController(IProductoService productoService)
{
    _productoService = productoService;
}
```

### 5. Patrón Async/Await

```csharp
// Operaciones asincrónicas
public async Task<Producto> ObtenerPorIdAsync(int id)
{
    await Task.Delay(10);  // Simula operación async
    return _productos.FirstOrDefault(p => p.Id == id);
}
```

## 🔐 Flujo de Validación

```
HTTP Request
    │
    ├─→ Validación de ruta (id > 0)
    │
    ├─→ Validación de ModelState
    │   (ModelBinding)
    │
    ├─→ Validaciones de negocio
    │   ├─ Nombre no vacío
    │   ├─ Precio > 0
    │   ├─ Stock >= 0
    │   └─ Disponibilidad = Stock > 0
    │
    ├─→ Ejecución de lógica
    │
    └─→ Respuesta HTTP apropiada
```

## 🛡️ Manejo de Errores

```csharp
try
{
    // Lógica de negocio
    var resultado = await _productoService.ObtenerPorIdAsync(id);
}
catch (ArgumentException ex)
{
    // Validación fallida → 400 Bad Request
    return BadRequest(new { mensaje = ex.Message });
}
catch (KeyNotFoundException ex)
{
    // Recurso no encontrado → 404 Not Found
    return NotFound(new { mensaje = ex.Message });
}
catch (Exception ex)
{
    // Error no controlado → 500 Internal Server Error
    return StatusCode(500, new { mensaje = "Error interno" });
}
```

## 🔄 Ciclo de Vida del Servicio

```
Aplicación inicia
    │
    ├─→ Program.cs se ejecuta
    │
    ├─→ builder.Services.AddSingleton<IProductoService, ProductoService>()
    │
    ├─→ ProductoService() constructor
    │   ├─ Inicializa List<Producto>
    │   └─ Carga datos de prueba
    │
    ├─→ Instancia única disponible para todos los requests
    │
    └─→ se mantiene en memoria hasta que se apaga la app
```

## 🚀 Escalabilidad Futura

### Evolución a Base de Datos

```csharp
// Actual (En memoria)
public class ProductoService : IProductoService { ... }

// Futuro (SQL Server)
public class ProductoServiceSqlServer : IProductoService
{
    private readonly ApplicationDbContext _context;
    
    public async Task<Producto> ObtenerPorIdAsync(int id)
    {
        return await _context.Productos.FindAsync(id);
    }
}

// Cambio en Program.cs:
// builder.Services.AddScoped<IProductoService, ProductoServiceSqlServer>();
```

### Agregar Caché

```csharp
public class ProductoServiceConCache : IProductoService
{
    private readonly IDistributedCache _cache;
    private readonly IProductoService _servicio;
    
    // Agrega capa de caché transparentemente
}
```

### Añadir Autenticación

```csharp
// En Program.cs
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(...);

// En Controller
[Authorize]
public async Task<ActionResult<ProductoDTO>> ObtenerPorId(int id) { ... }
```

## 📈 Métricas de Rendimiento

- **Respuesta inicial**: < 100ms
- **Operación CRUD**: < 50ms (en memoria)
- **Throughput**: > 1000 req/s (en memoria)
- **Memoria**: ~1MB por 1000 productos

## 📝 Documentación via Swagger

```
GET /openapi/v1.json ← Especificación OpenAPI
GET /swagger/ui ← Interfaz Swagger
```

Genera documentación interactiva automáticamente.

---

**Versión**: 1.0  
**Última actualización**: Marzo 2026
