using ProductosAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Agregar servicios a la colección de contenedor
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Registrar el servicio de productos con inyección de dependencias
// Singleton: Una única instancia para toda la aplicación
builder.Services.AddSingleton<IProductoService, ProductoService>();

// Agregar CORS si es necesario para aplicaciones frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configurar el pipeline de solicitudes HTTP
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");

// Mapear controladores
app.MapControllers();

// Agregar endpoint raíz de bienvenida
app.MapGet("/", () => new
{
    mensaje = "Bienvenido a la API de Gestión de Productos",
    version = "1.0.0",
    endpoints = new
    {
        productos = "/api/productos",
        swagger = "/swagger",
        openapi = "/openapi/v1.json"
    }
}).WithName("GetWelcome");

app.Run();
