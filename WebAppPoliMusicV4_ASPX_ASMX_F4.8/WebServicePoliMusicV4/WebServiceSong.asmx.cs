using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Services;
using WebServicePoliMusicV4.Entities;

namespace WebServicePoliMusicV4
{
    /// <summary>
    /// Servicio web SOAP + XML para la tabla TBL_SONG de BDD_PoliMusic.
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    public class WebServiceSong : WebService
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString;

        [WebMethod(Description = "Devuelve todas las canciones de TBL_SONG como DataSet")]
        public DataSet ReadDataSet()
        {
            DataSet dataSet = new DataSet();
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlDataAdapter adapter = new SqlDataAdapter(
                "SELECT ID_SONG, SONG_NAME, SONG_PATH, SONG_PLAYS FROM TBL_SONG", connection))
            {
                adapter.Fill(dataSet, "TBL_SONG");
            }
            return dataSet;
        }

        [WebMethod(Description = "Devuelve todas las canciones de TBL_SONG como lista de Song")]
        public List<Song> Read()
        {
            List<Song> songs = new List<Song>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(
                "SELECT ID_SONG, SONG_NAME, SONG_PATH, SONG_PLAYS FROM TBL_SONG", connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        songs.Add(new Song
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Path = reader.GetString(2),
                            Plays = reader.IsDBNull(3) ? (int?)null : reader.GetInt32(3)
                        });
                    }
                }
            }
            return songs;
        }

        [WebMethod(Description = "Inserta una canción en TBL_SONG")]
        public int Create(string name, string path)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(
                "INSERT INTO TBL_SONG (SONG_NAME, SONG_PATH, SONG_PLAYS) VALUES (@name, @path, 0)", connection))
            {
                command.Parameters.AddWithValue("@name", name);
                command.Parameters.AddWithValue("@path", path);
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        [WebMethod(Description = "Actualiza nombre y ruta de una canción de TBL_SONG")]
        public int Update(int id, string name, string path)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(
                "UPDATE TBL_SONG SET SONG_NAME = @name, SONG_PATH = @path WHERE ID_SONG = @id", connection))
            {
                command.Parameters.AddWithValue("@id", id);
                command.Parameters.AddWithValue("@name", name);
                command.Parameters.AddWithValue("@path", path);
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        [WebMethod(Description = "Elimina una canción de TBL_SONG")]
        public int Delete(int id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(
                "DELETE FROM TBL_SONG WHERE ID_SONG = @id", connection))
            {
                command.Parameters.AddWithValue("@id", id);
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }
    }
}
