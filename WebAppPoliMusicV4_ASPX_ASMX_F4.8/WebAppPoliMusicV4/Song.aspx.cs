using System;
using System.Web.UI;

namespace WebAppPoliMusicV4
{
    public partial class Song : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadSongs();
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
    }
}
