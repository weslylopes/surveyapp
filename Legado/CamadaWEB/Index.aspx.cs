using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Servidor.MODEL;
using Servidor.BO;
using System.Net.Mail;



namespace CamadaWEB
{
    public partial class Index : System.Web.UI.Page
    {
        Cliente ObjCliente = null;
        MLogin objLogin = new MLogin();
        MLoginBO objLoginBO = new MLoginBO();
        
         

        protected void Page_Load(object sender, EventArgs e)
        {
            Session.RemoveAll();
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (String.IsNullOrEmpty(txtLogin.Text))
                    throw new Exception("INFORME O NOME DE LOGIN!");
                if (String.IsNullOrEmpty(txtSenha.Text))
                    throw new Exception("INFORME A SENHA!");
                string login = txtLogin.Text;
                string senha = txtSenha.Text;

                objLogin = objLoginBO.Login(login, senha);

                if (objLogin != null)
                {
                    Filial objFilial = new Filial(ObjCliente);
                    FilialBO objFilialBO = new FilialBO();

                    switch (objLogin._TipoAcesso)
                    {
                        case "FILIAL":

                            objFilial = objFilialBO.BuscarPeloID(objLogin._IdFilial.HasValue ? objLogin._IdFilial.Value : 1);
                            Session["FILIAL"] = objFilial;
                            Response.Redirect("/ADM/IndexAdm.aspx");
                            break;

                        case "MATRIZ":
                            Cliente objCliente = new Cliente();
                            ClienteBO objClienteBO = new ClienteBO();
                            objCliente = objClienteBO.BuscarPeloID(objLogin._IdCliente.HasValue ? objLogin._IdCliente.Value : 1);
                            Session["CLIENTE"] = objCliente;
                            Response.Redirect("/MATRIZ/IndexMatriz.aspx");
                            break;

                        case "AVALIACAO":
                            Session["IdFilial"] = objLogin._IdFilial;
                            Session["IdMatriz"]  = objLogin._IdCliente;

                            FuncionarioBO objFuncionarioBO = new FuncionarioBO();
                            IList<Servidor.MODEL.Funcionario> ListaFuncionario = new List<Servidor.MODEL.Funcionario>();
                            ListaFuncionario = objFuncionarioBO.TodosFuncionariosFilial(objLogin._IdFilial.HasValue ? objLogin._IdFilial.Value : 1);
                            Session["ListaFuncionario"] = ListaFuncionario;

                            //todo: definir id da sesion com id da filial
                            OrdemBO objOrdemBO = new OrdemBO();
                            IList<Ordem> ListaOrdem = new List<Ordem>();
                            ListaOrdem = objOrdemBO.BuscarTodosFilial(objLogin._IdFilial.HasValue ? objLogin._IdFilial.Value : 1);
                            Session["ListaOrdem"] = ListaOrdem;

                            //objFilial = objFilialBO.BuscarPeloID(objLogin._IdFilial);
                            //Session["FILIAL"] = objFilial;                            
                            //IList<Ordem> ListaOrdem = new List<Ordem>();
                            //OrdemBO objOrdemBO = new OrdemBO();
                            //ListaOrdem = objOrdemBO.BuscarTodosFilial(objLogin._IdFilial);
                            //Session["ListaOrdem"] = ListaOrdem;

                            Response.Redirect("/APP/IndexAPP.aspx");
                            break;

                        case "DEVELOPER":
                            Session["ATIVO"] = "ATIVO";
                            Response.Redirect("/DEVELOPER/IndexDeveloper.aspx");
                            break;
                    }

                }
                else
                {
                    divAlert.Visible = true;
                    ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#myModal').modal('toggle');</script>");
                }

            }
            catch (Exception erro)
            {
                divAlert.Visible = true;
                lblAlertSenha.Text = erro.Message;
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#myModal').modal('toggle');</script>");
            }
        }

        protected void btnEmailSenha_Click(object sender, EventArgs e)
        {    
            

            //Define os dados do e-mail
            string nomeRemetente = txtnome.Text;
            string emailRemetente = "atendimento@sisreport.com";
            string senha = "nb10v6w16";

            //Host da porta SMTP
            string SMTP = "smtp.sisreport.com";

            string emailDestinatario = "atendimento@sisreport.com";
            string emailComCopia        = "wesly.lopes.moura@gmail.com";
            //string emailComCopiaOculta  = "email@comcopiaoculta.com.br";

            string assuntoMensagem = "E-mail Site Sisreport: "+ txtEmail.Text;
            string conteudoMensagem = txtMensagem.Text;

            //Cria objeto com dados do e-mail.
            MailMessage objEmail = new MailMessage();

            //Define o Campo From e ReplyTo do e-mail.
            objEmail.From = new System.Net.Mail.MailAddress(nomeRemetente + "<" + emailRemetente + ">");

            //Define os destinatários do e-mail.
            objEmail.To.Add(emailDestinatario);

            //Enviar cópia para.
            objEmail.CC.Add(emailComCopia);

            //Enviar cópia oculta para.
            //objEmail.Bcc.Add(emailComCopiaOculta);

            //Define a prioridade do e-mail.
            objEmail.Priority = System.Net.Mail.MailPriority.Normal;

            //Define o formato do e-mail HTML (caso não queira HTML alocar valor false)
            objEmail.IsBodyHtml = true;

            //Define título do e-mail.
            objEmail.Subject = assuntoMensagem;

            //Define o corpo do e-mail.
            objEmail.Body = conteudoMensagem;


            //Para evitar problemas de caracteres "estranhos", configuramos o charset para "ISO-8859-1"
            objEmail.SubjectEncoding = System.Text.Encoding.GetEncoding("ISO-8859-1");
            objEmail.BodyEncoding = System.Text.Encoding.GetEncoding("ISO-8859-1");


            // Caso queira enviar um arquivo anexo
            //Caminho do arquivo a ser enviado como anexo
            //string arquivo = Server.MapPath("arquivo.jpg");

            // Ou especifique o caminho manualmente
            //string arquivo = @"e:\home\LoginFTP\Web\arquivo.jpg";

            // Cria o anexo para o e-mail
            //Attachment anexo = new Attachment(arquivo, System.Net.Mime.MediaTypeNames.Application.Octet);

            // Anexa o arquivo a mensagem
            //objEmail.Attachments.Add(anexo);

            //Cria objeto com os dados do SMTP
            System.Net.Mail.SmtpClient objSmtp = new System.Net.Mail.SmtpClient();

            //Alocamos o endereço do host para enviar os e-mails  
            objSmtp.Credentials = new System.Net.NetworkCredential(emailRemetente, senha);
            objSmtp.Host = SMTP;
            objSmtp.Port = 587;
            //Caso utilize conta de email do exchange da locaweb deve habilitar o SSL
            //objEmail.EnableSsl = true;

            //Enviamos o e-mail através do método .send()
            try
            {
                objSmtp.Send(objEmail);
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Mensagem de advertência", "alert('E-mail enviado com sucesso !')", true);
                ///Response.Write("E-mail enviado com sucesso !");
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Mensagem de advertência", "alert('Ocorreram problemas no envio do e-mail. Erro = " + ex.Message+"')", true);
                Response.Write("Ocorreram problemas no envio do e-mail. Erro = " + ex.Message);
            }
            finally
            {
                //excluímos o objeto de e-mail da memória
                objEmail.Dispose();
                //anexo.Dispose();
            }
 
        }

       

        
    }
}