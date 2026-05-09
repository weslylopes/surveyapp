using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Servidor.MODEL;
using System.Data;
using System.Data.SqlClient; using Npgsql;

namespace Servidor.DAO
{
    public class MLoginDAO
    {
        StringBuilder sql = new StringBuilder();
        NpgsqlCommand comando = new NpgsqlCommand();
        
        /// <summary>
        /// Método para gavar paciente
        /// </summary>
        /// <param name="objLogin">recebe um objeto do tipo Paciente</param>
        public void Gravar(MLogin objLogin)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();

                sql.Append("insert into login(loginNome, senha, tipoAcesso, idAvalia, idFilial, idCliente)");
                sql.Append(" values(@loginNome, @senha, @tipoAcesso, @idAvalia, @idFilial, @idCliente)");

                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@loginNome", objLogin._LoginNome);
                comando.Parameters.AddWithValue("@senha", objLogin._Senha);
                comando.Parameters.AddWithValue("@tipoAcesso", objLogin._TipoAcesso);
                comando.Parameters.AddWithValue("@idAvalia", objLogin._IdAvalia);
                comando.Parameters.AddWithValue("@idFilial", objLogin._IdFilial ?? (object)DBNull.Value);
                comando.Parameters.AddWithValue("@idCliente", objLogin._IdCliente ?? (object)DBNull.Value);
                
