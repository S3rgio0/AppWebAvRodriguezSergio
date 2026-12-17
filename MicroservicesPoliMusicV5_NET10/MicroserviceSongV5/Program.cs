using MicroserviceSongV5.Data;
using MicroserviceSongV5.Endpoints;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// EF Core: DbContext registrado en el contenedor de inyección de dependencias (Scoped).
// La cadena de conexión se lee de appsettings.json -> ConnectionStrings:PoliMusicSong
builder.Services.AddDbContext<PoliMusicSongContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PoliMusicSong")));

// Validación automática de los DataAnnotations ([Required], [MaxLength]) en los endpoints -> 400
builder.Services.AddValidation();

// Documento OpenAPI (/openapi/v1.json) con el título del microservicio
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info.Title = "PoliMusic SergioRodriguez - MicroserviceSongV5";
        document.Info.Description = "Microservicio de canciones (Minimal API + EF Core) - BDD_PoliMusic_Song";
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
        options.SwaggerEndpoint("/openapi/v1.json", "MicroserviceSongV5 v1");
        options.DocumentTitle = "PoliMusic SergioRodriguez - MicroserviceSongV5";
    });
}

app.UseHttpsRedirection();

// Endpoints CRUD de canciones: /api/songs
app.MapSongEndpoints();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
