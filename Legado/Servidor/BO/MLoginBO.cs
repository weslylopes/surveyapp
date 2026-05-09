using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Servidor.MODEL;
using Servidor.DAO;

namespace Servidor.BO
{
    public class MLoginBO
    {
        MLoginDAO objLoginDAO = new MLoginDAO();

        public MLogin Login(string login, string senha)
        {
            MLogin objLogin = new MLogin();
            objLogin = objLoginDAO.Login(login, senha);
            return objLogin;
        }

        public void GravarLogin(MLogin objLogin, string crud)
        {
            try
            {
                MLoginDAO objLoginDAO = new MLoginDAO();
                if (objLogin != null)
                {
                    if (crud == "ALTERAR")
                    {   
                        //busca idLogin pelo tipoAcesso e idFilialCliente
                        int idLogin = objLoginDAO.FilialClienteVerificar(objLogin);

                        if (idLogin != 0)
                        {   // verifica se existe nome igual
                            MLogin objLoginNome = objLoginDAO.LoginVerificarDuplicidade(objLogin._LoginNome);
                            //se null ....nao tem nome igual
                            if (objLoginNome == null)
                            {
                                objLogin._IdLogin = idLogin;
                                if (String.IsNullOrEmpty(objLogin._Senha))
                                    objLogin._Senha = objLoginDAO.BuscarSenha(idLogin);    
                                objLoginDAO.Alterar(objLogin);
                            }
                            else
                            {//tem nome igual mas o id é o mesmo da filial
                                if (objLogin._IdFilial == objLoginNome._IdFilial)
                                {
                                    if (String.IsNullOrEmpty(objLogin._Senha))
                                        objLogin._Senha = objLoginDAO.BuscarSenha(idLogin);
                                    
                                    objLogin._IdLogin = idLogin;
                                    objLoginDAO.Alterar(objLogin);
                                }
                                else
                                    throw new Exception("ESTE NOME DE USUÁRIO JÁ EXISTE!");
                            }
                        }
                        else
                        {
                            // caso nao tenha idlogin, ira gravar
                            MLogin objLoginDuplicidade = objLoginDAO.LoginVerificarDuplicidade(objLogin._LoginNome);// verifica se existe nome igual

                            if (objLoginDuplicidade == null)
                                objLoginDAO.Gravar(objLogin); //altera o login pelo id                               
                            else
                                throw new Exception("ESTE NOME DE USUÁRIO JÁ EXISTE!");
                        }
                    }
                    if (crud == "GRAVAR")
                    {
                        MLogin objLoginNome = objLoginDAO.LoginVerificarDuplicidade(objLogin._LoginNome);// verifica se existe nome igual

                        if (objLoginNome == null)
                            objLoginDAO.Gravar(objLogin); //altera o login pelo id                               
                        else
                            throw new Exception("ESTE NOME DE USUÁRIO JÁ EXISTE!");
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }

        }
    }
}
