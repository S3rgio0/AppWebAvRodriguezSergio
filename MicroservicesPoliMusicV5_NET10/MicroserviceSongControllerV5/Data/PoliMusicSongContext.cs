using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Data;

/// <summary>
/// DbContext de EF Core para la base de datos BDD_PoliMusic_Song.
/// Se registra en el contenedor de dependencias con AddDbContext (ciclo de vida Scoped).
/// </summary>
public class PoliMusicSongContext(DbContextOptions<PoliMusicSongContext> options) : DbContext(options)
{
    // Conjunto de canciones mapeado a la tabla TBL_SONG
    public DbSet<Song> Songs => Set<Song>();
}
