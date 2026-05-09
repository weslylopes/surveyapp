using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Servidor.MODEL;
using Servidor.DAO;
using System.Data;

namespace Servidor.BO
{
    public class OrdemBO
    {
        Cliente Objcliente = null;
        OrdemDAO objOrdemDAO = new OrdemDAO();
        IList<Ordem> ListaOrdem = new List<Ordem>();
        /// <summary>
        /// Método para montar uma tabela de dados de diferentes classes
        /// para disponibilizar todas as agendas das unidades de saúde,
        /// passando como parametro o identificador único da unidade de saúde.
        /// </summary>
        /// <param name="idFilial">recebe o id da unidade de saúde como parámetro</param>
        /// <returns>retorna uma tabela de dados para montar o gridview de agendas</returns>
        public DataTable TableGridOrdem(int IdFilial)
        {
            try
            {
                DataRow dr;
                DataTable dt = new DataTable();
                //Agenda objAgenda = new Agenda();
                OrdemDAO objOrdemDAO = new OrdemDAO();
                IList<Ordem> ListaOrdem = new List<Ordem>();

                dt.Columns.Add("IdOrdem");
                dt.Columns.Add("Ordem");
                dt.Columns.Add("Definição");
                dt.Columns.Add("Texto");
                dt.Columns.Add("Objeto");
                dt.Columns.Add("Tipo da Pesquisa");

                ListaOrdem = objOrdemDAO.BuscarTodosFilial(IdFilial);
                
                if (ListaOrdem != null)
                {
                    foreach (var ordem in ListaOrdem)
                    {
                        dr = dt.NewRow();
                        dr["IdOrdem"] = ordem._IdOrdem;
                        dr["Ordem"] = ordem._Sequencia;
                        dr["Definição"] = ordem._Definicao;
                        dr["Texto"] = ordem._Pergunta._Descricao;
                        dr["Objeto"] = ordem._Objeto;
                        dr["Tipo da Pesquisa"] = ordem._TipoAvalia;
                        dt.Rows.Add(dr);
                    }
                }
                else dt = null;
                return dt;
            }
            catch (Exception)
            {

                throw;
            }

        }

        public void Gravar(Ordem objOrdem)
        {
            try
            {
                //if (String.IsNullOrEmpty(objOrdem._Definicao))
                //    throw new Exception("CAMPO: DEFINIÇÃO, NÃO PODE SER VAZIO!");
                //if (objOrdem._IdPergunta != 0)
                //    throw new Exception("CAMPO: TEXTO, NÃO PODE SER VAZIO!");

                if (objOrdem != null)//verifica se o objeto e nulo
                {
                    if (objOrdem._IdOrdem != 0)//vrifica se o funcionario tem id
                        objOrdemDAO.Alterar(objOrdem); //altera o funcioanrio pelo id

                    else
                        objOrdemDAO.Gravar(objOrdem);// grava novo funcioanrio                   
                }  
            }
            catch (Exception erro)
            {
                throw new Exception(erro.Message);
            }
        }

        public void Apagar(int id)
        {
            try
            {
                objOrdemDAO.Apagar(id);
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public Ordem BuscarOrdemID(int id)
        {
            try
            {
                Ordem objOrdem = new Ordem();
                objOrdem = objOrdemDAO.BuscarPeloID(id);
                return objOrdem;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<Ordem> BuscarTodosFilial(int IdFilial)
        {
            try
            {
                Filial objFilial = new Filial(Objcliente);
                objFilial._IdFilial = IdFilial;
                PerguntaBO objperguntaBO = new PerguntaBO();
                IList<Pergunta> ListaPergunta = new List<Pergunta>();
                ListaPergunta = objperguntaBO.TodosPerguntaFilial(objFilial);

                ListaOrdem = objOrdemDAO.BuscarTodosFilialSemPergunta(IdFilial);

                foreach (var Vordem in ListaOrdem)
                {
                    foreach (var Vpergunta in ListaPergunta)
                    {
                        if (Vordem._IdPergunta == Vpergunta._IdPergunta)
                            Vordem._Pergunta = Vpergunta;
                    }
                }

                return ListaOrdem;
            }
            catch (Exception)
            {
                
                throw;
            }
        }
    }
}
