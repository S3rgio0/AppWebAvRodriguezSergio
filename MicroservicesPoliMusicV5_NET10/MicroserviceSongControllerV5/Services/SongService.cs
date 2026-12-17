using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Services;

/// <summary>
/// Implementación del servicio de canciones con EF Core.
/// Recibe el DbContext por constructor (inyección de dependencias).
/// </summary>
public class SongService(PoliMusicSongContext context) : ISongService
{
    // READ: todas las canciones, sin seguimiento de cambios (solo lectura)
    public async Task<IEnumerable<Song>> GetAllAsync() =>
        await context.Songs.AsNoTracking().OrderBy(s => s.Id).ToListAsync();

    // READ: una canción por Id (null si no existe)
    public async Task<Song?> GetByIdAsync(int id) =>
        await context.Songs.FindAsync(id);

    // CREATE: inserta y devuelve la canción con el Id generado por IDENTITY
    public async Task<Song> CreateAsync(Song song)
    {
        song.Id = 0;
        context.Songs.Add(song);
        await context.SaveChangesAsync();
        return song;
    }

    // UPDATE: actualiza los campos; false si la canción no existe
    public async Task<bool> UpdateAsync(int id, Song song)
    {
        var existing = await context.Songs.FindAsync(id);
        if (existing is null) return false;

        existing.Name = song.Name;
        existing.Path = song.Path;
        existing.Plays = song.Plays;
        await context.SaveChangesAsync();
        return true;
    }

    // DELETE: elimina la canción; false si no existe
    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await context.Songs.FindAsync(id);
        if (existing is null) return false;

        context.Songs.Remove(existing);
        await context.SaveChangesAsync();
        return true;
    }
}
