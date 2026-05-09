using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Servidor.MODEL;
using Servidor.BO;

namespace CamadaWEB.APP
{
    public partial class Agradecimento : System.Web.UI.Page
    {
        IList<Ordem> ListaOrdem = new List<Ordem>();
        int sequencia;
        MistoBO objMistoBO = new MistoBO();
        int IdFilial;
        int IdMatriz;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                //if ((IList<Ordem>)Application["ListaOrdem"] != null)
                //    ListaOrdem = (IList<Ordem>)Application["ListaOrdem"];
                //else 
                    
                if ((IList<Ordem>)Session["ListaOrdem"] != null)
                    ListaOrdem = (IList<Ordem>)Session["ListaOrdem"];
                //else
                //    throw new Exception("Application E SESSION DA LISTAORDEM EXPIROU!");

                //if ((int)Session["IdFilial"] == 0)
                //    throw new Exception("SESSION FILIAL EXPIROU!");
                //if ((int)Session["IdMatriz"] == 0)
                //    throw new Exception("SESSION MATRIZ EXPIROU!");
                
                //if ((int)Session["sequencia"] == 0)
                //    throw new Exception("SESSION SEQUENCIA EXPIROU!");

                sequencia = (int)Session["sequencia"] + 1; ;
                IdFilial = ((int)Session["IdFilial"]);
                IdMatriz = ((int)Session["IdMatriz"]);
                if(!IsPostBack)
                {
                    Montar();
                } 
            }
            catch (Exception erro)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Mensagem de advertência", "alert('" + erro + "')", true);
            }
            finally
            {
                Response.AppendHeader("Refresh", "3; URL=IndexAPP.aspx?FILIAL=" + IdFilial + "&MATRIZ=" + IdMatriz);
            }
        }

        protected void Montar()
        {            
            try
            {
                if (ListaOrdem != null)
                {
                    foreach (var ordem in ListaOrdem)
                    {
                        if (ordem._Sequencia == sequencia)
                        {
                            lblDescricao.Text = ordem._Pergunta._Descricao.Replace("%", "<br>");
                            lblDescricaoSX.Text = ordem._Pergunta._Descricao.Replace("%", "<br>");
                        }
                        
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
           
        }               

        protected void btnFinalizar_Click(object sender, EventArgs e)
        {
            Response.Redirect("/APP/IndexAPP.aspx", false);
        }

               
    }
}