using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Servidor.MODEL;
using Servidor.BO;

namespace CamadaWEB.ADM
{
    public partial class WFChart02 : System.Web.UI.Page
    {
        Filial ObjFilial;

        public string Series1 { get; set; }
        public string Series2 { get; set; }
        public string Xaxis { get; set; }
     

        //public string _Teste
        //{
        //    get { return teste; }
        //    set { teste = value; }
        //}

        protected void Page_Load(object sender, EventArgs e)
        {
            if ((((Filial)Session["Filial"])) == null)
                return;
            else
                ObjFilial = ((Filial)Session["Filial"]);

            if (!IsPostBack)
            {
                ddlAno.SelectedValue = DateTime.Now.Year.ToString();
            }
            MontarChart();
            CarregarPorcentagemHumorFunc();
            
        }

        protected void MontarChart()
        {
            try
            {
                /*X axis coordinates*/
                //List<string> lstXaxis = new List<string>();
                string lstXaxis = ("'Jan'" + "," + "'Feb'" + "," + "'Mar'" + "," + "'Apr'" + "," + "'May'" + "," + "'Jun'" + "," + "'Jul'" + "," + "'Aug'" + "," + "'Sep'" + "," + "'Oct'" + "," + "'Nov'" + "," + "'Dec'");

                //JavaScriptSerializer oSerializer = new JavaScriptSerializer();
                //string Xaxis = oSerializer.Serialize(lstXaxis);
                Xaxis = lstXaxis;

                /*Series1 - Yaxis*/

                MistoBO objMistoBO = new MistoBO();
                IList<ChartEx> listaResult = new List<ChartEx>();
                listaResult = objMistoBO.BuscaFuncMediaMesEstrela(ObjFilial._IdFilial, ddlAno.SelectedValue, ddlObjeto.SelectedValue);//TODO: rever parametros com session
                //===============================================================================
                //var filtra = new List<int>();
                
                ////loop para add os ids da lista total na lista nova
                //foreach (var item in listaResult)
                //    filtra.Add(Convert.ToInt32(item.mes));

                //filtra.Sort();
                //foreach (var item in filtra)
                //{
                //    switch (item)
                //    {
                //        case 1:
                //            lstXaxis = lstXaxis + "Jan";
                //            break;
                //        case 2:
                //            lstXaxis = lstXaxis + "Fev";
                //            break;
                //        case 3:
                //            lstXaxis = lstXaxis + "Mar";
                //            break;
                //        case 4:
                //            lstXaxis = lstXaxis + "Abr";
                //            break;
                //        case 5:
                //            lstXaxis = lstXaxis + "Mai";
                //            break;
                //        case 6:
                //            lstXaxis = lstXaxis + "Jun";
                //            break;
                //        case 7:
                //            lstXaxis = lstXaxis + "Jul";
                //            break;
                //        case 8:
                //            lstXaxis = lstXaxis + "Ago";
                //            break;
                //        case 9:
                //            lstXaxis = lstXaxis + "Set";
                //            break;
                //        case 10:
                //            lstXaxis = lstXaxis + "Out";
                //            break;
                //        case 11:
                //            lstXaxis = lstXaxis + "Nov";
                //            break;
                //        case 12:
                //            lstXaxis = lstXaxis + "Dez";
                //            break;
                //    }
                //}
                //JavaScriptSerializer oSerializer = new JavaScriptSerializer();
                //string Xaxis = oSerializer.Serialize(lstXaxis);
                //===============================================================================


                int num = 1;
                foreach (var item in listaResult)
                {
                    JavaScriptSerializer oSerializer1 = new JavaScriptSerializer();
                    //oSerializer1.Serialize(item);

                    if (num == 1)
                    {
                        Series1 = oSerializer1.Serialize(item);
                    }
                    else
                    {
                        Series1 = Series1 + "," + oSerializer1.Serialize(item);
                    }
                    Series1 = Series1.Replace('"', ' ');
                    num = num + 1;
                }
                if(Series1 != null)
                    Series1 = Series1.Replace("*", "'");
                //JavaScriptSerializer oSerializer2 = new JavaScriptSerializer();
                //Series1 = SeriesBuilder;
                int numero = 1;
                foreach (var iten in listaResult)
                {
                    JavaScriptSerializer oSerializer2 = new JavaScriptSerializer();
                    //oSerializer1.Serialize(item);

                    if (numero == 1)
                    {
                        Series2 = oSerializer2.Serialize(iten);
                    }
                    else
                    {
                        Series2 = Series2 + "," + oSerializer2.Serialize(iten);
                    }
                    Series2 = Series2.Replace('"', ' ');
                    numero = numero + 1;
                }
                if(Series2 != null)
                    Series2 = Series2.Replace("*", "'");
            }
            catch (Exception)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Mensagem de advertência", "alert('Não Exite Dados!')", true);
            }
            
        }

        protected void CarregarPorcentagemHumorFunc()
        {
            try
            {
                MistoBO objMistoBO = new MistoBO();
                lsvHumorFunci.DataSource = objMistoBO.HumorPorFuncFilial(ObjFilial._IdFilial, ddlAno.SelectedValue, ddlObjeto.SelectedValue);
                lsvHumorFunci.DataBind();
            }
            catch (Exception erro)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Mensagem de advertência", "alert('" + erro + "')", true);
            }

        }
    }
}