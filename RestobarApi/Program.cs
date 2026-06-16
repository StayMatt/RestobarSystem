using RestobarApi.Data;
using Microsoft.EntityFrameworkCore;
using RestobarApi.Config;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy => policy.WithOrigins(
                            "http://localhost:5173",
                            "http://localhost:5174",
                            "http://localhost:5175",
                            "http://localhost:3000"
                        )
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});

// 2. CONFIGURACION DE SEGURIDAD JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"]!)),
            ValidateIssuer = false,
            ValidateAudience = false
        };
    });

// 3. Registrar Controladores y Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAutoMapper(typeof(Program));
// 4. Inyectar Servicios y AutoMapper (arquitectura limpia)
builder.Services.AddProjectServices();

// 5. Conexion a Base de Datos
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// MIDDLEWARE GLOBAL DE ERRORES — evita que se filtren stack traces al cliente
app.Use(async (context, next) =>
{
    try
    {
        await next(context);
    }
    catch (Exception ex)
    {
        context.Response.ContentType = "application/json";
        var (statusCode, mensaje) = ex switch
        {
            UnauthorizedAccessException => (401, ex.Message),
            KeyNotFoundException => (404, ex.Message),
            ArgumentException => (400, ex.Message),
            _ => (500, "Error interno del servidor.")
        };
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(new { mensaje });
    }
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowReactApp");

// ORDEN VITAL: Autenticacion antes que Autorizacion
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
