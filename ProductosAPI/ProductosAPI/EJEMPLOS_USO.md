# Ejemplos de Uso - API de Gestión de Productos

Ejemplos prácticos de cómo consumir la API desde diferentes plataformas y lenguajes.

## 🌐 cURL (Línea de Comandos)

### Obtener todos los productos
```bash
curl -X GET https://localhost:7000/api/productos \
  -H "Accept: application/json"
```

### Obtener producto específico
```bash
curl -X GET https://localhost:7000/api/productos/1 \
  -H "Accept: application/json"
```

### Crear producto
```bash
curl -X POST https://localhost:7000/api/productos \
  -H "Content-Type: application/json" \
  -d '{
    "nombre": "Monitor Samsung 27\"",
    "precio": 350.00,
    "categoria": "Electrónica",
    "stock": 5
  }'
```

### Actualizar producto
```bash
curl -X PUT https://localhost:7000/api/productos/1 \
  -H "Content-Type: application/json" \
  -d '{
    "nombre": "Laptop Dell XPS 15 - Actualizado",
    "precio": 1550.00,
    "categoria": "Computadoras",
    "stock": 2
  }'
```

### Actualizar stock
```bash
# Incrementar en 10
curl -X PATCH https://localhost:7000/api/productos/1/stock?cantidad=10

# Decrementar en 3
curl -X PATCH https://localhost:7000/api/productos/1/stock?cantidad=-3
```

### Eliminar producto
```bash
curl -X DELETE https://localhost:7000/api/productos/5
```

## 📱 JavaScript / Fetch API

### Obtener todos los productos
```javascript
async function obtenerProductos() {
  try {
    const response = await fetch('https://localhost:7000/api/productos', {
      method: 'GET',
      headers: {
        'Accept': 'application/json'
      }
    });
    
    if (!response.ok) {
      throw new Error(`HTTP error! status: ${response.status}`);
    }
    
    const productos = await response.json();
    console.log('Productos:', productos);
    return productos;
  } catch (error) {
    console.error('Error:', error);
  }
}

obtenerProductos();
```

### Crear producto
```javascript
async function crearProducto() {
  const datos = {
    nombre: "Teclado Mecánico RGB",
    precio: 129.99,
    categoria: "Accesorios",
    stock: 20
  };

  try {
    const response = await fetch('https://localhost:7000/api/productos', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json'
      },
      body: JSON.stringify(datos)
    });

    if (!response.ok) {
      throw new Error(`Error: ${response.status}`);
    }

    const productoCreado = await response.json();
    console.log('Producto creado:', productoCreado);
    return productoCreado;
  } catch (error) {
    console.error('Error al crear producto:', error);
  }
}

crearProducto();
```

### Obtener producto específico
```javascript
async function obtenerProductoPorId(id) {
  try {
    const response = await fetch(`https://localhost:7000/api/productos/${id}`, {
      method: 'GET',
      headers: {
        'Accept': 'application/json'
      }
    });

    if (response.status === 404) {
      console.log('Producto no encontrado');
      return null;
    }

    if (!response.ok) {
      throw new Error(`Error: ${response.status}`);
    }

    const producto = await response.json();
    return producto;
  } catch (error) {
    console.error('Error:', error);
  }
}

obtenerProductoPorId(1);
```

### Actualizar stock
```javascript
async function actualizarStock(id, cantidad) {
  try {
    const response = await fetch(
      `https://localhost:7000/api/productos/${id}/stock?cantidad=${cantidad}`,
      {
        method: 'PATCH',
        headers: {
          'Accept': 'application/json'
        }
      }
    );

    if (!response.ok) {
      throw new Error(`Error: ${response.status}`);
    }

    const productoActualizado = await response.json();
    console.log('Stock actualizado:', productoActualizado);
    return productoActualizado;
  } catch (error) {
    console.error('Error:', error);
  }
}

