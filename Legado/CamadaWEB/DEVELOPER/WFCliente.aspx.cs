using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Servidor.MODEL;
using Servidor.BO;
using System.IO;

namespace CamadaWEB.DEVELOPER
{
    public partial class WFCliente : System.Web.UI.Page
    {
        ClienteBO objClienteBO = new ClienteBO();
        IList<Cliente> ListaCliente = new List<Cliente>();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(((string)Session["ATIVO"])))
                return;
            
            if (!IsPostBack)
            {
                CarregarGrid();
            }
        }

        protected void gvCliente_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                //if (e.CommandName == "CONSULTAS")                
                int posicaoLinha = int.Parse((string)e.CommandArgument);
                int id = Convert.ToInt32(gvCliente.DataKeys[posicaoLinha]["_IdCliente"]);
                Cliente objCliente = new Cliente();
                objCliente  = objClienteBO.BuscarPeloID(id);

                lblIdCliente.Text = objCliente._IdCliente.ToString();
                txtRazaoSocial.Text = objCliente._RazaoSocial;
                txtNomeFantasia.Text = objCliente._NomeFantasia;
                txtRamoAtividade.Text = objCliente._RamoAtividade;
                txtDataCadastro.Text = objCliente._DataCadastro.ToString("dd/MM/yyyy");
                txtRG.Text = objCliente._RG;
                txtCpf_cnpj.Text = objCliente._Cpf_Cnpj;
                txtEndereco.Text = objCliente._Endereco;
                txtNumero.Text = objCliente._Numero;
                txtBairro.Text = objCliente._Bairro;
                txtCidade.Text = objCliente._Cidade;
                ddlEstado.SelectedValue = objCliente._Estado;
                ddlStatus.SelectedValue = objCliente._Status;
                txtLogin.Text = objCliente._Login;
                txtIpServidor.Text = objCliente._IpServidor;
                txtPorta.Text = objCliente._Porta;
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
                Cliente objCliente = new Cliente();

                if (txtSenha.Text != txtConfirmarSenha.Text)
                    throw new Exception("SENHA NÃO CONFERE!");
                else
                {
                    if (lblIdCliente.Text != "")
                        objCliente._IdCliente = Convert.ToInt32(lblIdCliente.Text);
                    objCliente._RazaoSocial = txtRazaoSocial.Text.ToUpper();
                    objCliente._NomeFantasia = txtNomeFantasia.Text.ToUpper();
                    objCliente._RamoAtividade = txtRamoAtividade.Text.ToUpper();
                    objCliente._DataCadastro = Convert.ToDateTime(txtDataCadastro.Text.ToUpper());
                    objCliente._RG = txtRG.Text.ToUpper();
                    objCliente._Cpf_Cnpj = txtCpf_cnpj.Text.ToUpper();
                    objCliente._Endereco = txtEndereco.Text.ToUpper();
                    objCliente._Numero = txtNumero.Text.ToUpper();
                    objCliente._Bairro = txtBairro.Text.ToUpper();
                    objCliente._Cidade = txtCidade.Text.ToUpper();
                    objCliente._Estado = ddlEstado.SelectedValue;
                    objCliente._Status = ddlStatus.SelectedValue;
                    objCliente._Foto = TratarLogo();
                    objCliente._Login = txtLogin.Text.ToUpper();
                    objCliente._Senha = txtSenha.Text;
                    objCliente._IpServidor = txtIpServidor.Text;
                    objCliente._Porta = txtPorta.Text;
                     
                    objClienteBO.Gravar(objCliente);
                    CarregarGrid();

                    lblMensagemModal.Text = "Empresa Salva com sucesso!";
                    lblMensagemModal.CssClass = "text-success";
                    ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");
                }
            }
            catch (Exception erro)
            {

                lblMensagemModal.Text = erro.Message;
                lblMensagemModal.CssClass = "text-danger";
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");
            }
            
        }

        protected void CarregarGrid()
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

        protected void btnNovo_Click(object sender, EventArgs e)
        {
            try
            {
                lblIdCliente.Text = "";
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
                txtIpServidor.Text = "";
                txtPorta.Text = "";
                
            }
            catch (Exception erro)
            {
                lblMensagemModal.Text = erro.Message;
                lblMensagemModal.CssClass = "text-danger";
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");

            }
        }

        public string TratarLogo()
        {
            string retorno = "X";
            if (fupFoto.PostedFile.ContentLength < 8388608)
            {
                try
                {
                    string filename;
                    if (fupFoto.HasFile)
                    {
                        try
                        { //Aqui ele vai filtrar pelo tipo de arquivo 
                            if (fupFoto.PostedFile.ContentType == "image/jpeg"
                                || fupFoto.PostedFile.ContentType == "image/png"
                                || fupFoto.PostedFile.ContentType == "image/gif"
                                || fupFoto.PostedFile.ContentType == "image/bmp")
                            {
                                try
                                { //Obtem o HttpFileCollection 
                                    HttpFileCollection hfc = Request.Files;
                                    for (int i = 0; i < hfc.Count; i++)
                                    {
                                        HttpPostedFile hpf = hfc[i];
                                        if (hpf.ContentLength > 0)
                                        { //Pega o nome do arquivo 
                                            string nome = System.IO.Path.GetFileName(hpf.FileName);
                                            //Pega a extensão do arquivo 
                                            string extensao = Path.GetExtension(hpf.FileName);
                                            //Gera nome novo do Arquivo numericamente 
                                            filename = string.Format("{0:00000000000000}", GerarID());

                                            //atribui o nome do arquivo ao objeto
                                            retorno = filename + i + extensao;
                                            
                                            //Caminho a onde será salvo 
                                            hpf.SaveAs(Server.MapPath("/DEVELOPER/assets/img/logo/original/") + filename + i + extensao);
                                            //pega o arquivo já carregado "/Adm/imgUpload/" 
                                            string pth = Server.MapPath("/DEVELOPER/assets/img/logo/original/") + filename + i + extensao;

                                            //Redefine altura e largura da imagem e Salva o arquivo + prefixo 
                                            TratarFotos.resizeImageAndSaveCaminho(pth, 199, 199,"original", "pequena"); 
                                            
                                        }
                                    }
                                }
                                catch (Exception)
                                {

                                } // Mensagem se tudo ocorreu bem 
                                lblMensagemModal.Text = "Todas imagens carregadas com sucesso!";
                                lblMensagemModal.CssClass = "text-success";
                                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");

                            }
                            else
                            { // Mensagem notifica que é permitido carregar apenas 
                                // as imagens definida la em cima.                                 
                                lblMensagemModal.Text = "É permitido carregar apenas imagens!";
                                lblMensagemModal.CssClass = "text-danger";
                                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");

                            }
                        }
                        catch (Exception ex)
                        { // Mensagem notifica quando ocorre erros 
                            lblMensagemModal.Text = "O arquivo não pôde ser carregado. O seguinte erro ocorreu: " + ex.Message;
                            lblMensagemModal.CssClass = "text-danger";
                            ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");

                        }
                    }
                }
                catch (Exception ex)
                { // Mensagem notifica quando ocorre erros                     
                    lblMensagemModal.Text = "O arquivo não pôde ser carregado. O seguinte erro ocorreu: " + ex.Message;
                    lblMensagemModal.CssClass = "text-danger";
                    ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");

                }
            }
            if (retorno == "X")
                retorno = "";
            return retorno;
                
        }

        public Int64 GerarID()
        {
            try
            {
                DateTime data = new DateTime();
                data = DateTime.Now;
                string s = data.ToString().Replace("/", "").Replace(":", "").Replace(" ", "");
                return Convert.ToInt64(s);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}