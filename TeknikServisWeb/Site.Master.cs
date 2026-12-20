using System;
using System.IO;

namespace TeknikServisWeb
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        /// <summary>Menüde bulunulan sayfayı vurgular.</summary>
        protected string Aktif(string sayfa) =>
            Path.GetFileNameWithoutExtension(Request.Path).Equals(sayfa, StringComparison.OrdinalIgnoreCase)
            || (sayfa == "default" && Request.Path.EndsWith("/")) ? "aktif" : "";

        protected void Page_Load(object sender, EventArgs e) { }
    }
}
