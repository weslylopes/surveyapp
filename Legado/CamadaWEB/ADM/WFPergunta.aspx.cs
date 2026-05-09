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
    public partial class WFPergunta : System.Web.UI.Page
    {
        Filial ObjFilial;
        PerguntaBO objPerguntaBO = new PerguntaBO();
        IList<Pergunta> ListaPergunta = new List<Pergunta>();

        protected void Page_Load(object sender, EventArgs e)
        {
            if ((((Filial)Session["Filial"])) == null)
                return;
            else
                ObjFilial = ((Filial)Session["Filial"]);
            
            if (!IsPostBack)
                CarregarGrid();
            
        }

        protected void btnSalvarIncluir_Click(object sender, EventArgs e)
        {
            Pergunta objPergunta = new Pergunta();

            if (String.IsNullOrEmpty(txtDescricao.Text))
                throw new Exception("CAMPO: DESCRIÇÃO, NÃO PODE SER VAZIO!");
            
                if (!String.IsNullOrEmpty(lblIdPergunta.Text))
                    objPergunta._IdPergunta = Convert.ToInt32(lblIdPergunta.Text);

                objPergunta._Descricao = txtDescricao.Text;
                objPergunta._Html = "";
                objPergunta._IdFilial = ObjFilial._IdFilial;

                objPerguntaBO.Gravar(objPergunta);

                lblMensagemModal.Text = "Pergunta salvo com sucesso!";
                lblMensagemModal.CssClass = "text-success";
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");
                txtDescricao.Text = "";
                lblIdPergunta.Text = "";
                CarregarGrid();
            
        }

        protected void btnExcluir_Click(object sender, EventArgs e)
        {
            try
            {
                if (String.IsNullOrEmpty(lblIdPergunta.Text))
                    throw new Exception(" Selecione a pergunta novamente!");
                objPerguntaBO.Apagar(Convert.ToInt32(lblIdPergunta.Text));
                CarregarGrid();

                lblMensagemModal.Text = "Pergunta excluida com sucesso ! ";
                lblMensagemModal.CssClass = "text-sucsess";
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");
            }
            catch (Exception ex)
            {
                lblMensagemModal.Text = "Erro Ao excluir a pergunta! " + ex.Message;
                lblMensagemModal.CssClass = "text-danger";
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");

            }
        }

        protected void btnNovo_Click(object sender, EventArgs e)
        {
            txtDescricao.Text = "";
            lblIdPergunta.Text = "";
        }

        protected void CarregarGrid()
        {
            try
            {
                ListaPergunta = objPerguntaBO.TodosPerguntaFilial(ObjFilial);
                gvPergunta.DataSource = ListaPergunta;
                gvPergunta.DataBind();
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void gvPergunta_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                //if (e.CommandName == "CONSULTAS")                
                int posicaoLinha = int.Parse((string)e.CommandArgument);
                int id = Convert.ToInt32(gvPergunta.DataKeys[posicaoLinha]["_IdPergunta"]);
                Pergunta objPergunta = new Pergunta();
                objPergunta = objPerguntaBO.BuscarPerguntaID(id);

                txtDescricao.Text = objPergunta._Descricao;
                lblIdPergunta.Text = objPergunta._IdPergunta.ToString();
            }
            catch (Exception)
            {
                
                throw;
            }
        }
    }
}