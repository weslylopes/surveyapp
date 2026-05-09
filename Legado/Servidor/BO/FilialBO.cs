using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Servidor.MODEL;
using Servidor.DAO;

namespace Servidor.BO
{
    public class FilialBO
    {
        IList<Filial> ListaFilial = new List<Filial>();
        FilialDAO objFilialDAO = new FilialDAO();
        string stringDtMat, CasaNum;
        int inteiro;
        DateTime datateste;
        Cliente ObjCliente;
        
        /// <summary>
        /// Método que grava um paciente
        /// </summary>
        /// <param name="objFilial">recebe um objeto do tipo paciente</param>
        public void Gravar(Filial objFilial)
        {
            try
            {
                stringDtMat = objFilial._DataCadastro.ToString();
                CasaNum = objFilial._Numero.ToString();
                if (String.IsNullOrEmpty(objFilial._NomeFantasia))
                    throw new Exception("CAMPO: Nome Fantasia, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objFilial._RazaoSocial))
                    throw new Exception("CAMPO: Razao Social, NÃO PODE SER VAZIO!");
                else if (!DateTime.TryParse(stringDtMat, out datateste))
                    throw new Exception("CAMPO: DATA DE MATRÍCULA É INVÁLIDO!");
                else if (String.IsNullOrEmpty(objFilial._RamoAtividade))
                    throw new Exception("CAMPO: Ramo de Atividade, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objFilial._RG))
                    throw new Exception("CAMPO: RG, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objFilial._Cpf_Cnpj))
                    throw new Exception("CAMPO: Cpf/Cnpj, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objFilial._Endereco))
                    throw new Exception("CAMPO: ENDEREÇO, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objFilial._Estado))
                    throw new Exception("CAMPO: ESTADO, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objFilial._Cidade))
                    throw new Exception("CAMPO: CIDADE, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objFilial._Bairro))
                    throw new Exception("CAMPO: BAIRRO, NÃO PODE SER VAZIO!");
                else if (String.IsNullOrEmpty(objFilial._Login))
                    throw new Exception("CAMPO: lOGIN, NÃO PODE SER VAZIO!");
                

                MLogin objLogin = new MLogin();
                MLoginBO objLoginBO = new MLoginBO();
                 
                if (objFilial != null)
                {
                    if (objFilial._IdFilial != 0)
                    {
                        objLogin._IdFilial = objFilial._IdFilial;
                        objLogin._IdCliente = objFilial._Cliente._IdCliente;
                        objLogin._LoginNome = objFilial._Login;
                        objLogin._Senha = objFilial._Senha;
                        objLogin._TipoAcesso = "FILIAL";
                        objLoginBO.GravarLogin(objLogin, "ALTERAR");
                            
                        objFilialDAO.Alterar(objFilial); //altera o funcioanrio pelo id                            
                    }
                    else
                    {
                        if (String.IsNullOrEmpty(objFilial._Senha))
                            throw new Exception("CAMPO: SENHA, NÃO PODE SER VAZIO!");

                        objLogin._LoginNome = objFilial._Login;
                        objLogin._Senha = objFilial._Senha;
                        objLogin._TipoAcesso = "FILIAL";
                        objLogin._IdCliente = objFilial._Cliente._IdCliente;
                        objLogin._IdFilial = objFilialDAO.Gravar(objFilial);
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
        /// inclui informacoes de ativacao do qrcode para mobile
        /// </summary>
        /// <param name="objFilial"></param>
        public void UpdateQrCode(Filial objFilial)
        {
            if (String.IsNullOrEmpty(objFilial._Fonte))
                throw new Exception("CAMPO: Fonte, NÃO PODE SER VAZIO!");
                        
            objFilialDAO.AlterarQrCode(objFilial); //altera o funcioanrio pelo id  
        }



        /// <summary>
        /// Método que busca objeto paciente por id
        /// </summary>
        /// <param name="IdFilial">identificador único do paciente</param>
        /// <returns>retorna um objeto do tipo paciente</returns>
        public Filial BuscarPeloID(int IdFilial)
        {
            try
            {
                Filial objFilial = new Filial(ObjCliente);
                objFilial = objFilialDAO.BuscarPeloID(IdFilial);
                return objFilial;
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
        public IList<Filial> BuscarTodos()
        {
            try
            {
                ListaFilial = objFilialDAO.BuscarTodos();
                return ListaFilial;
            }
            catch (Exception)
            {

                throw;
            }

        }

        public IList<Filial> BuscarTodosIdCliente(int idCliente)
        {
            try
            {
                ListaFilial = objFilialDAO.BuscarTodosIdCLiente(idCliente);
                return ListaFilial;
            }
            catch (Exception)
            {

                throw;
            }

        }

        

        
    }
}
