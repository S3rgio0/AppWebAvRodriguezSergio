using System;
using System.Web;
using System.Web.Routing;

namespace WebAppPoliMusicV4
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            // URLs amigables: ~/Song -> Song.aspx
            RouteTable.Routes.MapPageRoute("Song", "Song", "~/Song.aspx");
            RouteTable.Routes.MapPageRoute("Default", "Default", "~/Default.aspx");
        }
    }
}
