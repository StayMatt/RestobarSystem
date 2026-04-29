using RestobarApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar CORS (Para que React desde el puerto 5173 o 3000 no sea bloqueado)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy => policy.WithOrigins("http://localhost:5173", "http://localhost:3000") // Puertos por defecto de Vite/React
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});


// 2. Agregar soporte para Controladores (Como tu MesasController)
builder.Services.AddControllers();

// 3. Agregar Swagger (La pantalla verde para pruebas)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 4. Conexión a tu Base de Datos SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // Activar la interfaz visual de Swagger
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 5. Aplicar la política de CORS
app.UseCors("AllowReactApp");

// 6. Activar las rutas de los Controladores
app.MapControllers();

app.Run();