actualizarStock(1, 5);  // Incrementar 5
```

## 🔧 Postman

### Importar colección JSON
```json
{
  "info": {
    "name": "Productos API",
    "version": "1.0"
  },
  "item": [
    {
      "name": "Obtener todos",
      "request": {
        "method": "GET",
        "url": "https://localhost:7000/api/productos"
      }
    },
    {
      "name": "Crear producto",
      "request": {
        "method": "POST",
        "url": "https://localhost:7000/api/productos",
        "body": {
          "mode": "raw",
          "raw": "{\"nombre\":\"Producto\",\"precio\":99.99,\"categoria\":\"Test\",\"stock\":10}"
        }
      }
    }
  ]
}
```

## 🐍 Python

### Con Requests
```python
import requests
import json

BASE_URL = "https://localhost:7000/api"

# Desactivar verificación SSL para desarrollo (NO EN PRODUCCIÓN)
import urllib3
urllib3.disable_warnings(urllib3.exceptions.InsecureRequestWarning)

# Obtener todos los productos
def obtener_productos():
    response = requests.get(f"{BASE_URL}/productos", verify=False)
    print(response.json())

# Crear producto
def crear_producto():
    datos = {
        "nombre": "Monitor Dell",
        "precio": 350.00,
        "categoria": "Electrónica",
        "stock": 8
    }
    response = requests.post(f"{BASE_URL}/productos", json=datos, verify=False)
    print(response.json())

# Actualizar stock
def actualizar_stock(producto_id, cantidad):
    response = requests.patch(
        f"{BASE_URL}/productos/{producto_id}/stock",
        params={"cantidad": cantidad},
        verify=False
    )
    print(response.json())

# Ejecutar
obtener_productos()
crear_producto()
actualizar_stock(1, 5)
```

## 🟢 Node.js / Axios

```javascript
const axios = require('axios');

const api = axios.create({
  baseURL: 'https://localhost:7000/api',
  httpsAgent: require('https').globalAgent,
  validateStatus: false  // No lanzar error por cualquier status
});

// Obtener productos
async function obtenerProductos() {
  try {
    const { data } = await api.get('/productos');
    console.log('Productos:', data);
  } catch (error) {
    console.error('Error:', error);
  }
}

// Crear producto
async function crearProducto() {
  try {
    const { data } = await api.post('/productos', {
      nombre: 'Laptop HP',
      precio: 999.99,
      categoria: 'Computadoras',
      stock: 3
    });
    console.log('Creado:', data);
  } catch (error) {
    console.error('Error:', error);
  }
}

