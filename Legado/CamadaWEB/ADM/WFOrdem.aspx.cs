using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Servidor.BO;
using Servidor.MODEL;

namespace CamadaWEB.ADM
{
    public partial class WFOrdem : System.Web.UI.Page
    {
        OrdemBO objOrdemBO = new OrdemBO();
        Cliente cliente = null;
        Filial ObjFilial;

        protected void Page_Load(object sender, EventArgs e)
        {
            if ((((Filial)Session["Filial"])) == null)
                return;
            else
            {
                ObjFilial  = new Filial(cliente);
                ObjFilial = ((Filial)Session["Filial"]);
            }
                
            if (!IsPostBack)
                CarregarGrid();    
            
            
        }

        protected void ddlDefinição_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (ddlDefinição.SelectedValue)
            {
                case "":
                    DefineCampo("");
                    break;
                case "Boas Vindas":
                    DefineCampo("Boas Vindas");
                    break;

                case "Selecionar Funcionário":
                    DefineCampo("Selecionar Funcionário");
                    break;

                case "Avaliar Objeto":
                    DefineCampo("Avaliar Objeto");
                    break;

                case "Indicação":
                    DefineCampo("Indicação");
                    break;

                case "Agradecimento":
                    DefineCampo("Agradecimento");
                    break;

                case "Agradecimento com Prémio":
                    DefineCampo("Agradecimento com Prémio");
                    break;
            }
        }

        protected void CarregarGrid()
        {
            try
            {
                gvOrdem.DataSource = objOrdemBO.TableGridOrdem(ObjFilial._IdFilial);
                gvOrdem.DataBind();

                CarregarPerguntas();
            }
            catch (Exception)
            {
                
                throw;
            }           
            
        }

        protected void btnSalvarIncluir_Click(object sender, EventArgs e)
        {
            try
            {
                Ordem objOrdem = new Ordem();

                if (lblIdOrdem.Text != "")
                    objOrdem._IdOrdem = Convert.ToInt32(lblIdOrdem.Text);
                objOrdem._Definicao = ddlDefinição.SelectedValue;
                objOrdem._IdPergunta = Convert.ToInt32(ddlPergunta.SelectedValue);
                objOrdem._Objeto = ddlObjeto.SelectedValue;
                objOrdem._Sequencia = Convert.ToInt32(txtOrdem.Text);
                objOrdem._TipoAvalia = ddlTipoPesquisa.SelectedValue;
                objOrdem._IdFilial = ObjFilial._IdFilial;

                objOrdemBO.Gravar(objOrdem);

                lblMensagemModal.Text = "Ordem salva com sucesso!";
                lblMensagemModal.CssClass = "text-success";
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");
                LimparCampo();
                CarregarGrid();
            }
            catch (Exception)
            {
                
                throw;
            }
            
        }

        private void LimparCampo()
        {
            ddlTipoPesquisa.SelectedValue = "";
            ddlObjeto.SelectedValue = "";
            ddlTipoPesquisa.SelectedValue = "";
            txtOrdem.Text = "";
        }

        protected void btnExcluir_Click(object sender, EventArgs e)
        {
            try
            {
                if (lblIdOrdem.Text != "")
                {
                    objOrdemBO.Apagar(Convert.ToInt32(lblIdOrdem.Text));

                    lblMensagemModal.Text = "Ordem excluido com sucesso!";
                    lblMensagemModal.CssClass = "text-success";
                    ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");
                    LimparCampo();
                    CarregarGrid();
                }
                else
                {
                    lblMensagemModal.Text = "Selecione a ordem novamente!";
                    lblMensagemModal.CssClass = "text-warning";
                    ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");
                }
            }
            catch (Exception ex)
            {
                lblMensagemModal.Text = "Erro Ao excluir! " + ex.Message;
                lblMensagemModal.CssClass = "text-danger";
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");

            }
        }

        

        protected void gvOrdem_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                //if (e.CommandName == "CONSULTAS")                
                int posicaoLinha = int.Parse((string)e.CommandArgument);
                int id = Convert.ToInt32(gvOrdem.DataKeys[posicaoLinha]["IdOrdem"]);
                Ordem objOrdem = new Ordem();
                objOrdem = objOrdemBO.BuscarOrdemID(id);
                CarregarPerguntas();

                ddlDefinição.SelectedValue = objOrdem._Definicao;
                ddlPergunta.SelectedValue = objOrdem._Pergunta._IdPergunta.ToString();
                ddlObjeto.SelectedValue = objOrdem._Objeto;
                ddlTipoPesquisa.SelectedValue = objOrdem._TipoAvalia;
                txtOrdem.Text = objOrdem._Sequencia.ToString();
                lblIdOrdem.Text = objOrdem._IdOrdem.ToString();

                DefineCampo(objOrdem._Definicao);
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        protected void DefineCampo(string definicao)
        {
            try
            {
                switch (ddlDefinição.SelectedValue)
                {
                    case "":
                        ddlTipoPesquisa.SelectedValue = "";
                        ddlTipoPesquisa.Visible = false;
                        ddlObjeto.SelectedValue = "";
                        ddlObjeto.Visible = false;
                        break;
                    case "Boas Vindas":
                        ddlTipoPesquisa.SelectedValue = "";
                        ddlTipoPesquisa.Visible = false;
                        ddlObjeto.SelectedValue = "";
                        ddlObjeto.Visible = false;
                        break;

                    case "Selecionar Funcionário":
                        ddlTipoPesquisa.SelectedValue = "";
                        ddlTipoPesquisa.Visible = false;
                        ddlObjeto.Visible = true;
                        break;

                    case "Avaliar Objeto":
                        ddlTipoPesquisa.Visible = true;
                        ddlObjeto.Visible = true;
                        break;

                    case "Indicação":
                        ddlTipoPesquisa.SelectedValue = "SimNao";
                        ddlTipoPesquisa.Visible = true;
                        ddlObjeto.SelectedValue = "Filial";
                        ddlObjeto.Visible = true;
                        break;

                    case "Agradecimento":
                        ddlTipoPesquisa.SelectedValue = "";
                        ddlTipoPesquisa.Visible = false;
                        ddlObjeto.SelectedValue = "";
                        ddlObjeto.Visible = false;
                        break;

                    case "Agradecimento com Prémio":
                        ddlTipoPesquisa.SelectedValue = "";
                        ddlTipoPesquisa.Visible = false;
                        ddlObjeto.SelectedValue = "";
                        ddlObjeto.Visible = false;
                        break;
                }
            }
            catch (Exception)
            {
                
                throw;
            }
            
        }

        protected void CarregarPerguntas()
        {
            try
            {
                PerguntaBO objPerguntaBO = new PerguntaBO();
                ddlPergunta.DataSource = objPerguntaBO.TodosPerguntaFilial(ObjFilial);
                ddlPergunta.DataBind();
            }
            catch (Exception)
            {
                
                throw;
            }
            
        }
    }
}