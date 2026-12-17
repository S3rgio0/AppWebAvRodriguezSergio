using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Services;

/// <summary>
/// Contrato del servicio de canciones. El controlador depende de esta interfaz,
/// no de la implementación concreta (inversión de dependencias).
/// </summary>
public interface ISongService
{
    Task<IEnumerable<Song>> GetAllAsync();
    Task<Song?> GetByIdAsync(int id);
    Task<Song> CreateAsync(Song song);
    Task<bool> UpdateAsync(int id, Song song);
    Task<bool> DeleteAsync(int id);
}
