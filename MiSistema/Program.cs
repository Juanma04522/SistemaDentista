using Microsoft.EntityFrameworkCore;
using MiSistema.Conexion;
using MiSistema.Repositories;
using MiSistema.Repositories.Interfaces;
using MiSistema.Services;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------
// 1. CONFIGURACIÓN DE BASE DE DATOS
// -----------------------------------------------------------
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// -----------------------------------------------------------
// 2. INYECCIÓN DE DEPENDENCIAS (REGISTRAR TUS CLASES)
// -----------------------------------------------------------

// A) Repositorios (Capa de Datos)
// "Cuando alguien pida IClienteRepositorio, dale una instancia de ClienteRepositorio"
builder.Services.AddScoped<IClienteRepositorio, ClienteRepositorio>();
builder.Services.AddScoped<ICitasRepositorio, CitaRepositorio>();
builder.Services.AddScoped<ITratamientoRepositorio, TratamientoRepositorio>();
builder.Services.AddScoped<IHorarioRepositorio, HorarioRepositorio>();
builder.Services.AddScoped<INotaClinica, NotaClinicaRepositorio>();
builder.Services.AddScoped<IHistorialClinico, HistorialClinicoRepositorio>();
builder.Services.AddScoped<IPagoRepositorio, PagoRepositorio>();
builder.Services.AddScoped<IGastosRepositorio, GastosRepositorio>();

// B) Servicios (Capa de Lógica)
builder.Services.AddScoped<ClienteServicio>();
builder.Services.AddScoped<CitaServicio>();
builder.Services.AddScoped<TratamientoServicio>();
builder.Services.AddScoped<HorarioServicio>();
builder.Services.AddScoped<NotaClinicaServicio>();
builder.Services.AddScoped<HistorialClinicoServicio>();
builder.Services.AddScoped<GastosServicio>();


// -----------------------------------------------------------
// 3. CONFIGURACIÓN DE CORS (Para que el Frontend se conecte)
// -----------------------------------------------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTodo", policy =>
    {
        policy.AllowAnyOrigin()   // Permite que React/Angular se conecten
              .AllowAnyMethod()   // Permite GET, POST, PUT, DELETE
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;

        options.JsonSerializerOptions.WriteIndented = true;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// -----------------------------------------------------------
// 4. ARCHIVOS ESTÁTICOS (¡IMPORTANTE PARA LAS FOTOS!)
// -----------------------------------------------------------
// Sin esto, tus fotos en 'wwwroot/imagenes_notas' serán invisibles
app.UseStaticFiles();

// Activar CORS antes de la autorización
app.UseCors("PermitirTodo");

app.UseAuthorization();

app.MapControllers();

app.Run();