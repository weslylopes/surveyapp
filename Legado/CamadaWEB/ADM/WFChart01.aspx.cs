using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Servidor.MODEL;
using Servidor.BO;
using System.Web.Script.Serialization;

namespace CamadaWEB.ADM
{
    public partial class WFChart01 : System.Web.UI.Page
    {
        static Servidor.MODEL.Funcionario ObjFuncionario;
        Filial ObjFilial;
        FuncionarioBO objFuncionarioBO = new FuncionarioBO();
        //variaveis para comunicacao com front-end
        public string ChartCategoria { get; set; }
        public string ChartName { get; set; }
        public string ChartData { get; set; }
        public string ChartPieSim { get; set; }
        public string ChartPieNao { get; set; }
        public string ChartPieTotal { get; set; }
        public string ChartDataLinear { get; set; }
        static public string DataInicial { get; set; }
        static public string DataFinal { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if ((((Filial)Session["Filial"])) == null)
                return;            
            else
                ObjFilial = ((Filial)Session["Filial"]);
            
            if (!IsPostBack)
            {
                
                TratarDatas();
                CarregarGridFuncionario();
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalBuscaPaciente').modal('toggle');</script>");
            }

            if (IsPostBack)
            {
                if (ObjFuncionario != null)
                {
                    //TratarDatas();
                    CarregarPorcentagemHumorFunc();
                }
            }                  
        }
        

        protected void CarregarPorcentagemHumorFunc()
        {
            try
            {
                MistoBO objMistoBO = new MistoBO();
                lsvHumorFunc.DataSource = objMistoBO.HumorPorFuncFilialBetween(ObjFilial._IdFilial,
                                                                        ObjFuncionario._IdFuncionario,
                                                                        DataInicial, DataFinal);
                lsvHumorFunc.DataBind();
            }
            catch (Exception erro)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Mensagem de advertência", "alert('" + erro + "')", true);
            }
            
        }

