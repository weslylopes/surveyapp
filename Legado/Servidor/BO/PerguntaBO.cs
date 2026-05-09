using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Servidor.MODEL;
using Servidor.DAO;

namespace Servidor.BO
{
    public class PerguntaBO
    {
        PerguntaDAO objPerguntaDAO = new PerguntaDAO();  
        Filial ObjFilial;

        /// <summary>
        /// Método usado para buscar uma lista de funcionários
        /// </summary>
        /// <returns>retorna um objeto do tipo lista com todos os funcionários</returns>
        public IList<Pergunta> TodosPerguntaFilial(Filial objFilial)
        {
            try
            {
                IList<Pergunta> listaPergunta = objPerguntaDAO.BuscarTodosFilial(objFilial);
                return listaPergunta;
            }
            catch (Exception)
            {

                throw;
            }

        }
               

        /// <summary>
        /// Método utilizado para gravar ou alterar o funcioanrio
        /// </summary>
        /// <param name="objPergunta">Parámetro do tipo objeto Funcionário</param>
        /// <returns>retorna um inteiro para informar o id atribuidono banco</returns>
        public void Gravar(Pergunta objPergunta)
        {
            try
            {

                if (String.IsNullOrEmpty(objPergunta._Descricao))
                    throw new Exception("CAMPO: DESCRIÇÃO, NÃO PODE SER VAZIO!");
                
                if (objPergunta != null)//verifica se o objeto e nulo
                {                    
                    if (objPergunta._IdPergunta != 0)//vrifica se o funcionario tem id
                        objPerguntaDAO.Alterar(objPergunta); //altera o funcioanrio pelo id
                    
                    else
                        objPerguntaDAO.Gravar(objPergunta);// grava novo funcioanrio                   
                }
            }
            catch (Exception erro)
            {
                throw new Exception(erro.Message);
            }

        }

        /// <summary>
        /// Método utilizado para deletar um registro de funcionário
        /// </summary>
        /// <param name="id">parámetro do tipo int com o valor do id do funcionário</param>
        public void Apagar(int id)
        {
            try
            {
                objPerguntaDAO.Excluir(id);
            }
            catch (Exception)
            {
                throw new Exception("NÃO FOI POSSIVEL EXCLUIR A PERGUNTA! ERRO: FOREKAY");
            }
        }

        /// <summary>
        /// Método para buscar nome do funcionário pelo
        /// </summary>
        /// <param name="id">identificador único do funcionario</param>
        /// <returns>Retona um objeto do tipo funcionário</returns>
        public Pergunta BuscarPerguntaID(int id)
        {
            try
            {
                Pergunta objPergunta = new Pergunta();
                objPergunta = objPerguntaDAO.BuscarPeloID(id);
                return objPergunta;
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
