using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MicroserviceSongControllerV5.Models;

/// <summary>
/// Entidad que representa una canción de PoliMusic (tabla TBL_SONG de BDD_PoliMusic_Song).
/// </summary>
[Table("TBL_SONG")]
public class Song
{
    // Clave primaria IDENTITY -> la genera SQL Server
    [Key]
    [Column("ID_SONG")]
    public int Id { get; set; }

    // Nombre de la canción: varchar(50) NOT NULL
    [Required]
    [MaxLength(50)]
    [Column("SONG_NAME", TypeName = "varchar(50)")]
    public string Name { get; set; } = string.Empty;

    // Ruta del archivo de audio: varchar(255) NOT NULL
    [Required]
    [MaxLength(255)]
    [Column("SONG_PATH", TypeName = "varchar(255)")]
    public string Path { get; set; } = string.Empty;

    // Número de reproducciones: admite NULL
    [Column("PLAYS")]
    public int? Plays { get; set; }
}
