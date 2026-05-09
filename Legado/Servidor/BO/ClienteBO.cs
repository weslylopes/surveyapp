using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Servidor.DAO;
using Servidor.MODEL;

namespace Servidor.BO
{
    public class ClienteBO
    {
        IList<Cliente> ListaCliente = new List<Cliente>();
        ClienteDAO objClienteDAO = new ClienteDAO();
        string  stringDtMat, CasaNum;
        int inteiro;
        DateTime datateste;

        /// <summary>
        /// Método que grava um paciente
        /// </summary>
        /// <param name="objCliente">recebe um objeto do tipo paciente</param>
        public void Gravar(Cliente objCliente)
        {
            try
            {
                stringDtMat = objCliente._DataCadastro.ToString();
                CasaNum = objCliente._Numero.ToString();
                if (String.IsNullOrEmpty(objCliente._NomeFantasia))
                    throw new Exception("CAMPO: Nome Fantasia, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objCliente._RazaoSocial))
                    throw new Exception("CAMPO: Razao Social, NÃO PODE SER VAZIO!");
                else if (!DateTime.TryParse(stringDtMat, out datateste))
                    throw new Exception("CAMPO: DATA DE MATRÍCULA É INVÁLIDO!");
                else if (String.IsNullOrEmpty(objCliente._RamoAtividade))
                    throw new Exception("CAMPO: Ramo de Atividade, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objCliente._RG))
                    throw new Exception("CAMPO: RG, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objCliente._Cpf_Cnpj))
                    throw new Exception("CAMPO: Cpf/Cnpj, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objCliente._Endereco))
                    throw new Exception("CAMPO: ENDEREÇO, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objCliente._Estado))
                    throw new Exception("CAMPO: ESTADO, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objCliente._Cidade))
                    throw new Exception("CAMPO: CIDADE, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objCliente._Bairro))
                    throw new Exception("CAMPO: BAIRRO, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objCliente._Login))
                    throw new Exception("CAMPO: lOGIN, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objCliente._IpServidor))
                    throw new Exception("CAMPO: Ip Servidor, NÃO PODE SER VAZIO!");
                //else if (String.IsNullOrEmpty(objCliente._Porta))
                //    throw new Exception("CAMPO: Porta, NÃO PODE SER VAZIO!");

                MLogin objLogin = new MLogin();
                MLoginBO objLoginBO = new MLoginBO();

                if (objCliente != null)
                {
                    if (objCliente._IdCliente != 0)
                    {
                        objLogin._IdCliente = objCliente._IdCliente;
                        objLogin._LoginNome = objCliente._Login;
                        objLogin._Senha = objCliente._Senha;
                        objLogin._TipoAcesso = "MATRIZ";
                        objLoginBO.GravarLogin(objLogin, "ALTERAR");

                        objClienteDAO.Alterar(objCliente);
                    }
                    else
                    {
                        if (String.IsNullOrEmpty(objCliente._Senha))
                            throw new Exception("CAMPO: SENHA, NÃO PODE SER VAZIO!");

                        objLogin._LoginNome = objCliente._Login;
                        objLogin._Senha = objCliente._Senha;
                        objLogin._TipoAcesso = "MATRIZ";
                        objLogin._IdCliente = objClienteDAO.Gravar(objCliente);
                        objLoginBO.GravarLogin(objLogin, "GRAVAR");

                    }

                }
            }
            catch (Exception erro)
            {
                throw new Exception(erro.Message);
            }


        }

        /// <summary>
        /// Método que busca objeto paciente por id
        /// </summary>
        /// <param name="IdCliente">identificador único do paciente</param>
        /// <returns>retorna um objeto do tipo paciente</returns>
        public Cliente BuscarPeloID(int IdCliente)
        {
            try
            {
                Cliente objCliente = new Cliente();
                objCliente = objClienteDAO.BuscarPeloID(IdCliente);
                return objCliente;
            }
            catch (Exception)
            {

                throw;
            }

        }

        /// <summary>
        /// Método que busca uma lista de pacientes
        /// </summary>
        /// <returns>retorna uma lista do tipo paciente</returns>
        public IList<Cliente> BuscarTodos()
        {
            try
            {                
                ListaCliente = objClienteDAO.BuscarTodos();
                return ListaCliente;
            }
            catch (Exception)
            {

                throw;
            }

        }
    }
}