                Conexao.Crud(comando);
            }
            catch (Exception ex)
            {

                throw;
            }


        }

        /// <summary>
        /// Método que altera os registros de um paciente
        /// </summary>
        /// <param name="objFuncionario">recebe um objeto do tipo Paciente</param>
        public void Alterar(MLogin objLogin)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("update login set loginNome=@loginNome, senha=@senha, tipoAcesso=@tipoAcesso, idAvalia=@idAvalia, idFilial=@idFilial, idCliente=@idCliente where idLogin=@idLogin ");

                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@loginNome", objLogin._LoginNome);
                comando.Parameters.AddWithValue("@senha", objLogin._Senha);
                comando.Parameters.AddWithValue("@tipoAcesso", objLogin._TipoAcesso);
                comando.Parameters.AddWithValue("@idAvalia", objLogin._IdAvalia);
                comando.Parameters.AddWithValue("@idFilial", objLogin._IdFilial);
                comando.Parameters.AddWithValue("@idCliente", objLogin._IdCliente);
                comando.Parameters.AddWithValue("@idLogin", objLogin._IdLogin);
                Conexao.Crud(comando);
            }
            catch (Exception)
            {

                throw;
            }

        }

        /// <summary>
        /// Método para buscar paciente por id
        /// </summary>
        /// <param name="IdLogin">recebe identificador único de paciente</param>
        /// <returns>retorna um objeto do tipo Paciente</returns>
        public MLogin BuscarPeloID(int IdLogin)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("Select * from login where idLogin = @idLogin");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idLogin", IdLogin);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                MLogin objLogin = new MLogin();
                if (dr.HasRows)
                {
                    dr.Read();
                    objLogin._IdLogin = (int)dr["idLogin"];
                    objLogin._LoginNome = (string)dr["loginNome"];
                    objLogin._Senha = (string)dr["senha"];
                    objLogin._IdAvalia = (int)dr["idAvalia"];
                    objLogin._IdFilial = (int)dr["idFilial"];
                    objLogin._IdCliente = (int)dr["idCliente"];
                    objLogin._TipoAcesso = (string)dr["tipoAcesso"];
                    
                }
                else
                {
                    objLogin = null;
                }
                dr.Close();
                return objLogin;
            }
            catch (Exception)
            {

                throw;
            }

        }

        /// <summary>
        /// Método que busca a senha do da filial/cliente por id para renovação de senha
        /// </summary>
        /// <param name="idLogin">recebe o identificador único do funcionário</param>
        /// <returns>retorna uma string com a senha</returns>
        public string BuscarSenha(int idLogin)//usado para alterar funcionario
        {
            sql.Remove(0, sql.Length);
            comando.Parameters.Clear();
            sql.Append("select * from login where idLogin=@idLogin");
            comando.CommandText = sql.ToString();
            comando.Parameters.AddWithValue("@idLogin", idLogin);
            NpgsqlDataReader dr = Conexao.Selecionar(comando);
            string senha;
            if (dr.HasRows)
            {
                dr.Read();
                senha = (string)dr["senha"];
            }
            else
                senha = null;
            dr.Close();
            return senha;
        }

        /// <summary>
        /// verifica se nome de login já existe, caso sim retorna idLogin, caso nao (0)
        /// </summary>
        /// <param name=login></param>
        /// <returns></returns>
        public MLogin LoginVerificarDuplicidade(string login)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("select * from login where loginNome=@loginNome ");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@loginNome", login);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                MLogin objLogin = new MLogin();
                if (dr.HasRows)
                {
                    dr.Read();
                    objLogin._IdLogin = (int)dr["idLogin"];
                    objLogin._IdFilial = (int)dr["idFilial"];
                    objLogin._IdCliente = (int)dr["idCliente"];
                }
                else
                {
                    objLogin = null;
                }
                dr.Close();
                return objLogin;

            }
            catch (Exception)
            {
                throw;
            }

        }

        /// <summary>
        /// Método que verifica logim e senha do site principal
        /// </summary>
        /// <param name=login>recebe o login</param>
        /// <param name=senha>recebe a senha</param>
        /// <returns>retorna um objeto com tipoAcesso idFilialCliente</returns>
        public MLogin Login(string login, string senha)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("select * from login where loginNome=@loginNome and senha=@senha");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@loginNome", login);
                comando.Parameters.AddWithValue("@senha", senha);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                MLogin objLogin = new MLogin();
                if (dr.HasRows)
                {
                    dr.Read();
                    objLogin._TipoAcesso = (string)dr["tipoAcesso"];
                    objLogin._IdFilial = dr["idFilial"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["idFilial"]);
                    objLogin._IdCliente = dr["idCliente"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["idCliente"]);
                    objLogin._IdAvalia = (int)dr["idAvalia"];
                }
                else
                {
                    objLogin = null;
                }
                dr.Close();
                
                return objLogin;
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        /// <summary>
        /// busca idLogin pelo id da filial/empresa
        /// </summary>
        /// <param name=id>idFilialCliente</param>
        /// <returns>int idLogin</returns>
        public int FilialClienteVerificar(MLogin objlogin)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("select * from login where idCliente=@idCliente and idFilial=@idfilial and tipoAcesso=@tipoAcesso");
                comando.CommandText = sql.ToString();                
                comando.Parameters.AddWithValue("@idCliente", objlogin._IdCliente ?? (object)DBNull.Value);
                comando.Parameters.AddWithValue("@idfilial", objlogin._IdFilial ?? (object)DBNull.Value);
                comando.Parameters.AddWithValue("@tipoAcesso", objlogin._TipoAcesso);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                int ID = 0;
                if (dr.HasRows)
                {
                    dr.Read();
                    ID = (int)dr["idLogin"];
                }
                dr.Close();
                return ID;

            }
            catch (Exception ex)
            {
                throw;
            }

        }

        /// <summary>
        /// busca nome de logim pelo id da filial/Empresa
        /// </summary>
        /// <param name=id>idFilialCliente</param>
        /// <param name=tipoAcesso>tipoAcesso</param>
        /// <returns>objlogim com nome de logim</returns>
        public string LoginFilialCliente(int id,string obj, string tipoAcesso)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("select * from login where "+ obj + "=@"+ obj + " and tipoAcesso=@tipoAcesso");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@"+ obj, id);
                comando.Parameters.AddWithValue("@tipoAcesso", tipoAcesso);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                string login;
                if (dr.HasRows)
                {
                    dr.Read();
                    login = (string)dr["loginNome"];                    
                }
                else
                {
                    login = "";
                }
                dr.Close();
                return login;
            }
            catch (Exception)
            {

                throw;
            }

        }
    }
}
