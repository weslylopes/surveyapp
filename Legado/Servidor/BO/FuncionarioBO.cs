using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Servidor.DAO;
using Servidor.MODEL;

namespace Servidor.BO
{
    public class FuncionarioBO
    {
        FuncionarioDAO objFuncionarioDAO = new FuncionarioDAO();
        string stringDtNasc, stringDtMat, CasaNum;
        int inteiro;
        DateTime datateste;
        Filial ObjFilial;

        /// <summary>
        /// Método usado para buscar uma lista de funcionários
        /// </summary>
        /// <returns>retorna um objeto do tipo lista com todos os funcionários</returns>
        public IList<Funcionario> TodosFuncionariosFilial(int idFilial)
        {
            try
            {
                IList<Funcionario> listaProfissionais = objFuncionarioDAO.BuscarTodosFilial(idFilial);
                return listaProfissionais;
            }
            catch (Exception)
            {

                throw;
            }

        }

        /// <summary>
        /// Método usado para buscar uma lista de funcionários por filial e turno
        /// </summary>
        /// <returns>retorna um objeto do tipo lista com todos os funcionários</returns>
        public IList<Funcionario> TodosFuncionariosFilialHora(int idFilial)
        {
            try
            {
                string Hora = DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() ;
                
                IList<Funcionario> listaProfissionais = objFuncionarioDAO.BuscarTodosFilialHora(idFilial, Hora);
                return listaProfissionais;
            }
            catch (Exception)
            {

                throw;
            }

        }

        /// <summary>
        /// Método usado para buscar uma lista de funcionários pelo nome
        /// </summary>
        /// <param name="nome">parámetro do tipo string para informar o nome para busca</param>
        /// <returns>Retorna uma lista de furncionarios</returns>
        public IList<Funcionario> TodosFuncionarios(Filial objFilial, string nome)
        {
            try
            {
                IList<Funcionario> listaProfissionais = objFuncionarioDAO.TodosFuncionarioNome(objFilial,nome);
                return listaProfissionais;
            }
            catch (Exception)
            {

                throw;
            }

        }

        /// <summary>
        /// Método utilizado para gravar ou alterar o funcioanrio
        /// </summary>
        /// <param name="objFuncionario">Parámetro do tipo objeto Funcionário</param>
        /// <returns>retorna um inteiro para informar o id atribuidono banco</returns>
        public void Gravar(Funcionario objFuncionario)
        {
            try
            {
                stringDtNasc = objFuncionario._DataNascimento.ToString();

                if (String.IsNullOrEmpty(objFuncionario._Nome))
                    throw new Exception("CAMPO: NOME, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objFuncionario._RG))
                    throw new Exception("CAMPO: RG, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objFuncionario._Sobrenome))
                    throw new Exception("CAMPO: SOBRENOME, NÃO PODE SER VAZIO!");
                else if (!DateTime.TryParse(stringDtNasc, out datateste))
                    throw new Exception("CAMPO: DATA DE NASCIMENTO, INVÁLIDO!");
                else if (String.IsNullOrEmpty(objFuncionario._Cpf))
                    throw new Exception("CAMPO: CPF, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objFuncionario._Endereco))
                    throw new Exception("CAMPO: ENDEREÇO, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objFuncionario._Bairro))
                    throw new Exception("CAMPO: BAIRRO, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objFuncionario._Cidade))
                    throw new Exception("CAMPO: CIDADE, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objFuncionario._Estado))
                    throw new Exception("CAMPO: ESTADO, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objFuncionario._Foto))
                   throw new Exception("CAMPO: FOTO, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objFuncionario._Profissao))
                    throw new Exception("CAMPO: PROFISSÃO, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objFuncionario._Funcao))
                    throw new Exception("CAMPO: Função, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objFuncionario._HoraEntrada))
                    throw new Exception("CAMPO: HORA DE ENTRADA, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objFuncionario._HoraSaida))
                    throw new Exception("CAMPO: HORA DE SAIDA, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objFuncionario._Status))
                    throw new Exception("CAMPO: Status, NÃO PODE SER VAZIO!");

                TratarFotos objTr = new TratarFotos();
                //busca a imagem do funcionario que será salva 
                System.Drawing.Image fullImg = System.Drawing.Image.FromFile(objFuncionario._Imgtext);
                //convert para a imagem para Base64 e a extencao para png.
                objFuncionario._Imgtext = objTr.ImageToBase64(fullImg, System.Drawing.Imaging.ImageFormat.Png);

                if (objFuncionario != null)//verifica se o objeto e nulo
                {
                    FuncionarioDAO objFuncionarioDAO = new FuncionarioDAO();
                    if (objFuncionario._IdFuncionario != 0)//vrifica se o funcionario tem id
                    {
                        //if (objFuncionario._Senha != "")//verifica se a senha esta vazia
                            //objFuncionarioDAO.Alterar(objFuncionario); //altera o funcioanrio pelo id                           
                        //else
                        //{
                            //objFuncionario._Senha = objFuncionarioDAO.BuscarSenha(objFuncionario._IdFuncionario);//se a senha é vazia ele busca a atual
                            objFuncionarioDAO.Alterar(objFuncionario); //altera o funcioanrio pelo id
                        //}
                    }
                    else
                    {
                        //if (String.IsNullOrEmpty(objFuncionario._Senha))//se funcionario nao tem id valida a senha vazia
                        //    throw new Exception("CAMPO: SENHA, NÃO PODE SER VAZIO!");
                        objFuncionarioDAO.Gravar(objFuncionario);// grava novo funcioanrio                     
                    }
                }                
            }
            catch (Exception )
            {
                throw ;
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
                objFuncionarioDAO.Excluir(id);
            }
            catch (Exception)
            {
                throw new Exception("NÃO FOI POSSIVEL EXCLUIR O FUNCIONÁRIO! ERRO: FOREKAY");
            }
        }        

        /// <summary>
        /// Método para buscar nome do funcionário pelo
        /// </summary>
        /// <param name="id">identificador único do funcionario</param>
        /// <returns>Retona um objeto do tipo funcionário</returns>
        public Funcionario BuscarFuncinarioID(int id)
        {
            try
            {
                Funcionario objFuncionario = new Funcionario();
                objFuncionario = objFuncionarioDAO.BuscarPeloID(id);
                return objFuncionario;
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
