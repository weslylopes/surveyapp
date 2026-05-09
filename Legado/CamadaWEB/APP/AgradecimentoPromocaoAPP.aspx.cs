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
    public partial class AgradecimentoPromocaoAPP : System.Web.UI.Page
    {
        int IdFilial;
        int IdMatriz;
        IList<Ordem> ListaOrdem = new List<Ordem>();
        int sequencia;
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

                IdFilial = ((int)Session["IdFilial"]);
                IdMatriz = ((int)Session["IdMatriz"]);
                sequencia = (int)Session["sequencia"] + 1;
                txtNumeroCel.Focus();

                if (!IsPostBack)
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
                ltlRefresh.Text = " <meta http-equiv='refresh' content=' 90; URL=IndexAPP.aspx?FILIAL='" + IdFilial + "'&MATRIZ='" + IdMatriz + "'/>'";
                //Response.AppendHeader("Refresh", "240; URL=IndexAPP.aspx?FILIAL=" + IdFilial + "&MATRIZ=" + IdMatriz);
            }
            
        }
        
        protected void imbFinalizar_Click(object sender, ImageClickEventArgs e)
        {
            
        }


        protected void btnFinalizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!String.IsNullOrEmpty(txtNumeroCel.Text))
                {
                    Promocao objPromocao = new Promocao();
                    objPromocao._Telefone = txtNumeroCel.Text;
                    objPromocao._IdCliente = IdMatriz;
                    objPromocao._IdFilial = IdFilial;
                    objPromocao._Data = DateTime.Now;

                    PromocaoBO objPromocaoBO = new PromocaoBO();
                    //objPromocaoBO.Gravar(objPromocao);
                    
                    lblDescricao.Text = "Obrigado!";
                    imgFinalizar.Visible = true;
                    btnRecusar.Visible = false;
                    btnFinalizar.Visible = false;
                    ltlRefresh.Text = " <meta http-equiv='refresh' content=' 3; URL=IndexAPP.aspx?FILIAL='" + IdFilial + "'&MATRIZ='" + IdMatriz + "'/>'";

                    //Response.AppendHeader("Refresh", "1000; URL=IndexAPP.aspx?FILIAL=" + IdFilial + "&MATRIZ=" + IdMatriz);
                    //ClientScriptManager cs = Page.ClientScript;
                    //cs.RegisterClientScriptBlock(this.GetType(), "onclick", "Redirecionar()", true);
                    
                }
                else
                {
                    divAlert.Visible = true;
                }
                
               
            }
            catch (Exception)
            {
                
                throw;
            }
            
        }

        

        protected void btnRecusar_Click(object sender, EventArgs e)
        {
            try
            {
                btnRecusar.Visible = false;
                btnFinalizar.Visible = false;
                imgFinalizar.Visible = true;
                lblDescricao.Text = "Obrigado!";
                
                ltlRefresh.Text = " <meta http-equiv='refresh' content=' 3; URL=IndexAPP.aspx?FILIAL=" + IdFilial + "&MATRIZ=" + IdMatriz + "'/>'";

                //Response.AppendHeader("Refresh", "3; URL=IndexAPP.aspx?FILIAL=" + IdFilial + "&MATRIZ=" + IdMatriz);
                //ClientScriptManager cs = Page.ClientScript;
                //cs.RegisterClientScriptBlock(this.GetType(), "onclick", "Redirecionar()", true);
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        protected void lbtnLimparTel_Click(object sender, EventArgs e)
        {
            txtNumeroCel.Text = "";
        }

        protected void txtNumeroCel_TextChanged(object sender, EventArgs e)
        {
            txtNumeroCel.Focus();
        }

        protected void Montar()
        {
            try
            {
                //objFilial = ((Filial)Cache["Filial"]);
                // logo da empresa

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
    }
}