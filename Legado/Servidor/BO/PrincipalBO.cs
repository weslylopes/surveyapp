using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Servidor.DAO;
using Servidor.MODEL;

namespace Servidor.BO
{
    public class PrincipalBO
    {
        PrincipalDAO objPrincipalDAO = new PrincipalDAO();
        DateTime dta;
        public void GravarLista(IList<Principal> objListaPrincipal, string indicacao)
        {
            try
            {
                DateTime DataAtual = DateTime.Now;
                foreach (var principal in objListaPrincipal)
                {
                    string stringDtMat = principal._Data.ToString();
                    principal._Indicacao = indicacao;// atribui valos da indicacao para todos os objetos
                    principal._Data = DataAtual;//atribui a data para todos os objetos

                    if (String.IsNullOrEmpty(principal._Objeto))
                        throw new Exception("Erro ao atribuir informação no objeto: Objeto de pesquisa!");
                    else if (String.IsNullOrEmpty(principal._TipoPesquisa))
                        throw new Exception("Erro ao atribuir informação no objeto:Tipo de pergunta!");
                    else if (!DateTime.TryParse(stringDtMat, out dta))
                        throw new Exception("Erro ao atribuir informação no objeto: Data!");
                    //else if (String.IsNullOrEmpty(principal._Nota))
                    //    throw new Exception("Erro ao atribuir informação no objeto: Nota!");

                    if (principal._IdCliente == 0)
                        throw new Exception("Erro ao atribuir informação no objeto: Id Cliente!");
                    if (principal._IdFilial == 0)
                        throw new Exception("Erro ao atribuir informação no objeto: Id Filial!");
                    if (principal._IdCliente == 0)
                        throw new Exception("Erro ao atribuir informação no objeto: Id Objeto!");

                    objPrincipalDAO.GravarPrincipal(principal);
                }
            }
            catch (Exception)
            {

                throw;
            }

        }

        public IList<SomaIndPosNeg> BuscarTodosPorCliente(int idCliente, string ano)
        {
            IList<SomaIndPosNeg> Lista = new List<SomaIndPosNeg>();
            Lista = objPrincipalDAO.BuscarTodosFilialPorCliente(idCliente, ano);
            return Lista;
        }

        /// <summary>
        /// Método para buscar uma lista de funcionarios
        /// com a soma de humor por tipo de humor ex:Bom
        /// somente do tipo Atemdente ou Caixa ou os dois
        /// </summary>
        /// <param name="IdPrincipal">id da matriz, ano vigente, objeto(atendente, caixa, todos)</param>
        /// <returns>idFilial, sum(negativo), sum(positivo)</returns>
        public IList<SomaHumorFunc> BuscaFuncPorFilialHumor(int idFilial, string ano, string objeto)
        {
            try
            {
                IList<SomaHumorFunc> Lista = new List<SomaHumorFunc>();
                Lista = objPrincipalDAO.BuscaFuncPorFilialHumor(idFilial, ano, objeto);
                return Lista;
            }
            catch (Exception)
            {

                throw;
            }

        }

