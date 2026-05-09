using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Servidor.MODEL;
using Servidor.DAO;

namespace Servidor.BO
{
    public class FuncaoBO
    {
        FuncaoDAO objFuncaoDAO = new FuncaoDAO();
        Filial ObjFilial;

        /// <summary>
        /// Método usado para buscar todas as funcoes por filial 
        /// </summary>
        /// <returns>retorna um objeto do tipo lista com todos as funcoes</returns>
        public IList<Funcao> TodosFuncaoFilial(int idFilial)
        {
            try
            {
                IList<Funcao> listaFuncao = objFuncaoDAO.BuscarTodosFilial(idFilial);
                return listaFuncao;
            }
            catch (Exception erro)
            {

                throw;
            }

        }

        /// <summary>
        /// Método usado para buscar todas as funcoes por filial ativos
        /// </summary>
        /// <returns>retorna um objeto do tipo lista com todos as funcoes</returns>
        public IList<Funcao> TodosFuncaoFilial(Funcao objFuncao)
        {
            try
            {
                IList<Funcao> listaFuncao = objFuncaoDAO.BuscarTodosFilialAtivo(objFuncao);
                return listaFuncao;
            }
            catch (Exception)
            {

                throw;
            }

        }

        /// <summary>
        /// Método utilizado para gravar ou alterar uma funcao
        /// </summary>
        /// <param name="objFuncao">Parámetro do tipo objeto funcao</param>
        public void Gravar(Funcao objFuncao)
        {
            try
            {

                if (String.IsNullOrEmpty(objFuncao._Nome))
                    throw new Exception("CAMPO: FUNÇÃO, NÃO PODE SER VAZIO!");

                if (objFuncao != null)//verifica se o objeto e nulo
                {
                    if (objFuncao._IdFuncao != 0)//vrifica se o FUNCAO tem id
                        objFuncaoDAO.Alterar(objFuncao); //altera o FUNCAO pelo id

                    else
                        objFuncaoDAO.Gravar(objFuncao);// grava novo funcioanrio                   
                }
            }
            catch (Exception erro)
            {
                throw new Exception(erro.Message);
            }

        }

        /// <summary>
        /// Método utilizado para atualizar inativo = true de funcao
        /// </summary>
        /// <param name="id">parámetro do tipo int com o valor do id do funcionário</param>
        public void Apagar(int id)
        {
            try
            {
                objFuncaoDAO.Excluir(id);
            }
            catch (Exception)
            {
                throw new Exception("NÃO FOI POSSIVEL EXCLUIR A FUNÇÃO! ERRO: FOREKAY");
            }
        }

        /// <summary>
        /// Método para buscar funcao pelo id
        /// </summary>
        /// <param name="id">identificador único de funcao</param>
        /// <returns>Retona um objeto do tipo funcao</returns>
        public Funcao BuscarFuncaoID(int id)
        {
            try
            {
                Funcao objFuncao = new Funcao();
                objFuncao = objFuncaoDAO.BuscarPeloID(id);
                return objFuncao;
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
