using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Servidor.MODEL;
using System.Data;
//using System.Mat;

namespace Servidor.BO
{
    public class MistoBO
    {
        Cliente ObjCliente;

        public string Redirect(Ordem objOrdem)
        {
            string retorno = "";
            switch (objOrdem._Definicao)
            {
                case "Selecionar Funcionário":
                    retorno = "/APP/FuncionarioAPP.aspx";
                    break;

                case "Avaliar Objeto":
                    if (objOrdem._TipoAvalia == "Humor")
                        retorno = "/APP/SatisfacaoAPP.aspx";
                    if (objOrdem._TipoAvalia == "Estrela")
                        retorno = "/APP/EstrelasAPP.aspx";
                    if (objOrdem._TipoAvalia == "SimNao")
                        retorno = "/APP/IndicarAPP.aspx";
                    break;

                case "Indicação":
                    retorno = "/APP/IndicarAPP.aspx";
                    break;

                case "Agradecimento":
                    retorno = "/APP/AgradecimentoAPP.aspx";
                    break;

                case "Agradecimento com Prémio":
                    retorno = "/APP/AgradecimentoPromocaoAPP.aspx";
                    break;
                case "Boas Vindas":
                    retorno = "/APP/IndexAPP.aspx";
                    break;

            }
            return retorno;
        }

        

