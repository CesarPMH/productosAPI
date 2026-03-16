# API RESTful de Gestión de Productos

Una API RESTful completa desarrollada con **ASP.NET Core 10.0** para la gestión de productos, siguiendo arquitectura **MVC** y principios **SOLID**.

## 📋 Características

### ✅ Modelos (POO)
- **Clase Producto** con:
  - `Id`: Identificador único (solo lectura después de creación)
  - `Nombre`: String requerido
  - `Precio`: Decimal validado (> 0)
  - `Categoría`: String
  - `Stock`: Int privado, modificable solo por métodos
  - `Disponible`: Propiedad calculada (true si Stock > 0)
  - `ActualizarStock()`: Método con validación

### ✅ Servicios (Lógica de Negocio)
- Interfaz `IProductoService` con contrato CRUD
- Clase `ProductoService` implementando la interfaz
- Almacenamiento en memoria (List<Producto>)
- Validaciones de negocio integradas
- Inyección de dependencias

### ✅ DTOs (Data Transfer Objects)
- `ProductoDTO`: Para respuestas de lectura
- `CrearProductoDTO`: Para solicitudes POST
- `ActualizarProductoDTO`: Para solicitudes PUT

### ✅ Controladores RESTful
```
GET    /api/productos              - Obtener todos los productos
GET    /api/productos/{id}         - Obtener producto específico
POST   /api/productos              - Crear nuevo producto
PUT    /api/productos/{id}         - Actualizar producto completo
DELETE /api/productos/{id}         - Eliminar producto
PATCH  /api/productos/{id}/stock   - Actualizar stock
```

### ✅ Manejo de Excepciones
- Try-catch en todos los endpoints
- Respuestas HTTP apropiadas (200, 201, 400, 404, 500)
- Mensajes de error descriptivos
- Logging de operaciones

### ✅ Validaciones
- Validación de datos de entrada
- Verificación de reglas de negocio
- Respuestas HTTP adecuadas para cada caso

### ✅ Documentación
- Comentarios XML en todas las clases y métodos
- Swagger/OpenAPI integrado
- Ejemplos de requests HTTP

## 🏗️ Estructura del Proyecto

```
ProductosAPI/
├── Models/
│   └── Producto.cs              # Modelo de dominio con lógica de negocio
├── DTOs/
│   ├── ProductoDTO.cs           # DTO para respuestas
│   ├── CrearProductoDTO.cs      # DTO para POST
│   └── ActualizarProductoDTO.cs # DTO para PUT
├── Services/
│   ├── IProductoService.cs      # Interfaz del servicio
│   └── ProductoService.cs       # Implementación del servicio
├── Controllers/
│   └── ProductosController.cs   # Controlador con endpoints
├── Program.cs                   # Configuración de la aplicación
├── ProductosAPI.csproj         # Definición del proyecto
├── ejemplos-api.http           # Ejemplos de requests
└── README.md                   # Este archivo
```

## 🚀 Cómo Ejecutar

### Requisitos
- .NET 10.0 SDK
- Visual Studio Code o Visual Studio 2022+

### Pasos

1. **Navegar a la carpeta del proyecto:**
```bash
cd ProductosAPI
```

2. **Restaurar dependencias:**
```bash
dotnet restore
```

3. **Ejecutar la aplicación:**
```bash
dotnet run
```

4. **Acceder a la API:**
   - Base URL: `https://localhost:7000` (o el puerto asignado)
   - Swagger UI: `https://localhost:7000`
   - API: `https://localhost:7000/api/productos`

## 📚 Ejemplos de Uso

### Obtener todos los productos
```bash
GET https://localhost:7000/api/productos
```

**Respuesta (200 OK):**
```json
[
  {
    "id": 1,
    "nombre": "Laptop Dell",
    "precio": 1200.50,
    "categoria": "Electrónica",
    "stock": 5,
    "disponible": true,
    "fechaCreacion": "2026-03-16T10:30:00Z",
    "fechaActualizacion": "2026-03-16T10:30:00Z"
  },
  ...
]
```

### Crear un nuevo producto
```bash
POST https://localhost:7000/api/productos
Content-Type: application/json

{
  "nombre": "Monitor LG 27\"",
  "precio": 350.00,
  "categoria": "Electrónica",
  "stock": 8
}
```

