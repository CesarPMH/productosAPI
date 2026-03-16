# Guía de Pruebas - API de Gestión de Productos

## 📋 Casos de Prueba

Esta guía proporciona casos de prueba para validar todas las funcionalidades de la API.

## ✅ Pruebas GET - Obtener Productos

### Caso 1: Obtener todos los productos
**Endpoint:** `GET /api/productos`

**Resultado esperado:**
- Status: 200 OK
- Retorna array de productos
- Mínimo 5 productos iniciales

### Caso 2: Obtener producto existente
**Endpoint:** `GET /api/productos/1`

**Resultado esperado:**
- Status: 200 OK
- Retorna objeto ProductoDTO con Id=1
- Contiene campos: id, nombre, precio, categoria, stock, disponible, fechaCreacion, fechaActualizacion

### Caso 3: Obtener producto no existente
**Endpoint:** `GET /api/productos/999`

**Resultado esperado:**
- Status: 404 Not Found
- Mensaje: "No se encontró un producto con Id 999"

### Caso 4: Obtener con ID inválido
**Endpoint:** `GET /api/productos/0`

**Resultado esperado:**
- Status: 400 Bad Request
- Mensaje: "El identificador debe ser mayor a 0"

## ✅ Pruebas POST - Crear Productos

### Caso 5: Crear producto válido
**Endpoint:** `POST /api/productos`
```json
{
  "nombre": "Producto Nuevo",
  "precio": 99.99,
  "categoria": "Prueba",
  "stock": 10
}
```

**Resultado esperado:**
- Status: 201 Created
- Header Location: `/api/productos/{id}`
- Retorna ProductoDTO con nuevo Id asignado
- Stock = 10
- Disponible = true

### Caso 6: Crear sin nombre
**Endpoint:** `POST /api/productos`
```json
{
  "nombre": "",
  "precio": 99.99,
  "categoria": "Prueba",
  "stock": 10
}
```

**Resultado esperado:**
- Status: 400 Bad Request
- Mensaje: "El nombre del producto es requerido"

### Caso 7: Crear con precio inválido
**Endpoint:** `POST /api/productos`
```json
{
  "nombre": "Producto",
  "precio": -50,
  "categoria": "Prueba",
  "stock": 10
}
```

**Resultado esperado:**
- Status: 400 Bad Request
- Mensaje: "El precio debe ser mayor a 0"

### Caso 8: Crear con precio cero
**Endpoint:** `POST /api/productos`
```json
{
  "nombre": "Producto",
  "precio": 0,
  "categoria": "Prueba",
  "stock": 10
}
```

**Resultado esperado:**
- Status: 400 Bad Request
- Mensaje: "El precio debe ser mayor a 0"

### Caso 9: Crear con stock negativo
**Endpoint:** `POST /api/productos`
```json
{
  "nombre": "Producto",
  "precio": 99.99,
  "categoria": "Prueba",
  "stock": -5
}
```

**Resultado esperado:**
- Status: 400 Bad Request
- Mensaje: "El stock no puede ser negativo"

## ✅ Pruebas PUT - Actualizar Productos

### Caso 10: Actualizar producto existente
**Endpoint:** `PUT /api/productos/1`
```json
{
  "nombre": "Laptop Dell Actualizada",
  "precio": 1500.00,
  "categoria": "Computadoras",
  "stock": 2
}
```

**Resultado esperado:**
- Status: 200 OK
- Nombre actualizado
- Precio actualizado
- FechaActualizacion > FechaCreacion

### Caso 11: Actualizar producto no existente
**Endpoint:** `PUT /api/productos/999`
```json
{
  "nombre": "Producto",
  "precio": 99.99,
  "categoria": "Prueba",
  "stock": 10
}
```

**Resultado esperado:**
- Status: 404 Not Found
- Mensaje: "No se encontró un producto con Id 999"

### Caso 12: Actualizar con precio inválido
**Endpoint:** `PUT /api/productos/1`
```json
{
  "nombre": "Producto Prueba",
  "precio": -100,
  "categoria": "Prueba",
  "stock": 10
}
```

**Resultado esperado:**
- Status: 400 Bad Request
- Mensaje: "El precio debe ser mayor a 0"

## ✅ Pruebas PATCH - Actualizar Stock

### Caso 13: Incrementar stock
**Endpoint:** `PATCH /api/productos/1/stock?cantidad=5`

