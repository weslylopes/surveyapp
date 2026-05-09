using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Servidor.BO;
using Servidor.MODEL;

namespace CamadaWEB.MATRIZ
{
    public partial class IndexMatriz : System.Web.UI.Page
    {
        Cliente ObjCliente;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (((Cliente)Session["Cliente"]) == null)
                return;
            else
                ObjCliente = ((Cliente)Session["Cliente"]);

            if (!IsPostBack)
                CarregarMediaIndicacaoHumorEstrelaFiliais();
             
        }

        protected void CarregarMediaIndicacaoHumorEstrelaFiliais()
        {
            try
            {
                MistoBO objMistoBO = new MistoBO();
                string ano = ddlAno.SelectedValue;
                lsvHumorIndicFilial.DataSource = objMistoBO.IndicaçãoPosNegPorcentagem(ObjCliente._IdCliente, ano);
                lsvHumorIndicFilial.DataBind();
            }
            catch (Exception erro)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Mensagem de advertência", "alert('" + erro + "')", true);
            }
            
        }

        


        protected void lsvHumorIndicFilial_ItemCommand(object source, DataListCommandEventArgs e)
        {
            if (e.CommandName == "GetCodigo")
            {
                //lsvHumorIndicFilial.SelectedIndex = e.Item.ItemIndex; //Convert.ToInt32(e.CommandName);
                //int id = Convert.ToInt32(lsvHumorIndicFilial.[lsvHumorIndicFilial.SelectedIndex]);
                string codigoProduto = ((Label)e.Item.FindControl("lblIdFilial")).Text;
                //int id = Convert.ToInt32(e.CommandArgument);
                FilialBO objBO = new FilialBO();
                Session["FILIAL"] = objBO.BuscarPeloID(Convert.ToInt32(codigoProduto));
                if (((Filial)Session["FILIAL"]) != null)
                {
                    string url = "/ADM/IndexAdm.aspx?" + "id=" + codigoProduto;
                    Response.Redirect(url);
                    //Response.Write("<script>window.open('" + url + "' ,'_blank'); </script>");
                }
                    
            }
        }
    }
}