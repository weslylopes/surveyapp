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
    public partial class Funcionario : System.Web.UI.Page
    {
        IList<Ordem> ListaOrdem = new List<Ordem>();
        static Ordem ObjOrdem = new Ordem();
        static IList<Servidor.MODEL.Funcionario> ListaFuncionario = new List<Servidor.MODEL.Funcionario>();
        int sequencia;
        MistoBO objMistoBO = new MistoBO();
        int IdFilial;
        int IdMatriz;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                ////if ((IList<Ordem>)Application["ListaOrdem"] != null)
                ////    ListaOrdem = (IList<Ordem>)Application["ListaOrdem"];
                //else 

                //if ((IList<Ordem>)Session["ListaOrdem"] != null)
                //    throw new Exception("Application E SESSION DA LISTAORDEM EXPIROU!");

                //if ((int)Session["IdFilial"] == 0)
                //    throw new Exception("SESSION FILIAL EXPIROU!");

                //if ((int)Session["IdMatriz"] == 0)
                //    throw new Exception("SESSION MATRIZ EXPIROU!");

                //if ((int)Session["sequencia"] == 0)
                //    throw new Exception("SESSION SEQUENCIA EXPIROU!");
                
                
                sequencia = (int)Session["sequencia"] + 1;
                IdFilial = ((int)Session["IdFilial"]);
                IdMatriz = ((int)Session["IdMatriz"]);
                ListaOrdem = (IList<Ordem>)Session["ListaOrdem"];

                if (!IsPostBack)
                {
                    Montar();
                    CarregarFuncionarios();
                }
                
            }
            catch (Exception erro)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Mensagem de advertência", "alert('" + erro + "')", true);
            }
            finally
            {
                Response.AppendHeader("Refresh", "60; URL=IndexAPP.aspx?FILIAL=" + IdFilial + "&MATRIZ=" + IdMatriz);
            }
        }

        protected void Executar()
        {   
            if (ListaOrdem != null)
            {
                if (sequencia + 1 > ListaOrdem.OrderBy(x => x._Sequencia).LastOrDefault()._Sequencia)
                {
                    var ordem = ListaOrdem.OrderBy(x => x._Sequencia).FirstOrDefault();
                    var direct = objMistoBO.Redirect(ordem);
                    var url = $"{direct}?FILIAL={IdFilial}&MATRIZ={IdMatriz}";
                    Response.Redirect(url, false);
                    return;
                }
                foreach (var ordem in ListaOrdem)
                {   //soma mais hum para redirecionar a proxima ordem
                    if (ordem._Sequencia == sequencia + 1)
                    {
                        //Cache["ListaOrdem"] = ListaOrdem;
                        Session["sequencia"] = sequencia;

                        Response.Redirect(objMistoBO.Redirect(ordem), false);
                    }
                }
            }
        }

        protected void Montar()
        {            
            if (ListaOrdem != null)
            {
                foreach (var ordem in ListaOrdem)
                {
                    if (ordem._Sequencia == sequencia)
                    {
                        lblDescricao.Text = ordem._Pergunta._Descricao.Replace("%", "<br>");
                        lblDescricaoSX.Text = ordem._Pergunta._Descricao.Replace("%", "<br>");                    
                        ObjOrdem = ordem;
                    }
                }
            }

        }

        public void CarregarFuncionarios()
        {
            try
            {
                FuncionarioBO objFuncionarioBO = new FuncionarioBO();

                ListaFuncionario = objFuncionarioBO.TodosFuncionariosFilialHora(IdFilial);

                if(ListaFuncionario == null)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Mensagem de advertência", "alert('Não ha funcionários cadastrados.')", true);
                    return;
                }

                var filtrada = new List<Servidor.MODEL.Funcionario>();

                foreach (var c in ListaFuncionario)
                    if (c._Funcao == ObjOrdem._Objeto)
                        filtrada.Add(c);


                switch (filtrada.Count)
                {
                    case 1:
                        AutoEscolha(filtrada);
                        break;
                    case 0:
                        CaixaZero(ListaOrdem);
                        break;
                }


                lsvSelectFunc.DataSource = filtrada;
                lsvSelectFunc.DataBind();
            }
            catch (Exception)
            {

                throw;
            }

            

        }        

        protected void lsvSelectFunc_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            try
            {
                //seleciona o item clicado
                int i = e.Item.DataItemIndex;
                //identifica o tipo de componente e id
                Label lbl = (Label)lsvSelectFunc.Items[i].FindControl("lblIdFuncionario");
                //acessa as propriedades do comonente
                int id = Convert.ToInt32(lbl.Text);

                if (ListaFuncionario != null)
                {
                    foreach (var funcionario in ListaFuncionario)
                    {
                        if (funcionario._IdFuncionario == id)
                            Session["Funcionario"] = funcionario;
                    }
                }


                Executar();
            }
            catch (Exception)
            {
                
                throw;
            }
            
        }

        protected void AutoEscolha(IList<Servidor.MODEL.Funcionario> filtrada)
        {
            try
            {
                if (filtrada != null)
                {
                    foreach (var funcionario in filtrada)
                        Session["Funcionario"] = funcionario;                    
                }

                Executar();
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        protected void CaixaZero(IList<Ordem> ListOrdem)
        {
            try
            {
                if (ListOrdem != null)
                {
                    foreach (var ordem in ListOrdem)
                        if (ordem._Sequencia == sequencia)
                        {
                            if (ordem._Objeto == "Caixa")
                            {
                                sequencia = sequencia + 1;
                            }
                            else
                            {
                                sequencia = sequencia - 1;
                                Executar();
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