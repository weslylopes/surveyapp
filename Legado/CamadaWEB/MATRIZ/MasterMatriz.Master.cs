using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Servidor.MODEL;
using Servidor.BO;

namespace CamadaWEB.MATRIZ
{
    public partial class MasterMatriz : System.Web.UI.MasterPage
    {
        Cliente ObjCliente;
        protected void Page_Load(object sender, EventArgs e)
        {            
            if (ObjCliente == null)
            {
                if (((Cliente)Session["CLIENTE"]) == null)
                {
                    string mensagem = "Usuário não identificado ou sessão expirada. Por favor, identifique-se no sistema";
                    string url = "../Index.aspx";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(), "alert('" + mensagem + "'); location='" + url + "';", true);
                    return;
                }
                else if (ObjCliente == null)
                {
                    ObjCliente = ((Cliente)Session["CLIENTE"]);
                    lblCliente.Text = ObjCliente._NomeFantasia;//nome fantasia do cliente
                    lblNomeFantasia.Text = ObjCliente._NomeFantasia;// nome fantasia da filial
                    imgFoto.ImageUrl = "/DEVELOPER/assets/img/logo/pequena/" + ObjCliente._Foto;
                }
                
            }
            else
            {
                lblCliente.Text = ObjCliente._NomeFantasia;//nome fantasia do cliente
                lblNomeFantasia.Text = ObjCliente._NomeFantasia;// nome fantasia da filial
                imgFoto.ImageUrl = "/DEVELOPER/assets/img/logo/pequena/" + ObjCliente._Foto;
            }
        } 
    }
}