        /// <summary>
        /// Método para buscar uma lista de funcionarios
        /// com a média de estrelas por mes    
        /// </summary>
        /// <param name="IdFilial">id da filial, ano(2015), TObeto(Atendente, Caixa)</param>
        /// <returns>idFuncionario, mes(1-12), media(ex:2.6)</returns>
        public IList<MediaMesEstrelaFunc> BuscaFuncMediaMesEstrela(int idFilial, string ano, string TObjeto)
        {
            try
            {
                IList<MediaMesEstrelaFunc> listaResult = new List<MediaMesEstrelaFunc>();
                PrincipalDAO objPrincipalDAO = new PrincipalDAO();
                listaResult = objPrincipalDAO.BuscaFuncPorMediaMesEstrela(idFilial, ano, TObjeto);

                return listaResult;
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// Método para buscar uma lista de funcionarios
        /// com a média de estrelas por mes    
        /// </summary>
        /// <param name="IdFilial">id da filial, ano(2015), idFuncioanrio</param>
        /// <returns>idFuncionario, mes(1-12), media(ex:2.6)</returns>
        public IList<MediaMesEstrelaFunc> BuscaFuncMediaMesEstrela(int idFilial, string ano, int idFincionario)
        {
            try
            {
                IList<MediaMesEstrelaFunc> listaResult = new List<MediaMesEstrelaFunc>();
                PrincipalDAO objPrincipalDAO = new PrincipalDAO();
                listaResult = objPrincipalDAO.BuscaFuncPorMediaMesEstrela(idFilial, ano, idFincionario);

                return listaResult;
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
        /// <returns>idFuncionario, mes(1-12), media(ex:2.6)</returns>
        public IList<MediaMesEstrelaFunc> BuscaPorFuncMediaMesEstrela(int idFilial, string dtInicial, string dtFinal, string TObjeto, int idFuncionario)
        {
            try
            {
                IList<MediaMesEstrelaFunc> listaResult = new List<MediaMesEstrelaFunc>();
                PrincipalDAO objPrincipalDAO = new PrincipalDAO();
                listaResult = objPrincipalDAO.BuscaPorFuncMediaMesEstrela(idFilial, dtInicial, dtFinal, TObjeto, idFuncionario);

                return listaResult;
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// Método para buscar dados de um funcionario entre datas
        /// determinadas pelo usuario com a soma das indicações por mes    
        /// </summary>
        /// <param name="IdFilial">id da filial, data inicial(dtInicial), data final(dtFinal),
        ///  id do funcionario</param>
        /// <returns>idFuncionario, sum(positivo), sum(negativo)</returns>
        public SumIndicaPorFunc BuscaSumIndicaPorFunc(int idFilial, string dtInicial, string dtFinal, int idFuncionario)
        {
            try
            {
                SumIndicaPorFunc objResult = new SumIndicaPorFunc();
                PrincipalDAO objPrincipalDAO = new PrincipalDAO();
                objResult = objPrincipalDAO.BuscaSumIndicaPorFunc(idFilial, dtInicial, dtFinal, idFuncionario);

                return objResult;
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// Busca Lista de dados de humor de um funcioanrio e entre datas definidas pelo usuario,
        /// sendo soma de cada tipo de humor 
        /// </summary>
        /// <param name="idFilial"></param>
        /// <param name="dtInicial"></param>
        /// <param name="dtFinal"></param>
        /// <returns></returns>
        public IList<SomaHumorFunc> BuscaFuncPorFilialHumorBetween(int idFilial, string dtInicial, string dtFinal, int idFuncionario)
        {
            IList<SomaHumorFunc> Lista = new List<SomaHumorFunc>();
            Lista = objPrincipalDAO.BuscaFuncPorFilialHumorBetween(idFilial, dtInicial, dtFinal, idFuncionario);
            return Lista;
        }

        /// <summary>
        /// Método para buscar dados de um funcionario relacioandos na pesquisa entre datas
        /// determinadas pelo usuario com a soma das indicações por mes    
        /// </summary>
        /// <param name="IdFilial">id da filial, data inicial(dtInicial), data final(dtFinal),
        ///  id do funcionario</param>
        /// <returns>idFuncionario, sum(positivo), sum(negativo)</returns>
        public IList<SumIndicaPorFunc> BuscaSumIndicaRelacionaPorFunc(int idFilial, string dtInicial, string dtFinal, int idFuncionario)
        {
            try
            {
                IList<SumIndicaPorFunc> Lista = new List<SumIndicaPorFunc>();
                SumIndicaPorFunc objResult = new SumIndicaPorFunc();
                PrincipalDAO objPrincipalDAO = new PrincipalDAO();
                Lista = objPrincipalDAO.BuscaSumIndicaRelacionaPorFunc(idFilial, dtInicial, dtFinal, idFuncionario);

                return Lista;
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// Método para buscar dados de um funcionario 
        ///  com a média de estrelas   
        /// </summary>
        /// <param name="IdFilial">id da filial, id do funcionario</param>
        /// <returns>MediaEstrelas</returns>
        public string BuscaMediaEstrelaFunc(int idFilial, int idFuncionario)
        {
            try
            {
                PrincipalDAO objPrincipalDAO = new PrincipalDAO();
                string MediaEstrelas = objPrincipalDAO.BuscaMediaEstrelaFunc(idFilial, idFuncionario);

                return MediaEstrelas;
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
        public IList<MediaIndicaFilialMes> BuscaIndicaFilialMes(int idFilial, string ano)
        {
            try
            {
                IList<MediaIndicaFilialMes> objResult = new List<MediaIndicaFilialMes>();
                PrincipalDAO objPrincipalDAO = new PrincipalDAO();
                objResult = objPrincipalDAO.BuscaIndicaFilialMes(idFilial, ano);

                return objResult;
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
                PrincipalDAO objPrincipalDAO = new PrincipalDAO();
                objResult = objPrincipalDAO.BuscaSumIndicaPorFunc(idFilial, ano);
                return objResult;
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// Método para buscar dados das filiais por cliente, com os 4 humor em porcentagem e media de estrelas    
        /// </summary>
        /// <param name="IdFilial">id da filial, ano</param>
        /// <returns>%: pessimo, mau, bom, otimo, estrelas</returns>
        public IList<MediaHumorFilialAno> BuscaHumorFilialporCliente(int idMatriz, string ano)
        {
            try 
	        {
                IList<MediaHumorFilialAno> objResult = new List<MediaHumorFilialAno>();
                PrincipalDAO objPrincipalDAO = new PrincipalDAO();
                objResult = objPrincipalDAO.BuscaHumorFilialporCliente(idMatriz, ano);
                return objResult;
	        }
            catch (Exception)
	        {
		
		        throw;
	        }
        }
    }
}

