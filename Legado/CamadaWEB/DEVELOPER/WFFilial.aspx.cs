using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Servidor.MODEL;
using Servidor.BO;

namespace CamadaWEB.DEVELOPER
{
    public partial class WFFilial : System.Web.UI.Page
    {
        FilialBO objFilialBO = new FilialBO();
        IList<Filial> ListaFilial = new List<Filial>();
        ClienteBO objClienteBO = new ClienteBO();
        IList<Cliente> ListaCliente = new List<Cliente>();
        static Cliente ObjCliente;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(((string)Session["ATIVO"])))
                return;
        }
       

        protected void gvCliente_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                //if (e.CommandName == "CONSULTAS")                
                int posicaoLinha = int.Parse((string)e.CommandArgument);
                int id = Convert.ToInt32(gvCliente.DataKeys[posicaoLinha]["_IdCliente"]);
                //Cliente objCliente = new Cliente();
                ObjCliente = objClienteBO.BuscarPeloID(id);

                lblIdCliente.Text = ObjCliente._IdCliente.ToString();
                txtNomeCliente.Text = ObjCliente._RazaoSocial;
                txtNomeEmpresaGrid.Text = ObjCliente._RazaoSocial;
                CarregarGridFilial(ObjCliente._IdCliente);
            }
            catch (Exception erro)
            {
                lblMensagemModal.Text = erro.Message;
                lblMensagemModal.CssClass = "text-danger";
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");

            }
            
        }

        protected void btnBuscarEmpresa_Click(object sender, EventArgs e)
        {
            CarregarGridCliente();
            ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalTodasEmpresas').modal('toggle');</script>");
            //if (lblIdCliente.Text != "")
                //CarregarGridFilial(ObjCliente._IdCliente);
            
        }

        protected void btnBuscarEmpresaGrid_Click(object sender, EventArgs e)
        {
            CarregarGridCliente();
            ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalTodasEmpresas').modal('toggle');</script>");
            //if (lblIdCliente.Text != "")
                

        }

        
        protected void CarregarGridCliente()
        {
            try
            {
                ListaCliente = objClienteBO.BuscarTodos();
                gvCliente.DataSource = ListaCliente;
                gvCliente.DataBind();
            }
            catch (Exception erro)
            {
                lblMensagemModal.Text = erro.Message;
                lblMensagemModal.CssClass = "text-danger";
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");
            }
            
        }

        protected void CarregarGridFilial(int idCliente)
        {
            try
            {
                ListaFilial = objFilialBO.BuscarTodosIdCliente(idCliente);
                gvFilial.DataSource = ListaFilial;
                gvFilial.DataBind();
            }
            catch (Exception erro)
            {
                lblMensagemModal.Text = erro.Message;
                lblMensagemModal.CssClass = "text-danger";
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");
            }

        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                if (ObjCliente._IdCliente < 1)
                {
                    lblMensagemModal.Text = "Filial Salva com sucesso!";
                    lblMensagemModal.CssClass = "text-success";
                    ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");
                }
                else
                {
                    if (txtSenha.Text != txtConfirmarSenha.Text)
                        throw new Exception("SENHA NÃO CONFERE!");
                    else
                    {
                        Filial objFilial = new Filial(ObjCliente);
                        if (lblIdFilial.Text != "")
                            objFilial._IdFilial = Convert.ToInt32(lblIdFilial.Text);
                        if (ObjCliente._IdCliente != 0)
                            objFilial._Cliente = ObjCliente;
                        objFilial._RazaoSocial = txtRazaoSocial.Text.ToUpper();
                        objFilial._NomeFantasia = txtNomeFantasia.Text.ToUpper();
                        objFilial._RamoAtividade = txtRamoAtividade.Text.ToUpper();
                        objFilial._DataCadastro = Convert.ToDateTime(txtDataCadastro.Text.ToUpper());
                        objFilial._RG = txtRG.Text.ToUpper();
                        objFilial._Cpf_Cnpj = txtCpf_cnpj.Text.ToUpper();
                        objFilial._Endereco = txtEndereco.Text.ToUpper();
                        objFilial._Numero = txtNumero.Text.ToUpper();
                        objFilial._Bairro = txtBairro.Text.ToUpper();
                        objFilial._Cidade = txtCidade.Text.ToUpper();
                        objFilial._Estado = ddlEstado.SelectedValue;
                        objFilial._Status = ddlStatus.SelectedValue;
                        objFilial._Login = txtLogin.Text.ToUpper();
                        objFilial._Senha = txtSenha.Text;
                        objFilial._Terminal = txtTerminal.Text;

                        objFilialBO.Gravar(objFilial);
                        CarregarGridFilial(Convert.ToInt32(lblIdCliente.Text));

                        lblMensagemModal.Text = "Filial Salva com sucesso!";
                        lblMensagemModal.CssClass = "text-success";
                        ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");
                        LimpaCampo();
                    }
                }
            }
            catch (Exception erro)
            {

                lblMensagemModal.Text = erro.Message;
                lblMensagemModal.CssClass = "text-danger";
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");
            }
            finally
            {
                if (lblMensagemModal.Text == "SENHA NÃO CONFERE!")
                {
                    txtConfirmarSenha.Text = "";
                    txtSenha.Text = "";
                    txtSenha.Focus();
                }
            }
        }

        protected void LimpaCampo()
        {
            try
            {
                lblIdFilial.Text = "";
                txtRazaoSocial.Text = "";
                txtNomeFantasia.Text = "";
                txtRamoAtividade.Text = "";
                txtDataCadastro.Text = "";
                txtRG.Text = "";
                txtCpf_cnpj.Text = "";
                txtEndereco.Text = "";
                txtNumero.Text = "";
                txtBairro.Text = "";
                txtCidade.Text = "";
                ddlEstado.SelectedValue = "";
                ddlStatus.SelectedValue = "";
                txtLogin.Text = "";
                txtSenha.Text = "";
                txtConfirmarSenha.Text = "";
            }
            catch (Exception erro)
            {
                lblMensagemModal.Text = erro.Message;
                lblMensagemModal.CssClass = "text-danger";
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");

            }
            
        }

        protected void gvFilial_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                //if (e.CommandName == "CONSULTAS")                
                int posicaoLinha = int.Parse((string)e.CommandArgument);
                int id = Convert.ToInt32(gvFilial.DataKeys[posicaoLinha]["_IdFilial"]);
                Filial objFilial = new Filial(ObjCliente);
                objFilial = objFilialBO.BuscarPeloID(id);

                lblIdCliente.Text = ObjCliente._IdCliente.ToString();
                lblIdFilial.Text = objFilial._IdFilial.ToString();
                txtBairro.Text = objFilial._Bairro;
                txtCidade.Text = objFilial._Cidade;
                txtCpf_cnpj.Text = objFilial._Cpf_Cnpj;
                txtDataCadastro.Text = objFilial._DataCadastro.ToString("dd/MM/yyyy");
                txtEndereco.Text = objFilial._Endereco;
                txtLogin.Text = objFilial._Login;
                txtNomeFantasia.Text = objFilial._NomeFantasia;
                txtNumero.Text = objFilial._Numero;
                txtRamoAtividade.Text = objFilial._RamoAtividade;
                txtRazaoSocial.Text = objFilial._RazaoSocial;
                txtRG.Text = objFilial._RG;
                txtTerminal.Text = objFilial._Terminal;
                ddlEstado.Text = objFilial._Estado;
                ddlStatus.Text = objFilial._Status;
                
            }
            catch (Exception erro)
            {
                lblMensagemModal.Text = erro.Message;
                lblMensagemModal.CssClass = "text-danger";
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");

            }
        }
    }
}