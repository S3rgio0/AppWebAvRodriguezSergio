using MicroserviceSongV5.Data;
using MicroserviceSongV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongV5.Endpoints;

/// <summary>
/// Endpoints CRUD del microservicio de canciones con estilo Minimal API.
/// </summary>
public static class SongEndpoints
{
    public static RouteGroupBuilder MapSongEndpoints(this IEndpointRouteBuilder routes)
    {
        // Todas las rutas comparten el prefijo /api/songs y la etiqueta "Songs" en Swagger
        var group = routes.MapGroup("/api/songs").WithTags("Songs");

        // READ: lista todas las canciones (el DbContext se inyecta en cada handler)
        group.MapGet("/", async (PoliMusicSongContext db) =>
            await db.Songs.AsNoTracking().OrderBy(s => s.Id).ToListAsync())
            .WithName("GetSongs");

        // READ: obtiene una canción por su Id -> 200 o 404
        group.MapGet("/{id:int}", async (int id, PoliMusicSongContext db) =>
            await db.Songs.FindAsync(id) is Song song
                ? Results.Ok(song)
                : Results.NotFound())
            .WithName("GetSongById");

        // CREATE: inserta una canción nueva -> 201 Created con la ubicación del recurso
        group.MapPost("/", async (Song song, PoliMusicSongContext db) =>
        {
            song.Id = 0; // el Id lo genera la columna IDENTITY
            db.Songs.Add(song);
            await db.SaveChangesAsync();
            return Results.Created($"/api/songs/{song.Id}", song);
        })
        .WithName("CreateSong");

        // UPDATE: modifica una canción existente -> 204 No Content o 404
        group.MapPut("/{id:int}", async (int id, Song input, PoliMusicSongContext db) =>
        {
            var song = await db.Songs.FindAsync(id);
            if (song is null) return Results.NotFound();

            song.Name = input.Name;
            song.Path = input.Path;
            song.Plays = input.Plays;
            await db.SaveChangesAsync();
            return Results.NoContent();
        })
        .WithName("UpdateSong");

        // DELETE: elimina una canción -> 204 No Content o 404
        group.MapDelete("/{id:int}", async (int id, PoliMusicSongContext db) =>
        {
            var song = await db.Songs.FindAsync(id);
            if (song is null) return Results.NotFound();

            db.Songs.Remove(song);
            await db.SaveChangesAsync();
            return Results.NoContent();
        })
        .WithName("DeleteSong");

        return group;
    }
}