// Ejecutar
obtenerProductos();
crearProducto();
```

## △ Angular (TypeScript)

### Servicio
```typescript
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ProductoService {
  private apiUrl = 'https://localhost:7000/api/productos';

  constructor(private http: HttpClient) { }

  obtenerProductos(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }

  obtenerProductoPorId(id: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}`);
  }

  crearProducto(producto: any): Observable<any> {
    return this.http.post<any>(this.apiUrl, producto);
  }

  actualizarProducto(id: number, producto: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/${id}`, producto);
  }

  actualizarStock(id: number, cantidad: number): Observable<any> {
    return this.http.patch<any>(
      `${this.apiUrl}/${id}/stock`,
      null,
      { params: { cantidad: cantidad.toString() } }
    );
  }

  eliminarProducto(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
```

### Componente
```typescript
import { Component, OnInit } from '@angular/core';
import { ProductoService } from './producto.service';

@Component({
  selector: 'app-productos',
  templateUrl: './productos.component.html',
  styleUrls: ['./productos.component.css']
})
export class ProductosComponent implements OnInit {
  productos: any[] = [];
  error: string = '';

  constructor(private productoService: ProductoService) { }

  ngOnInit(): void {
    this.cargarProductos();
  }

  cargarProductos() {
    this.productoService.obtenerProductos().subscribe({
      next: (datos) => {
        this.productos = datos;
      },
      error: (err) => {
        this.error = 'Error al cargar productos';
        console.error(err);
      }
    });
  }

  agregarProducto() {
    const nuevoProducto = {
      nombre: 'Nuevo Producto',
      precio: 99.99,
      categoria: 'Prueba',
      stock: 10
    };

    this.productoService.crearProducto(nuevoProducto).subscribe({
      next: () => {
        this.cargarProductos();
      },
      error: (err) => console.error(err)
    });
  }
}
```

## ⚛️ React (TypeScript)

```typescript
import { useState, useEffect } from 'react';

interface Producto {
  id: number;
  nombre: string;
  precio: number;
  categoria: string;
  stock: number;
  disponible: boolean;
}

export function ProductosApp() {
  const [productos, setProductos] = useState<Producto[]>([]);
  const [cargando, setCargando] = useState(false);
  const [error, setError] = useState<string>('');

  useEffect(() => {
    cargarProductos();
  }, []);

  const cargarProductos = async () => {
    setCargando(true);
    try {
      const response = await fetch('https://localhost:7000/api/productos');
      if (!response.ok) throw new Error('Error al cargar productos');
      const datos = await response.json();
      setProductos(datos);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error desconocido');
    } finally {
      setCargando(false);
    }
  };

  const crearProducto = async () => {
    try {
      const response = await fetch('https://localhost:7000/api/productos', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          nombre: 'Monitor Samsung',
          precio: 250.00,
          categoria: 'Electrónica',
          stock: 5
        })
      });
      if (!response.ok) throw new Error('Error al crear producto');
      await cargarProductos();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error desconocido');
    }
  };

  return (
    <div>
      <h1>Productos</h1>
      {cargando && <p>Cargando...</p>}
      {error && <p style={{ color: 'red' }}>{error}</p>}
      <button onClick={crearProducto}>Crear Producto</button>
      <ul>
        {productos.map(p => (
          <li key={p.id}>
            {p.nombre} - ${p.precio} - Stock: {p.stock}
          </li>
        ))}
      </ul>
    </div>
  );
}
```

## 🔒 Manejo de Errores en JavaScript

```javascript
async function manejarErrores() {
  try {
    const response = await fetch('https://localhost:7000/api/productos/999');
    
    if (response.status === 404) {
      console.log('Producto no encontrado');
      return;
    }
    
    if (response.status === 400) {
      const error = await response.json();
      console.log('Error de validación:', error.mensaje);
      return;
    }
    
    if (!response.ok) {
      throw new Error(`HTTP error! status: ${response.status}`);
    }
    
    const data = await response.json();
    console.log('Éxito:', data);
  } catch (error) {
    console.error('Error de red:', error);
  }
}

manejarErrores();
```

## 🧪 Testing con Jest (Node.js)

```typescript
describe('API Productos', () => {
  const baseUrl = 'https://localhost:7000/api/productos';

  test('Debe obtener todos los productos', async () => {
    const response = await fetch(baseUrl);
    expect(response.status).toBe(200);
    const productos = await response.json();
    expect(Array.isArray(productos)).toBe(true);
  });

  test('Debe crear un producto', async () => {
    const response = await fetch(baseUrl, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        nombre: 'Test Producto',
        precio: 99.99,
        categoria: 'Test',
        stock: 10
      })
    });
    expect(response.status).toBe(201);
    const producto = await response.json();
    expect(producto.nombre).toBe('Test Producto');
  });

  test('Debe retornar 404 para producto no existente', async () => {
    const response = await fetch(`${baseUrl}/9999`);
    expect(response.status).toBe(404);
  });
});
```

## 📊 Postman Scripts

### Pre-request Script
```javascript
// Configurar variables de entorno
pm.environment.set("baseUrl", "https://localhost:7000");
pm.environment.set("timestamp", new Date().toISOString());
```

### Post-response Script
```javascript
// Guardar ID del producto creado
if (pm.response.code === 201) {
    const jsonData = pm.response.json();
    pm.environment.set("productoId", jsonData.id);
}

// Validar respuesta
pm.test("Status correcto", function() {
    pm.response.to.have.status(200);
});

pm.test("Contiene JSON válido", function() {
    pm.response.to.be.json;
});
```

---

**Última actualización**: Marzo 2026  
**Versión**: 1.0
