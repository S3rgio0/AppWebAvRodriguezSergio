using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// EF Core: DbContext registrado en el contenedor de inyección de dependencias (Scoped).
// La cadena de conexión se lee de appsettings.json -> ConnectionStrings:PoliMusicSong
builder.Services.AddDbContext<PoliMusicSongContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PoliMusicSong")));

// Servicio de canciones: interfaz + implementación, una instancia por petición HTTP
builder.Services.AddScoped<ISongService, SongService>();

builder.Services.AddControllers();

// Documento OpenAPI (/openapi/v1.json) con el título del microservicio
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info.Title = "PoliMusic SergioRodriguez - MicroserviceSongControllerV5";
        document.Info.Description = "Microservicio de canciones (Controllers + servicios + EF Core) - BDD_PoliMusic_Song";
        return Task.CompletedTask;
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Swagger UI en /swagger, leyendo el documento OpenAPI generado por ASP.NET Core
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "MicroserviceSongControllerV5 v1");
        options.DocumentTitle = "PoliMusic SergioRodriguez - MicroserviceSongControllerV5";
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