        /// <summary>
        /// Método para buscar uma lista de funcionarios
        /// com a soma de humor por tipo de humor ex:Bom
        /// somente do tipo Atemdente ou Caixa ou os dois
        /// </summary>
        /// <param name="IdPrincipal">id da matriz, ano vigente, objeto(atendente, caixa, todos)</param>
        /// <returns>DataTable</returns>
        public DataTable HumorPorFuncFilial(int idFilial, string ano, string objeto)
        {
            try
            {
                DataRow dr;
                DataTable dt = new DataTable();
                IList<SomaHumorFunc> ListaTotal = new List<SomaHumorFunc>();
                PrincipalBO objPrincipalBO = new PrincipalBO();
                FilialBO objFilialBO = new FilialBO();
                //lista total da busca de itens da pesquisa
                ListaTotal = objPrincipalBO.BuscaFuncPorFilialHumor(idFilial, ano, objeto);

                if (ListaTotal == null)
                    return dt;

                //lista do tipo int para receber os ids dos funcioanrios
                var filtraFunc = new List<int>();
                //loop para add os ids da lista total na lista nova
                foreach (var item in ListaTotal)
                    filtraFunc.Add(item._IdObjeto);
                //elimina numeros repitidos da própia lista
                filtraFunc = filtraFunc.Distinct().ToList();

                dt.Columns.Add("_Foto");
                dt.Columns.Add("_NomeFunc");
                dt.Columns.Add("_NumPesquisa");
                dt.Columns.Add("styleExelente");
                dt.Columns.Add("labelPctExcelente");
                dt.Columns.Add("styleBom");
                dt.Columns.Add("labelPctBom");
                dt.Columns.Add("styleRuin");
                dt.Columns.Add("labelPctRuin");
                dt.Columns.Add("styleMuitoRuin");
                dt.Columns.Add("labelPctMuitoRuin");
                dt.Columns.Add("styleEstrela");
                dt.Columns.Add("labelPctEstrela");

                foreach (var item in filtraFunc)
                {   //recebe o id do funcionario do filtro sem repeticao
                    int idFunc = item;
                    dr = dt.NewRow();
                    decimal vExcelente = 0, vBom = 0, vRuin = 0, vMuitoRuin = 0, vt = 0;
                    string prcExcelente, prcBom, prcRuin, prcMuitoRuin;

                    // faz a soma dos itens do mesmo funcionario
                    foreach (var index in ListaTotal)
                        if (index._IdObjeto == idFunc)
                            vt = vt + index._SumHumor;//soma numero total de humor por funcionario


                    foreach (var index in ListaTotal)
                    {   //compara o id do item com o id do filtro
                        if (index._IdObjeto == idFunc)
                        {   //soma numero total de humor por 

                            switch (index._IdHumor)
                            {
                                case 1:
                                    vMuitoRuin = index._SumHumor;
                                    prcMuitoRuin = (System.Decimal.Round(vMuitoRuin * 100 / vt)).ToString();
                                    dr["styleMuitoRuin"] = "width: " + prcMuitoRuin + "%";
                                    dr["labelPctMuitoRuin"] = prcMuitoRuin + "%";
                                    break;
                                case 2:
                                    vRuin = index._SumHumor;
                                    prcRuin = (System.Decimal.Round(vRuin * 100 / vt)).ToString();
                                    dr["styleRuin"] = "width: " + prcRuin + "%";
                                    dr["labelPctRuin"] = prcRuin + "%";
                                    break;
                                case 3:
                                    vBom = index._SumHumor;
                                    prcBom = (System.Decimal.Round(vBom * 100 / vt)).ToString();
                                    dr["styleBom"] = "width: " + prcBom + "%";
                                    dr["labelPctBom"] = prcBom + "%";
                                    break;
                                case 4:
                                    vExcelente = index._SumHumor;
                                    prcExcelente = (System.Decimal.Round(vExcelente * 100 / vt)).ToString();
                                    dr["styleExelente"] = "width: " + prcExcelente + "%";
                                    dr["labelPctExcelente"] = prcExcelente + "%";
                                    break;
                            }
                        }// fim mesmo funcionario
                    }// fim da linha do filtro
                    Funcionario objFuncionario = new Funcionario();
                    FuncionarioBO objFuncioanrioBO = new FuncionarioBO();
                    objFuncionario = objFuncioanrioBO.BuscarFuncinarioID(idFunc);

                    if (objFuncionario != null)
                    {

                        dr["_Foto"] = objFuncionario._Foto;
                        dr["_NomeFunc"] = objFuncionario._Nome + " (" + objFuncionario._Funcao + ")";
                        dr["_NumPesquisa"] = (vt > 1) ? vt.ToString() + " Avaliações!" : vt.ToString() + " Avaliação!";
                        string MediaEstrela = objPrincipalBO.BuscaMediaEstrelaFunc(idFilial, idFunc);
                        string calc = (Convert.ToInt32(Convert.ToDecimal(MediaEstrela) * 10) * 2).ToString();
                        dr["styleEstrela"] = "width: " + calc + "%";
                        dr["labelPctEstrela"] = MediaEstrela + "/Média";
                        dt.Rows.Add(dr);
                    }

                }
                dr = dt.NewRow();
                return dt;

            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// Método para buscar uma lista de funcioanrios 
        /// com a media de extrelas por mes  
        /// </summary>
        /// <param name="IdPrincipal">id da filial, ano, tipoObjeto</param>
        /// <returns>lista  ChartEx </returns>
        public IList<ChartEx> BuscaFuncMediaMesEstrela(int idFilial, string ano, string TObjeto)
        {
            try
            {
                IList<ChartEx> ListaChartEx = new List<ChartEx>();


                FuncionarioBO objFuncionarioBO = new FuncionarioBO();
                IList<MediaMesEstrelaFunc> ListaTotal = new List<MediaMesEstrelaFunc>();
                PrincipalBO objPrincipalBO = new PrincipalBO();
                FilialBO objFilialBO = new FilialBO();


                //lista total da busca de itens da pesquisa
                ListaTotal = objPrincipalBO.BuscaFuncMediaMesEstrela(idFilial, ano, TObjeto);

                if (ListaTotal == null)
                    return ListaChartEx;

                //lista do tipo int para receber os ids dos funcioanrios
                var filtraFunc = new List<int>();

                //loop para add os ids da lista total na lista nova
                foreach (var item in ListaTotal)
                    filtraFunc.Add(item._IdObjeto);

                //elimina numeros repitidos da própia lista
                filtraFunc = filtraFunc.Distinct().ToList();

                //executa a lista limpa de ids de funcionario um a um
                foreach (var itemIdFunc in filtraFunc)
                {
                    Funcionario objFuncioanrio = new Funcionario();
                    ChartEx objChartEx = new ChartEx();
                    objFuncioanrio = objFuncionarioBO.BuscarFuncinarioID(itemIdFunc);
                    if (objFuncioanrio != null)
                    {
                        objChartEx.name = "*" + objFuncioanrio._Nome + "*";

                        objChartEx.data = new List<Decimal>();
                        for (int i = 1; i < 13; i++)
                            objChartEx.data.Add(0);

                        foreach (var index in ListaTotal)
                        {//compara o id do item com o id do filtro
                            if (index._IdObjeto == itemIdFunc)
                            {
                                if (Convert.ToInt32(index._Mes) != 0)
                                    objChartEx.data[Convert.ToInt32(index._Mes) - 1] = index._Media;
                            }
                        }// fim mesmo funcionario

                        ListaChartEx.Add(objChartEx);
                    }// fim if
                }// fim da linha do filtro

                return ListaChartEx;
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// Método para buscar um funcioanrio
        /// com a media de extrelas por mes  
        /// </summary>
        /// <param name="IdPrincipal">id da filial, ano, idFuncionario</param>
        /// <returns>lista  ChartEx </returns>
        public IList<ChartEx> BuscaFuncMediaMesEstrela(int idFilial, string ano, int idFuncionario)
        {
            try
            {
                IList<ChartEx> ListaChartEx = new List<ChartEx>();


                FuncionarioBO objFuncionarioBO = new FuncionarioBO();
                IList<MediaMesEstrelaFunc> ListaTotal = new List<MediaMesEstrelaFunc>();
                PrincipalBO objPrincipalBO = new PrincipalBO();
                FilialBO objFilialBO = new FilialBO();


                //lista total da busca de itens da pesquisa
                ListaTotal = objPrincipalBO.BuscaFuncMediaMesEstrela(idFilial, ano, idFuncionario);

                if (ListaTotal == null)
                    return ListaChartEx;

                //lista do tipo int para receber os ids dos funcioanrios
                var filtraFunc = new List<int>();

                //loop para add os ids da lista total na lista nova
                foreach (var item in ListaTotal)
                    filtraFunc.Add(item._IdObjeto);

                //elimina numeros repitidos da própia lista
                filtraFunc = filtraFunc.Distinct().ToList();

                //executa a lista limpa de ids de funcionario um a um
                foreach (var itemIdFunc in filtraFunc)
                {
                    Funcionario objFuncioanrio = new Funcionario();
                    ChartEx objChartEx = new ChartEx();
                    objFuncioanrio = objFuncionarioBO.BuscarFuncinarioID(itemIdFunc);
                    objChartEx.name = "*" + objFuncioanrio._Nome + "*";

                    objChartEx.data = new List<Decimal>();
                    for (int i = 1; i < 13; i++)
                        objChartEx.data.Add(0);

                    foreach (var index in ListaTotal)
                    {//compara o id do item com o id do filtro
                        if (index._IdObjeto == itemIdFunc)
                        {
                            if (Convert.ToInt32(index._Mes) != 0)
                                objChartEx.data[Convert.ToInt32(index._Mes) - 1] = index._Media;
                        }
                    }// fim mesmo funcionario

                    ListaChartEx.Add(objChartEx);
                }// fim da linha do filtro

                return ListaChartEx;
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// Método para buscar um funcioanrio
        /// com a soma dos humores por tipo ex:Bom
        /// </summary>
        /// <param name="IdPrincipal">id da filial, id funcionario</param>
        /// <returns>DataTable</returns>
        public DataTable HumorPorFuncFilialBetween(int idFilial, int idFuncionario, string dtInicial, string dtFinal)
        {
            try
            {
                DataRow dr;
                DataTable dt = new DataTable();
                IList<SomaHumorFunc> ListaTotal = new List<SomaHumorFunc>();
                PrincipalBO objPrincipalBO = new PrincipalBO();
                FilialBO objFilialBO = new FilialBO();
                //lista total da busca de itens da pesquisa
                ListaTotal = objPrincipalBO.BuscaFuncPorFilialHumorBetween(idFilial, dtInicial, dtFinal, idFuncionario);
                //lista do tipo int para receber os ids dos funcioanrios
                //var filtraFunc = new List<int>();
                //loop para add os ids da lista total na lista nova
                //foreach (var item in ListaTotal)
                //    filtraFunc.Add(item._IdObjeto);
                //elimina numeros repitidos da própia lista
                //filtraFunc = filtraFunc.Distinct().ToList();

                if (ListaTotal == null)
                    return dt;

                dt.Columns.Add("_Foto");
                dt.Columns.Add("_NomeFunc");
                dt.Columns.Add("_NumPesquisa");
                dt.Columns.Add("styleExelente");
                dt.Columns.Add("labelPctExcelente");
                dt.Columns.Add("styleBom");
                dt.Columns.Add("labelPctBom");
                dt.Columns.Add("styleRuin");
                dt.Columns.Add("labelPctRuin");
                dt.Columns.Add("styleMuitoRuin");
                dt.Columns.Add("labelPctMuitoRuin");

                //foreach (var item in filtraFunc)
                //{   //recebe o id do funcionario do filtro sem repeticao
                //int idFunc = item;
                dr = dt.NewRow();
                decimal vExcelente = 0, vBom = 0, vRuin = 0, vMuitoRuin = 0, vt = 0;
                string prcExcelente, prcBom, prcRuin, prcMuitoRuin;


                // faz a soma dos itens do mesmo funcionario
                foreach (var index in ListaTotal)
                    vt = vt + index._SumHumor;//soma numero total de humor por funcionario


                foreach (var index in ListaTotal)
                {
                    switch (index._IdHumor)
                    {
                        case 1:
                            vMuitoRuin = index._SumHumor;
                            prcMuitoRuin = (System.Decimal.Round(vMuitoRuin * 100 / vt)).ToString();
                            dr["styleMuitoRuin"] = "width: " + prcMuitoRuin + "%";
                            dr["labelPctMuitoRuin"] = prcMuitoRuin + "%";
                            break;
                        case 2:
                            vRuin = index._SumHumor;
                            prcRuin = (System.Decimal.Round(vRuin * 100 / vt)).ToString();
                            dr["styleRuin"] = "width: " + prcRuin + "%";
                            dr["labelPctRuin"] = prcRuin + "%";
                            break;
                        case 3:
                            vBom = index._SumHumor;
                            prcBom = (System.Decimal.Round(vBom * 100 / vt)).ToString();
                            dr["styleBom"] = "width: " + prcBom + "%";
                            dr["labelPctBom"] = prcBom + "%";
                            break;
                        case 4:
                            vExcelente = index._SumHumor;
                            prcExcelente = (System.Decimal.Round(vExcelente * 100 / vt)).ToString();
                            dr["styleExelente"] = "width: " + prcExcelente + "%";
                            dr["labelPctExcelente"] = prcExcelente + "%";
                            break;
                    }



                }// fim da linha do filtro
                //}
                Funcionario objFuncionario = new Funcionario();
                FuncionarioBO objFuncioanrioBO = new FuncionarioBO();
                objFuncionario = objFuncioanrioBO.BuscarFuncinarioID(idFuncionario);
                dr["_Foto"] = objFuncionario._Foto;
                dr["_NomeFunc"] = objFuncionario._Nome + " (" + objFuncionario._Funcao + ")";
                dr["_NumPesquisa"] = (vt > 1) ? vt.ToString() + " Avaliações!" : vt.ToString() + " Avaliação!";

                dt.Rows.Add(dr);
                return dt;

            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// Método para buscar dados de um funcionario entre datas
        /// determinadas pelo usuario com a média de estrelas por mes    
        /// </summary>
        /// <param name="IdFilial">id da filial, data inicial(dtInicial), data final(dtFinal),
        /// TObeto(Atendente, Caixa), id do funcionario</param>
        /// <returns>IList ChartEx: idFuncionario, mes(1-12), media(ex:2.6)</returns>
        public ChartEx BuscaPorFuncMediaMesEstrela(int idFilial, string dtInicial, string dtFinal, string TObjeto, int idFuncionario)
        {
            try
            {
                //IList<ChartEx> ListaChartEx = new List<ChartEx>();

                FuncionarioBO objFuncionarioBO = new FuncionarioBO();
                IList<MediaMesEstrelaFunc> ListaTotal = new List<MediaMesEstrelaFunc>();
                PrincipalBO objPrincipalBO = new PrincipalBO();
                FilialBO objFilialBO = new FilialBO();
                Funcionario objFuncioanrio = new Funcionario();
                ChartEx objChartEx = new ChartEx();
                //lista total da busca de itens da pesquisa
                ListaTotal = objPrincipalBO.BuscaPorFuncMediaMesEstrela(idFilial, dtInicial, dtFinal, TObjeto, idFuncionario);

                if (ListaTotal != null)
                {

                    objFuncioanrio = objFuncionarioBO.BuscarFuncinarioID(idFuncionario);
                    objChartEx.name = objFuncioanrio._Nome;
                    objChartEx.data = new List<Decimal>();
                    objChartEx.mes = new List<string>();
                    foreach (var index in ListaTotal)
                    {
                        objChartEx.data.Add(index._Media);
                        switch (index._Mes)
                        {
                            case "1":
                                objChartEx.mes.Add("Jan");
                                break;
                            case "2":
                                objChartEx.mes.Add("Fev");
                                break;
                            case "3":
                                objChartEx.mes.Add("Mar");
                                break;
                            case "4":
                                objChartEx.mes.Add("Abr");
                                break;
                            case "5":
                                objChartEx.mes.Add("Mai");
                                break;
                            case "6":
                                objChartEx.mes.Add("Jun");
                                break;
                            case "7":
                                objChartEx.mes.Add("Jul");
                                break;
                            case "8":
                                objChartEx.mes.Add("Ago");
                                break;
                            case "9":
                                objChartEx.mes.Add("Set");
                                break;
                            case "10":
                                objChartEx.mes.Add("Out");
                                break;
                            case "11":
                                objChartEx.mes.Add("Nov");
                                break;
                            case "12":
                                objChartEx.mes.Add("Dez");
                                break;
                        }
                    }
                }
                //ListaChartEx.Add(objChartEx);                

                return objChartEx;
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// Método para tratar informações da busca e soma de indicações por periodo 
        /// de datas inicial e final de um determinado funcionário
        /// </summary>
        /// <returns>objeto como objeto funcionario e valores positivo e negativo </returns>
        public SumIndicaPorFunc BuscaSumIndicaPorFunc(int idFilial, string dtInicial, string dtFinal, int idFuncionario)
        {
            try
            {
                PrincipalBO objPricipalBO = new PrincipalBO();
                FuncionarioBO objFum = new FuncionarioBO();
                SumIndicaPorFunc objSum = new SumIndicaPorFunc();

                objSum = objPricipalBO.BuscaSumIndicaPorFunc(idFilial, dtInicial, dtFinal, idFuncionario);

                if (objSum == null)
                    return new SumIndicaPorFunc();

                objSum.funcionario = objFum.BuscarFuncinarioID(objSum.idFuncionario);
                return objSum;

            }
            catch (Exception)
            {
                throw;
            }
        }

        public string FormatData(string datas)
        {
            DateTime data = Convert.ToDateTime(datas);
            int ano = data.Year;
            int mes = data.Month;
            int dia = data.Day;
            int hora = 23; //data.Hour;
            int mim = 59; //data.Minute;
            string Fdata = "2000-01-01";

            if (mes >= 10 && dia >= 10)
                Fdata = ano + "-" + mes + "-" + dia + " " + hora + ":" + mim;

            if (mes >= 10 && dia < 10)
                Fdata = ano + "-" + mes + "-0" + dia + " " + hora + ":" + mim;

            if (mes < 10 && dia >= 10)
                Fdata = ano + "-0" + mes + "-" + dia + " " + hora + ":" + mim;

            if (mes < 10 && dia < 10)
                Fdata = ano + "-0" + mes + "-0" + dia + " " + hora + ":" + mim;

            return Fdata;
        }

        /// <summary>
        /// Método para tratar informações da busca e soma de indicações por periodo 
        /// de datas inicial e final de relacionados a um determinado funcionário
        /// </summary>
        /// <returns>objeto como objeto funcionario e valores positivo e negativo </returns>
        public IList<SumIndicaPorFunc> BuscaSumIndicaRelacionaPorFunc(int idFilial, string dtInicial, string dtFinal, int idFuncionario)
        {
            try
            {
                IList<SumIndicaPorFunc> lista = new List<SumIndicaPorFunc>();
                IList<SumIndicaPorFunc> listaReturn = new List<SumIndicaPorFunc>();
                PrincipalBO objPricipalBO = new PrincipalBO();
                FuncionarioBO objFum = new FuncionarioBO();                

                lista = objPricipalBO.BuscaSumIndicaRelacionaPorFunc(idFilial, dtInicial, dtFinal, idFuncionario);

                if (lista == null)
                    return listaReturn;

                foreach (var item in lista)
                {
                    SumIndicaPorFunc objSum = new SumIndicaPorFunc();
                    objSum.idFuncionario = item.idFuncionario;
                    objSum.negativo = item.negativo;
                    objSum.positivo = item.positivo;
                    objSum.funcionario = objFum.BuscarFuncinarioID(item.idFuncionario);
                    listaReturn.Add(objSum);
                }
                
                return listaReturn;

            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Método para buscar media mensal de uma filial     
        /// </summary>
        /// <param name="IdFilial">id da filial, ano</param>
        /// <returns>idfilial, mes, sum(positivo), sum(negativo)</returns>
        public ChartExLinear BuscaIndicaFilialMes(int idFilial, string ano)
        {
            try
            {
                IList<MediaIndicaFilialMes> objLista = new List<MediaIndicaFilialMes>();                                
                
                PrincipalBO objPrincipalBO = new PrincipalBO();
                ChartExLinear objChartExLine = new ChartExLinear();

                objLista = objPrincipalBO.BuscaIndicaFilialMes(idFilial, ano);

                if (objLista != null)
                {
                    objChartExLine.dataPos = new List<Decimal>();
                    objChartExLine.dataNeg = new List<Decimal>();
                    for (int i = 1; i < 13; i++)
                    {
                        objChartExLine.dataPos.Add(0);
                        objChartExLine.dataNeg.Add(0);
                    }

                    foreach (var index in objLista)
                    {
                        if (Convert.ToInt32(index._Mes) != 0)
                        {
                            objChartExLine.dataPos[Convert.ToInt32(index._Mes) - 1] = index._Positivo;
                            objChartExLine.dataNeg[Convert.ToInt32(index._Mes) - 1] = index._Negativo;
                        }
                    }
                }
                return objChartExLine;
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// Método para buscar dados de uma filial, com os 4 humor em porcentagem e media de estrelas    
        /// </summary>
        /// <param name="IdFilial">id da filial, ano</param>
        /// <returns>%: pessimo, mau, bom, otimo, estrelas</returns>
        public MediaHumorFilialAno BuscaSumIndicaPorFunc(int idFilial, string ano)
        {
            try
            {
                MediaHumorFilialAno objResult = new MediaHumorFilialAno();
                PrincipalBO objPrincipalBO = new PrincipalBO();
                objResult = objPrincipalBO.BuscaSumIndicaPorFunc(idFilial, ano);
                return objResult;
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// Método para buscar uma lista de filiais 
        /// com a soma das indicacoes positivas e negativas
        /// </summary>
        /// <param name="IdPrincipal">id da matriz</param>
        /// <returns>DataTable</returns>
        public DataTable IndicaçãoPosNegPorcentagem(int idCliente, string ano)
        {
            try
            {
                DataRow dr;
                DataTable dt = new DataTable();
                IList<MediaHumorFilialAno> ListahumorEstrela = new List<MediaHumorFilialAno>();
                IList<SomaIndPosNeg> ListaIndicacao = new List<SomaIndPosNeg>();

                PrincipalBO objPrincipalBO = new PrincipalBO();
                FilialBO objFilialBO = new FilialBO();
                ListaIndicacao = objPrincipalBO.BuscarTodosPorCliente(idCliente, ano);
                ListahumorEstrela = objPrincipalBO.BuscaHumorFilialporCliente(idCliente, ano);

                dt.Columns.Add("styleExelente");
                dt.Columns.Add("labelPctExcelente");
                dt.Columns.Add("styleBom");
                dt.Columns.Add("labelPctBom");
                dt.Columns.Add("styleRuin");
                dt.Columns.Add("labelPctRuin");
                dt.Columns.Add("styleMuitoRuin");
                dt.Columns.Add("labelPctMuitoRuin");

                dt.Columns.Add("labelPctPositivo");
                dt.Columns.Add("stylePctPositivo");
                dt.Columns.Add("labelPctNegativo");
                dt.Columns.Add("stylePctNegativo");
                dt.Columns.Add("lblNomeFilial");
                dt.Columns.Add("styleEstrela");
                dt.Columns.Add("labelPctEstrela");
                dt.Columns.Add("styleEstrelaBarra");
                dt.Columns.Add("idFilial");

                if (ListahumorEstrela == null)
                    return dt;

                foreach (var item in ListahumorEstrela)
                {
                    dr = dt.NewRow();

                    dr["styleMuitoRuin"] = "width: " + item.pessimo + "%";
                    dr["labelPctMuitoRuin"] = item.pessimo + "%";
                    dr["styleRuin"] = "width: " + item.mau + "%";
                    dr["labelPctRuin"] = item.mau + "%";
                    dr["styleBom"] = "width: " + item.bom + "%";
                    dr["labelPctBom"] = item.bom + "%";
                    dr["styleExelente"] = "width: " + item.otimo + "%";
                    dr["labelPctExcelente"] = item.otimo + "%";
                    string var = "width: " + item.estrela.ToString() + "%";
                    dr["styleEstrela"] = var.Replace(",",".");
                    dr["styleEstrelaBarra"] = System.Decimal.Truncate(item.estrela).ToString() + "%";
                    dr["labelPctEstrela"] =  (item.estrela /2 /10).ToString("0.0") + "/Média";
                    dr["idFilial"] = item.idFilial;
                    if (ListaIndicacao == null)
                        return dt;
                    foreach (var sub in ListaIndicacao)
                    {
                        if (sub._Id == item.idFilial)
                        {
                            decimal vt = sub._Positivo + sub._Negativo;
                            decimal pos = sub._Positivo;
                            decimal neg = sub._Negativo;
                            string prcPos = (System.Decimal.Round(pos * 100 / vt)).ToString();
                            string prcNeg = (System.Decimal.Round(neg * 100 / vt)).ToString();

                            Filial objFilial = new Filial(ObjCliente);
                            objFilial = objFilialBO.BuscarPeloID(item.idFilial);

                            dr["lblNomeFilial"] = objFilial._NomeFantasia;
                            dr["labelPctPositivo"] = prcPos + "%";
                            dr["stylePctPositivo"] = "width: " + prcPos + "%";
                            dr["labelPctNegativo"] = prcNeg + "%";
                            dr["stylePctNegativo"] = "width: " + prcNeg + "%";
                            dr["lblNomeFilial"] = objFilial._NomeFantasia;
                            
                        }
                    }
                    
                    dt.Rows.Add(dr);
                }                
                return dt;

            }
            catch (Exception EX)
            {
                throw;
            }
        }
    }
}
