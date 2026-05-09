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
    public partial class Estrelas : System.Web.UI.Page
    {
        IList<Ordem> ListaOrdem = new List<Ordem>();
        IList<Principal> objListaPrincipal;
        int sequencia;
        MistoBO objMistoBO = new MistoBO();
        int IdFilial;
        int IdMatriz;
        Servidor.MODEL.Funcionario ObjFuncionario;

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
                //if ((Servidor.MODEL.Funcionario)Session["Funcionario"] == null)
                //    throw new Exception("SESSION FUNCIONARIO EXPIROU OU ESTÁ NULA!");

                if ((IList<Principal>)Session["ListaPrincipal"] != null)
                    objListaPrincipal = ((IList<Principal>)Session["ListaPrincipal"]);

                sequencia = (int)Session["sequencia"] + 1;
                IdFilial = ((int)Session["IdFilial"]);
                IdMatriz = ((int)Session["IdMatriz"]);
                ObjFuncionario = ((Servidor.MODEL.Funcionario)Session["Funcionario"]);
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
                Response.AppendHeader("Refresh", "60; URL=IndexAPP.aspx?FILIAL=" + IdFilial + "&MATRIZ=" + IdMatriz);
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
                            //lblDescricaoSX.Text = ordem._Pergunta._Descricao.Replace("%", "<br>");                           
                            imgFuncionario.ImageUrl = "~/ADM/assets/img/func/ImgFinal/" + ObjFuncionario._Foto;
                            //imgFuncionarioXS.ImageUrl = "~/ADM/assets/img/func/pequena/" + ObjFuncionario._Foto;
                            lblFuncionario.Text = ObjFuncionario._Nome;
                            //lblFuncionarioXS.Text = ObjFuncionario._Nome;
                        }
                    }
                }
            }
            catch (Exception)
            {

                throw;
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
                

        protected void Estrela1_Click(object sender, ImageClickEventArgs e)
        {
            
                ManterInfo("1");
                Executar();
            
        }

        protected void Estrela2_Click(object sender, ImageClickEventArgs e)
        {
            
                ManterInfo("2");
                Executar();
           
        }

        protected void Estrela3_Click(object sender, ImageClickEventArgs e)
        {
            
                ManterInfo("3");
                Executar();
            
        }

        protected void Estrela4_Click(object sender, ImageClickEventArgs e)
        {
            
                ManterInfo("4");
                Executar();
            
        }

        protected void Estrela5_Click(object sender, ImageClickEventArgs e)
        {
            
                ManterInfo("5");
                Executar();
            
        }

        protected void ManterInfo(string valor)
        {
            try
            {
                Principal objPrincipal = new Principal();
                objPrincipal._IdCliente = IdMatriz;
                objPrincipal._IdFilial = IdFilial;
                objPrincipal._IdObjeto = ObjFuncionario._IdFuncionario;
                objPrincipal._Objeto = ObjFuncionario._Funcao;
                objPrincipal._TipoPesquisa = "Estrela";
                objPrincipal._Nota = valor;

                objListaPrincipal.Add(objPrincipal);
                Session["ListaPrincipal"] = objListaPrincipal;

            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}