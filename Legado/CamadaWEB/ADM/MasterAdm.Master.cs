using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Servidor.MODEL;
using Servidor.BO;

namespace CamadaWEB.ADM
{
    public partial class MasterAdm : System.Web.UI.MasterPage
    {
        Filial ObjFilial;
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if ((((Filial)Session["Filial"])) == null)
            {
                string mensagem = "Usuário não identificado ou sessão expirada. Por favor, identifique-se no sistema";
                string url = "../Index.aspx";
                ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(), "alert('" + mensagem + "'); location='" + url + "';", true);
                return;
            }
            else
            {
                ObjFilial = ((Filial)Session["FILIAL"]);
            }

            if (ObjFilial != null)
            {
                if (!IsPostBack)
                {
                    lblCliente.Text = ObjFilial._Cliente._NomeFantasia;//nome fantasia do cliente
                    lblNomeFantasia.Text = ObjFilial._NomeFantasia;// nome fantasia da filial
                    imgFoto.ImageUrl = "/DEVELOPER/assets/img/logo/original/"+ObjFilial._Cliente._Foto;
                }
                
            }
            
        }       
        
    }
}