using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Servidor.BO;
using Servidor.MODEL;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;

namespace CamadaWEB.ADM
{
    public partial class IndexAdm : System.Web.UI.Page
    {
        Filial ObjFilial;
        //Cliente objCliente = null;
        public string ChartDataLinearPos { get; set; }
        public string ChartDataLinearNeg { get; set; }       

        protected void Page_Load(object sender, EventArgs e)
        {

            if ((((Filial)Session["Filial"])) == null)
            {                
                return;                
            }
            else
            {
                ObjFilial = ((Filial)Session["Filial"]);
            }
            
            if (!IsPostBack)
            {
                ddlAnoLinear.SelectedValue = DateTime.Now.Year.ToString();                
                MontarHumorEstrela();
            }
            MontarMédialinear();
        }

        protected void MontarMédialinear()
        {
            try
            {
                MistoBO objMistoBO = new MistoBO();
                ChartExLinear objLinear = new ChartExLinear();
                //DateTime ano = DateTime.Now;

                objLinear = objMistoBO.BuscaIndicaFilialMes(ObjFilial._IdFilial, ddlAnoLinear.SelectedValue);
                //if (objLinear.name != null)
                //{
                    JavaScriptSerializer oSerializer2 = new JavaScriptSerializer();
                    ChartDataLinearPos = oSerializer2.Serialize(objLinear.dataPos);
                    ChartDataLinearNeg = oSerializer2.Serialize(objLinear.dataNeg);
                //}
                //else
                //{
                //    divMensagem.Text = "<h4>Não possui dados para "+ ddlAnoLinear.SelectedValue + "</h4>";

                    
                //}
            }
            catch (Exception erro)
            {
               ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Mensagem de advertência", "alert('" + erro.Message + "')", true);
            }
        }

        protected void MontarHumorEstrela()
        {
            int ano;
            try
            {
                MistoBO objMistoBO = new MistoBO();
                //ano = DateTime.Now.Year;
                MediaHumorFilialAno objResult = new MediaHumorFilialAno();
                objResult = objMistoBO.BuscaSumIndicaPorFunc(ObjFilial._IdFilial, ddlAnoLinear.SelectedValue);

                styleExelente.Style.Add( "width " , objResult.otimo.ToString() + "%");
                labelPctExcelente.Text = objResult.otimo.ToString() + "%";
                styleBom.Style.Add( "width " , objResult.bom.ToString() + "%");
                labelPctBom.Text = objResult.bom.ToString() + "%";
                styleRuin.Style.Add( "width " , objResult.mau.ToString() + "%");
                labelPctRuin.Text = objResult.mau.ToString() + "%";
                styleMuitoRuin.Style.Add( "width " , objResult.pessimo.ToString() + "%");
                labelPctMuitoRuin.Text = objResult.pessimo.ToString() + "%";
                styleEstrela.Style.Add( "width " , objResult.estrela.ToString().Replace(",",".") + "%");
                labelPctEstrela.Text = (objResult.estrela /2 /10).ToString("0.0") + "/Média";
            }
            catch (Exception erro)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Mensagem de advertência", "alert('" + erro.Message + "')", true);
            }            

        }
    }
}