using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
//using System.Web.Caching;
using Servidor.BO;
using Servidor.MODEL;
using Newtonsoft.Json;
using CamadaWEB.DEVELOPER;

namespace CamadaWEB.APP
{
    public partial class LoginPesquisa : System.Web.UI.Page
    {
        Cliente ObjCliente = null;
        MLogin objLogin = new MLogin();
        MLoginBO objLoginBO = new MLoginBO();
        IList<Ordem> ListaOrdem = new List<Ordem>();
        IList<Servidor.MODEL.Funcionario> ListaFuncionario = new List<Servidor.MODEL.Funcionario>();
        protected void Page_Load(object sender, EventArgs e)
        {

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
                    if (objLogin._TipoAcesso == "AVALIACAO")
                    {
                        txtIdFilial.Text = objLogin._IdFilial.HasValue ? objLogin._IdFilial.ToString() : "1";
                        txtIdMatriz.Text = objLogin._IdCliente.HasValue ? objLogin._IdCliente.ToString() : "1";
                        Session["IdFilial"] = objLogin._IdFilial;
                        Session["IdMatriz"]  = objLogin._IdCliente;

                        FuncionarioBO objFuncionarioBO = new FuncionarioBO();
                        ListaFuncionario = objFuncionarioBO.TodosFuncionariosFilial(objLogin._IdFilial.HasValue ? objLogin._IdFilial.Value : 1);
                        Session["ListaFuncionario"] = ListaFuncionario;

                        //todo: definir id da sesion com id da filial
                        OrdemBO objOrdemBO = new OrdemBO();
                        ListaOrdem = objOrdemBO.BuscarTodosFilial(objLogin._IdFilial.HasValue ? objLogin._IdFilial.Value : 1);
                        Session["ListaOrdem"] = ListaOrdem;

                        //HttpCookie cookie = new HttpCookie("dataInitSisre");
                        //cookie.Value = DateTime.Now.ToString();
                        //TimeSpan somarTempo = new TimeSpan(0, 24, 0, 0);
                        //cookie.Expires = DateTime.Now + somarTempo;
                        //Response.Cookies.Add(cookie);
                        
                        Response.Redirect("IndexAPP.aspx?FILIAL=" + txtIdFilial.Text + "&MATRIZ=" + txtIdMatriz.Text, false);

                    }
                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Mensagem de advertência", "alert('Login ou senha incorretos!')", true);

                    }
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Mensagem de advertência", "alert('Login ou senha incorretos!')", true);
                }

            }
            catch (Exception erro)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Mensagem de advertência", "alert('" + erro + "')", true);
            }
        }

        protected void MensagemPop()
        {
            Response.Write("<div id=\"divAlertBootstrap\" style=\"width:100%; position:fixed; top:0px; margin: 0px; text-align:center; font-weight:bold; z-index:999; display: none;\" class=\"alert alert-success\">" +
                    "Caixa de alerta com Bootstrap funcionando corretamente!</div>" +
                    "<script type=\"text/javascript\">window.onload=function(){alertBootstrap();};</script>");
        }
    }
}