**Respuesta (201 Created):**
```json
{
  "id": 6,
  "nombre": "Monitor LG 27\"",
  "precio": 350.00,
  "categoria": "Electrónica",
  "stock": 8,
  "disponible": true,
  "fechaCreacion": "2026-03-16T11:00:00Z",
  "fechaActualizacion": "2026-03-16T11:00:00Z"
}
```

### Obtener producto por ID
```bash
GET https://localhost:7000/api/productos/1
```

**Respuesta (200 OK):**
```json
{
  "id": 1,
  "nombre": "Laptop Dell",
  "precio": 1200.50,
  "categoria": "Electrónica",
  "stock": 5,
  "disponible": true,
  "fechaCreacion": "2026-03-16T10:30:00Z",
  "fechaActualizacion": "2026-03-16T10:30:00Z"
}
```

### Actualizar producto
```bash
PUT https://localhost:7000/api/productos/1
Content-Type: application/json

{
  "nombre": "Laptop Dell XPS 15",
  "precio": 1450.99,
  "categoria": "Computadoras",
  "stock": 3
}
```

### Actualizar stock (incrementar)
```bash
PATCH https://localhost:7000/api/productos/1/stock?cantidad=5
```

### Actualizar stock (decrementar)
```bash
PATCH https://localhost:7000/api/productos/1/stock?cantidad=-2
```

### Eliminar producto
```bash
DELETE https://localhost:7000/api/productos/6
```

**Respuesta (204 No Content)**

## 🔍 Códigos de Respuesta HTTP

| Código | Descripción |
|--------|------------|
| 200 | OK - Solicitud exitosa |
| 201 | Created - Recurso creado exitosamente |
| 204 | No Content - Eliminación exitosa |
| 400 | Bad Request - Datos inválidos |
| 404 | Not Found - Recurso no encontrado |
| 500 | Internal Server Error - Error del servidor |

## ✨ Principios SOLID Implementados

### Single Responsibility Principle (SRP)
- Cada clase tiene una única responsabilidad
- `Producto`: Encapsula datos y lógica del producto
- `ProductoService`: Maneja la lógica de negocio
- `ProductosController`: Maneja las solicitudes HTTP

### Open/Closed Principle (OCP)
- `IProductoService` permite extensión sin modificación
- Fácil agregar nuevos servicios

### Liskov Substitution Principle (LSP)
- `ProductoService` implementa completamente `IProductoService`
- Puede reemplazarse por cualquier otra implementación

### Interface Segregation Principle (ISP)
- `IProductoService` encapsula todas las operaciones necesarias
- Métodos claramente definidos

### Dependency Inversion Principle (DIP)
- El controlador depende de la abstracción `IProductoService`
- Inyección de dependencias en el contenedor de servicios

## 🛠️ Herramientas y Tecnologías

- **Framework**: ASP.NET Core 10.0
- **Lenguaje**: C# 13
- **Patrón**: MVC
- **Documentación**: Swagger/OpenAPI
- **Logging**: ILogger integrado

## 📝 Validaciones Implementadas

1. **ID del Producto**: Debe ser > 0
2. **Nombre**: Requerido y no vacío
3. **Precio**: Debe ser > 0
4. **Stock**: No puede ser negativo
5. **Disponibilidad**: Calculada como Stock > 0
6. **Actualización de Stock**: No puede resultar en stock negativo

## 🔐 Seguridad

- HTTPS obligatorio en producción
- CORS configurado para todas las solicitudes
- Logging de todas las operaciones
- Manejo de excepciones global

## 📌 Notas Importantes

- Los datos se almacenan en memoria (no persisten al reiniciar)
- Para producción, implementar base de datos (SQL Server, PostgreSQL, etc.)
- Agregar autenticación/autorización según necesidades
- Implementar paginación para grandes volúmenes de datos
- Añadir caché si es necesario

## 👨‍💻 Próxima Etapa

Para mejorar la API, considerar:

1. Agregar Entity Framework Core con base de datos
2. Implementar autenticación JWT
3. Agregar validaciones con FluentValidation
4. Implementar paginación
5. Agregar filtros y búsquedas
6. Implementar auditoría
7. Agregar tests unitarios
8. Configurar Docker

## 📞 Soporte

Para más información sobre ASP.NET Core:
- [Documentación oficial](https://docs.microsoft.com/en-us/aspnet/core/)
- [Tutorial de APIs](https://docs.microsoft.com/en-us/aspnet/core/tutorials/first-web-api)

---

**Creado**: Marzo 2026  
**Versión**: 1.0.0
