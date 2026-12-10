using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using WebApiPoliMusicRestXMLV4.Models;

namespace WebApiPoliMusicRestXMLV4.Repositories
{
    public class SongRepository
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString;

        public IEnumerable<Song> GetSongs()
        {
            List<Song> songs = new List<Song>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(
                "SELECT [ID_SONG],[SONG_NAME],[SONG_PATH],[SONG_PLAYS] FROM [TBL_SONG]", connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        songs.Add(MapSong(reader));
                    }
                }
            }
            return songs;
        }

        public Song GetSongById(int id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(
                "SELECT [ID_SONG],[SONG_NAME],[SONG_PATH],[SONG_PLAYS] FROM [TBL_SONG] WHERE ID_SONG = @Id", connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    return reader.Read() ? MapSong(reader) : null;
                }
            }
        }

        public int AddSong(Song song)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(
                "INSERT INTO TBL_SONG (SONG_NAME, SONG_PATH, SONG_PLAYS) OUTPUT INSERTED.ID_SONG VALUES (@SongName, @SongPath, @Plays)", connection))
            {
                command.Parameters.AddWithValue("@SongName", song.Name);
                command.Parameters.AddWithValue("@SongPath", song.Path);
                command.Parameters.AddWithValue("@Plays", song.Plays ?? (object)DBNull.Value);
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public int UpdateSong(Song song)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(
                "UPDATE TBL_SONG SET SONG_NAME=@SongName, SONG_PATH=@SongPath, SONG_PLAYS=@Plays WHERE ID_SONG=@Id", connection))
            {
                command.Parameters.AddWithValue("@SongName", song.Name);
                command.Parameters.AddWithValue("@SongPath", song.Path);
                command.Parameters.AddWithValue("@Plays", song.Plays ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Id", song.Id);
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        public int DeleteSong(int id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("DELETE FROM TBL_SONG WHERE ID_SONG=@Id", connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        private static Song MapSong(SqlDataReader reader)
        {
            return new Song
            {
                Id = Convert.ToInt32(reader["ID_SONG"]),
                Name = reader["SONG_NAME"].ToString(),
                Path = reader["SONG_PATH"].ToString(),
                Plays = reader["SONG_PLAYS"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["SONG_PLAYS"])
            };
        }
    }
}
