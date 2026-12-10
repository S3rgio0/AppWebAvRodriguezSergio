using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.UI;
using Newtonsoft.Json;
using WebAppPoliMusicV4.Models;

namespace WebAppPoliMusicV4
{
    public partial class Song : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadSongs();
                RegisterAsyncTask(new PageAsyncTask(LoadSongsRestXml));
            }
        }

        private void LoadSongs()
        {
            ServiceReferenceSong.WebServiceSongSoapClient client = new ServiceReferenceSong.WebServiceSongSoapClient();
            try
            {
                // Lista de objetos Song (WebMethod Read)
                gridViewSong.DataSource = client.Read();
                gridViewSong.DataBind();

                // DataSet (WebMethod ReadDataSet)
                gridViewSong1.DataSource = client.ReadDataSet().Tables[0];
                gridViewSong1.DataBind();

                client.Close();
            }
            catch
            {
                client.Abort();
                throw;
            }
        }

        // Consume la Web API REST (WebApiPoliMusicRestXMLV4)
        private async Task LoadSongsRestXml()
        {
            try
            {
                string apiUrl = ConfigurationManager.AppSettings["ApiSongUrl"];
                using (HttpClient httpClient = new HttpClient())
                {
                    HttpResponseMessage response = await httpClient.GetAsync(apiUrl);
                    response.EnsureSuccessStatusCode();
                    string json = await response.Content.ReadAsStringAsync();
                    List<SongModel> songs = JsonConvert.DeserializeObject<List<SongModel>>(json);

                    gridViewSongRestXml.DataSource = songs;
                    gridViewSongRestXml.DataBind();
                }
            }
            catch (Exception ex)
            {
                lblErrorRest.Text = "Error al consumir la API REST: " + ex.Message;
            }
        }
    }
}
