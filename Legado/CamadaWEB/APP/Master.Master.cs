using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CamadaWEB.APP
{
    public partial class Master : System.Web.UI.MasterPage
    {
        //static int IdFilial;
        //static int IdMatriz;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

            //    if (IdFilial == 0)
            //    {
            //        if (Session["IdFilial"] == null)
            //            throw new Exception("SESSION FILIAL EXPIROU!");
            //        else 
            //            IdFilial = (int)Session["IdFilial"];
            //    }
            //    //else
            //    //{
            //    //    if (Session["IdFilial"] != null)
            //    //        IdFilial = (int)Session["IdFilial"];
            //    //    else
            //    //        throw new Exception("SESSION FILIAL EXPIROU!");
            //    //}

            //    if (IdMatriz == 0)
            //    {
            //        if (Session["IdMatriz"] == null)
            //            throw new Exception("SESSION MATRIZ EXPIROU!");
            //        else
            //            IdMatriz = (int)Session["IdMatriz"];
            //    }
            //    //else
            //    //{
            //    //    if (Session["IdMatriz"] != null)
            //    //        IdMatriz = (int)Session["IdMatriz"];
            //    //    else
            //    //        throw new Exception("SESSION MATRIZ EXPIROU!");
            //    //}
                    
               
                
            }
            catch (Exception erro)
            {
            //    if (erro.Message == "SESSION FILIAL EXPIROU!" || erro.Message == "SESSION MATRIZ EXPIROU!")
            //        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), 
            //            "msg", "alert('"+erro+"');window.location.href='LoginPesquisa.aspx'", true);
            //    else
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Mensagem de advertência", "alert('" + erro + "')", true);
            }
        }
    }
}