**Resultado esperado:**
- Status: 200 OK
- Stock incrementado en 5
- Disponible = true

### Caso 14: Decrementar stock
**Endpoint:** `PATCH /api/productos/1/stock?cantidad=-3`

**Resultado esperado:**
- Status: 200 OK
- Stock decrementado en 3
- Si stock > 0, Disponible = true

### Caso 15: Decrementar más del stock disponible
**Endpoint:** `PATCH /api/productos/3/stock?cantidad=-100`

**Precondición:** Stock actual producto 3 < 100

**Resultado esperado:**
- Status: 400 Bad Request
- Mensaje: "No se puede restar 100 unidades..."

### Caso 16: Actualizar stock de producto no existente
**Endpoint:** `PATCH /api/productos/999/stock?cantidad=5`

**Resultado esperado:**
- Status: 404 Not Found
- Mensaje: "No se encontró un producto con Id 999"

## ✅ Pruebas DELETE - Eliminar Productos

### Caso 17: Eliminar producto existente
**Endpoint:** `DELETE /api/productos/7`

**Resultado esperado:**
- Status: 204 No Content
- El producto no debe aparecer en GET /api/productos

### Caso 18: Eliminar producto no existente
**Endpoint:** `DELETE /api/productos/999`

**Resultado esperado:**
- Status: 404 Not Found
- Mensaje: "No se encontró un producto con Id 999"

### Caso 19: Eliminar con ID inválido
**Endpoint:** `DELETE /api/productos/0`

**Resultado esperado:**
- Status: 400 Bad Request
- Mensaje: "El identificador debe ser mayor a 0"

## ✅ Pruebas de Lógica de Negocio

### Caso 20: Disponibilidad calculada
**Pasos:**
1. Crear producto con stock = 0
2. Verificar que Disponible = false
3. Actualizar stock a +5
4. Verificar que Disponible = true

**Resultado esperado:**
- Disponible cambia correctamente según formula: Stock > 0

### Caso 21: Validación de actualizaciones
**Pasos:**
1. Obtener producto existente
2. Intentar actualizar solo el nombre (sin otros campos)
3. Verificar que otros campos se mantienen igual

**Resultado esperado:**
- Solo nombre es actualizado
- Otros campos permanecen sin cambios

## 🔧 Herramientas para Pruebas

### 1. Postman
- Importar colección de requests
- Automatizar pruebas
- Ver historial de requests

### 2. Thunder Client (VS Code)
- Extensión integrada en VS Code
- Ejecutar requests directamente

### 3. REST Client (VS Code)
- Usar archivo `ejemplos-api.http`
- Ejecutar requests con comentarios

### 4. cURL
```bash
# Obtener productos
curl -X GET https://localhost:7000/api/productos

# Crear producto
curl -X POST https://localhost:7000/api/productos \
  -H "Content-Type: application/json" \
  -d '{"nombre":"Test","precio":99.99,"categoria":"Test","stock":10}'
```

## 📊 Matriz de Pruebas

| # | Endpoint | Método | Entrada | Esperado | Estado |
|---|----------|--------|---------|----------|--------|
| 1 | /api/productos | GET | - | 200 OK | ✅ |
| 2 | /api/productos/{id} | GET | 1 | 200 OK | ✅ |
| 3 | /api/productos/{id} | GET | 999 | 404 | ✅ |
| 4 | /api/productos | POST | Válido | 201 Created | ✅ |
| 5 | /api/productos | POST | Sin nombre | 400 Bad Request | ✅ |
| 6 | /api/productos/{id} | PUT | Válido | 200 OK | ✅ |
| 7 | /api/productos/{id} | PUT | 999 | 404 | ✅ |
| 8 | /api/productos/{id}/stock | PATCH | +5 | 200 OK | ✅ |
| 9 | /api/productos/{id}/stock | PATCH | -999 | 400 Error | ✅ |
| 10 | /api/productos/{id} | DELETE | 7 | 204 | ✅ |

## ✨ Recomendaciones

1. **Ejecutar las pruebas en orden**: Algunos casos dependen del estado de la API
2. **Usar datos de prueba**: Crear productos específicamente para pruebas
3. **Verificar logs**: Revisar Application Insights o logs de la consola
4. **Documentar resultados**: Guardar screenshots o JSONs de pruebas exitosas
5. **Automatizar**: Crear tests unitarios e integración

---

**Última actualización:** Marzo 2026
