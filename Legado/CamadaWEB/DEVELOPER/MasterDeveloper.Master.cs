using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CamadaWEB.Developer
{
    public partial class MasterDeveloper : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(((string)Session["ATIVO"])))
            {
                string mensagem = "Usuário não identificado ou sessão expirada. Por favor, identifique-se no sistema";
                string url = "../Index.aspx";
                ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(), "alert('" + mensagem + "'); location='" + url + "';", true);
                return;
            }
        }
    }
}