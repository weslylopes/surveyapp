using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Servidor.MODEL;
using Servidor.BO;
using Newtonsoft.Json;

namespace CamadaWEB.APP
{
    public partial class IndexAPP : System.Web.UI.Page
    {
        IList<Ordem> ListaOrdem = new List<Ordem>();        
        int sequencia = 1;
        static int IdFilial;
        static int IdMatriz;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                #region comentados                
                
                    //if (!String.IsNullOrEmpty(Request.QueryString["FILIAL"]))
                    //    IdFilial = Convert.ToInt32(Request.QueryString["FILIAL"]);
                    //else if (IdFilial == 0)
                    //    throw new Exception("SESSION FILIAL EXPIROU!");

                    //if (!String.IsNullOrEmpty(Request.QueryString["MATRIZ"]))
                    //    IdMatriz = Convert.ToInt32(Request.QueryString["MATRIZ"]);
                    //else if (IdMatriz == 0)
                    //    throw new Exception("SESSION MATRIZ EXPIROU!");

                    //HttpCookie cookiees = Request.Cookies["dataInitSisre"];
                    //if (cookiees.Value != null)
                    //{
                    //    data = cookiees.Value.ToString();
                //}
                #endregion
                try
                {
                    if (HttpContext.Current.Session["IdFilial"] != null && (int)HttpContext.Current.Session["IdFilial"] != 0)
                        IdFilial = (int)Session["IdFilial"];

                    if (HttpContext.Current.Session["IdMatriz"] != null && (int)HttpContext.Current.Session["IdMatriz"] != 0)
                        IdMatriz = (int)Session["IdMatriz"];
                }
                catch (Exception)
                {
                    Session["IdFilial"] = 0;
                    Session["IdMatriz"] = 0;
                    Session["ListaOrdem"] = null;
                }

                try
                {
                    if ((IList<Ordem>)HttpContext.Current.Session["ListaOrdem"] != null)
                    {
                        ListaOrdem = (IList<Ordem>)Session["ListaOrdem"];
                        string http = "90; URL=IndexAPP.aspx?FILIAL=" + IdFilial + "&MATRIZ=" + IdMatriz;
                        ltlRefresh.Text = " <meta http-equiv='refresh' content=' " + http + "'/>";
                    }
                    else
                    {
                        IdFilial = Convert.ToInt32(Request.QueryString["FILIAL"]);
                        IdMatriz = Convert.ToInt32(Request.QueryString["MATRIZ"]);
                        OrdemBO objOrdemBO = new OrdemBO();
                        ListaOrdem = objOrdemBO.BuscarTodosFilial(IdFilial);
                        Session["ListaOrdem"] = ListaOrdem;
                        Session["IdFilial"] = IdFilial;
                        Session["IdMatriz"] = IdMatriz;
                        Montar();
                        string http = "90; URL=IndexAPP.aspx?FILIAL=" + IdFilial + "&MATRIZ=" + IdMatriz;
                        ltlRefresh.Text = " <meta http-equiv='refresh' content=' " + http + "'/>";
                    } 
                }
                catch (Exception)
                {

                    IdFilial = Convert.ToInt32(Request.QueryString["FILIAL"]);
                    IdMatriz = Convert.ToInt32(Request.QueryString["MATRIZ"]);
                    OrdemBO objOrdemBO = new OrdemBO();
                    ListaOrdem = objOrdemBO.BuscarTodosFilial(IdFilial);
                    Session["ListaOrdem"] = ListaOrdem;
                    Session["IdFilial"] = IdFilial;
                    Session["IdMatriz"] = IdMatriz;
                    Montar();
                    string http = "90; URL=IndexAPP.aspx?FILIAL=" + IdFilial + "&MATRIZ=" + IdMatriz;
                    ltlRefresh.Text = " <meta http-equiv='refresh' content=' "+http+"'/>";
                    
                }
               

                if (!IsPostBack)
                {
                    Montar();
                }
                //ltlRefresh.Text = " <meta http-equiv='refresh' content=' 90; URL=IndexAPP.aspx?FILIAL='" + IdFilial + "'&MATRIZ='" + IdMatriz + "'/>'";
            }
            catch (Exception erro)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Mensagem de advertência", "alert('" + erro + "')", true);
            }
            
        }

        protected void Executar()
        {
            MistoBO objMistoBO = new MistoBO();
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
                        Session["sequencia"] = sequencia;
                        Session["IdFilial"] = IdFilial;
                        Session["IdMatriz"] = IdMatriz;
                        Response.Redirect(objMistoBO.Redirect(ordem), false);
                    }
                }
            }
        }

        protected void imbIniciar_Click(object sender, ImageClickEventArgs e)
        {
            Executar();
        }

        protected void Montar()
        {
            IList<Principal> objListaPrincipal = new List<Principal>();
            Session["ListaPrincipal"] = objListaPrincipal;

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
    }
}