        protected void CarregarGridFuncionario()
        {
            try
            {                
                gvFuncionario.DataSource = objFuncionarioBO.TodosFuncionariosFilial(ObjFilial._IdFilial);
                gvFuncionario.DataBind();
            }
            catch (Exception erro)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Mensagem de advertência", "alert('" + erro + "')", true);
            }
        }

        protected void lbtnBuscarFuncionarioMoldal_Click(object sender, EventArgs e)
        {
            try
            {
                string nome = txtNomeFuncionarioMoldal.Text;
                gvFuncionario.DataSource = objFuncionarioBO.TodosFuncionarios(ObjFilial, nome);
                gvFuncionario.DataBind();
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalBuscaPaciente').modal('toggle');</script>");
            }
            catch (Exception )
            {
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalBuscaPaciente').modal('toggle');</script>");
            }
        }       

        protected void btnCancelarBuscaPaciente_Click(object sender, EventArgs e)
        {
            Response.Redirect("/ADM/IndexAdm.aspx");
        }

        protected void gvFuncionario_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                //if (e.CommandName == "CONSULTAS")                
                int posicaoLinha = int.Parse((string)e.CommandArgument);
                int id = Convert.ToInt32(gvFuncionario.DataKeys[posicaoLinha]["_IdFuncionario"]);                
                ObjFuncionario = objFuncionarioBO.BuscarFuncinarioID(id);
                lblNomeFuncioanrio.Text = ObjFuncionario._Nome + " " + ObjFuncionario._Sobrenome;
                lblProfissao.Text = ObjFuncionario._Profissao;
                
                lblFuncao.Text = ObjFuncionario._Funcao;
                imgFuncionario.ImageUrl = "~\\ADM\\assets\\img\\func\\ImgFinal\\" + ObjFuncionario._Foto;

                CarregarPorcentagemHumorFunc();
                ListaPizzaIndicacaoRelacioandoFunc();
                MediaFuncPeriodo3D();
                PizzaIndicacaoFunc();
                MontarChartLinear();
            }
            catch (Exception erro)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Mensagem de advertência", "alert('" + erro + "')", true);
            }
        }        

        protected void lbtSelectFuncionario_Click(object sender, EventArgs e)
        {
            ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalBuscaPaciente').modal('toggle');</script>");

        }

        protected void MediaFuncPeriodo3D()
        {
            try
            {
                MistoBO objMistoBO = new MistoBO();
                ChartEx objCartEx = new ChartEx();
                objCartEx = objMistoBO.BuscaPorFuncMediaMesEstrela(ObjFilial._IdFilial,
                                                                    DataInicial, DataFinal,
                                                                    ObjFuncionario._Funcao,
                                                                    ObjFuncionario._IdFuncionario);//todo: parametos aqui
                ChartName = objCartEx.name;
                
                JavaScriptSerializer oSerializer = new JavaScriptSerializer();
                ChartCategoria = oSerializer.Serialize(objCartEx.mes);
                ChartCategoria = ChartCategoria.Replace("\"", "'");

                JavaScriptSerializer oSerializer2 = new JavaScriptSerializer();
                ChartData = oSerializer2.Serialize(objCartEx.data);
            }
            catch (Exception erro)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Mensagem de advertência", "alert('" + erro + "')", true);
            }
            
        }

        protected void PizzaIndicacaoFunc()
        {
            try
            {
                MistoBO objMistoBO = new MistoBO();
                SumIndicaPorFunc objSum = new SumIndicaPorFunc();
                objSum = objMistoBO.BuscaSumIndicaPorFunc(ObjFilial._IdFilial,
                                                                    DataInicial, DataFinal, 
                                                                    ObjFuncionario._IdFuncionario);//todo: parametos aqui
                ChartPieSim = objSum.positivo.ToString();
                ChartPieNao = objSum.negativo.ToString();
                ChartPieTotal = (objSum.positivo + objSum.negativo).ToString();
            }
            catch (Exception erro)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Mensagem de advertência", "alert('" + erro + "')", true);
            }
        }

        protected void TratarDatas()
        {
            try
            {
                //MistoBO objM = new MistoBO();
                DateTime data = DateTime.Now;
                ddlDataAno.SelectedValue = data.Year.ToString();
                //ddlDataMesFinal.SelectedValue = data.Month.ToString();
                //ddlDataDiaFinal.SelectedValue = data.Day.ToString();
                //DataInicial = objM.FormatData(DI);
                DataFinal = ddlDataAno.SelectedValue + "-" + ddlDataMesFinal.SelectedValue + "-" + ddlDataDiaFinal.SelectedValue;

                DataInicial = ddlDataAno.SelectedValue + "-" + ddlDataMesInicial.SelectedValue + "-" + ddlDataDiaInicial.SelectedValue;
            }
            catch (Exception erro)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Mensagem de advertência", "alert('" + erro + "')", true);
            }
        }

        protected void btnFiltraData_Click(object sender, EventArgs e)
        {
            try
            {
                MistoBO objM = new MistoBO();
                //if (String.IsNullOrEmpty(txtDataInicial.Text))
                //    throw new Exception("CAMPO: DATA INICIAL, NÃO PODE SER VAZIO!");
                //else if (String.IsNullOrEmpty(txtDataFinal.Text))
                //    throw new Exception("CAMPO: DATA FINAL, NÃO PODE SER VAZIO!");
                
                //string dtIni = txtDataInicial.Text;
                //string dtFin = txtDataFinal.Text;
                //DateTime data;
                //if (!DateTime.TryParse(dtIni, out data))
                //    throw new Exception("Data Inicial Inválida!");
                //if (!DateTime.TryParse(dtFin, out data))
                //    throw new Exception("Data Final Inválida!");

                DataInicial = ddlDataAno.SelectedValue + "-" + ddlDataMesInicial.SelectedValue + "-" + ddlDataDiaInicial.SelectedValue;
                DataFinal = ddlDataAno.SelectedValue + "-" + ddlDataMesFinal.SelectedValue + "-" + ddlDataDiaFinal.SelectedValue;

                ListaPizzaIndicacaoRelacioandoFunc();
                CarregarPorcentagemHumorFunc();
                MediaFuncPeriodo3D();
                PizzaIndicacaoFunc();
                MontarChartLinear();
            }
            catch (Exception erro)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Mensagem de advertência", "alert('" + erro + "')", true);
            }
        }

        protected void ListaPizzaIndicacaoRelacioandoFunc()
        {
            try
            {
                MistoBO objMistoBO = new MistoBO();
                IList<SumIndicaPorFunc> Lista = new List<SumIndicaPorFunc>();
                Lista = objMistoBO.BuscaSumIndicaRelacionaPorFunc(ObjFilial._IdFilial,
                                                                    DataInicial, DataFinal, 
                                                                    ObjFuncionario._IdFuncionario);
                if (Lista != null)
                {
                    IList<Temp> ListaTemp = new List<Temp>();
                    int id = 1;
                    foreach (var item in Lista)
                    {
                        Temp objTemp = new Temp();
                        objTemp._Foto = item.funcionario._Foto;
                        objTemp._Nao = item.negativo.ToString();
                        objTemp._Sim = item.positivo.ToString();
                        objTemp._NomeFunc = item.funcionario._Nome;
                        objTemp._NumPesquisa = item.funcionario._Profissao;
                        objTemp._IdPizza = "id" + id.ToString();
                        objTemp._IdPizzaScript = "#id" + id.ToString();
                        objTemp._IdTotalIndic = (item.negativo + item.positivo).ToString();
                        ListaTemp.Add(objTemp);
                        id += 1;
                    }
                    lstRelacioandos.DataSource = ListaTemp;
                    lstRelacioandos.DataBind();
                    
                }

            }
            catch (Exception erro)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Mensagem de advertência", "alert('" + erro + "')", true);
            }
        }

        private class Temp
        {
            public string _Sim { get; set; }
            public string _Nao { get; set; }
            public string _IdPizza { get; set; }
            public string _NomeFunc { get; set; }
            public string _NumPesquisa { get; set; }
            public string _Foto { get; set; }
            public string _IdPizzaScript { get; set; }
            public string _IdTotalIndic { get; set; }
        }

        protected void MontarChartLinear()
        {
            try
            {
                
                MistoBO objMistoBO = new MistoBO();
                IList<ChartEx> listaResult = new List<ChartEx>();
                string ano;
                try
                {
                    DateTime DataAno = Convert.ToDateTime(DataInicial);
                    ano = DataAno.Year.ToString();
                }
                catch (Exception)
                {                    
                    ano = DateTime.Now.Year.ToString();
                }
                listaResult = objMistoBO.BuscaFuncMediaMesEstrela(ObjFilial._IdFilial, ano, ObjFuncionario._IdFuncionario);
                
                int numero = 1;
                foreach (var iten in listaResult)
                {
                    JavaScriptSerializer oSerializer2 = new JavaScriptSerializer();
                    //oSerializer1.Serialize(item);

                    if (numero == 1)
                    {
                        ChartDataLinear = oSerializer2.Serialize(iten);
                    }
                    else
                    {
                        ChartDataLinear = ChartDataLinear + "," + oSerializer2.Serialize(iten);
                    }
                    ChartDataLinear = ChartDataLinear.Replace('"', ' ');
                    numero = numero + 1;
                }
                ChartDataLinear = ChartDataLinear.Replace("*", "'");
            }
            catch (Exception)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Mensagem de advertência", "alert('Não Exite Dados!')", true);
            }

        }
    }
}