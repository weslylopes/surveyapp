using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using Npgsql;
using Servidor.MODEL;

namespace Servidor.DAO
{
     public class FuncaoDAO
    {
        StringBuilder sql = new StringBuilder();
        NpgsqlCommand comando = new NpgsqlCommand();
        //Filial ObjFilial;

        /// <summary>
        /// Método para gavar Funcao
        /// </summary>
        /// <param name="objFuncao">recebe um objeto do tipo Paciente</param>
        public void Gravar(Funcao objFuncao)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();

                sql.Append("insert into funcao(idcliente, idfilial, nome, inativo)");
                sql.Append(" values(@idcliente, @idfilial, @nome, @inativo)");

                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idcliente", objFuncao._IdCliente);
                comando.Parameters.AddWithValue("@idfilial", objFuncao._IdFilial);
                comando.Parameters.AddWithValue("@nome", objFuncao._Nome);
                comando.Parameters.AddWithValue("@inativo", objFuncao._Inativo);
                Conexao.Crud(comando);
            }
            catch (Exception)
            {

                throw;
            }


        }

        /// <summary>
        /// Método que altera os registros de uma Funcao
        /// </summary>
        /// <param name="objFuncao">recebe um objeto do tipo Paciente</param>
        public void Alterar(Funcao objFuncao)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("update funcao set idcliente=@idcliente, inativo=@inativo, idfilial=@idfilial, nome=@nome where idfuncao@idfuncao ");

                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idfuncao", objFuncao._IdFuncao);
                comando.Parameters.AddWithValue("@idcliente", objFuncao._IdCliente);
                comando.Parameters.AddWithValue("@idfilial", objFuncao._IdFilial);
                comando.Parameters.AddWithValue("@nome", objFuncao._Nome);
                comando.Parameters.AddWithValue("@inativo", objFuncao._Inativo);
                Conexao.Crud(comando);
            }
            catch (Exception)
            {

                throw;
            }

        }

        /// <summary>
        /// Método para buscar funcao por id
        /// </summary>
        /// <param name="IdFuncao">recebe identificador único de paciente</param>
        /// <returns>retorna um objeto do tipo Paciente</returns>
        public Funcao BuscarPeloID(int IdFuncao)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("Select * from funcao where idfuncao  = @idfuncao");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idfuncao", IdFuncao);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                Funcao objFuncao = new Funcao();
                if (dr.HasRows)
                {
                    dr.Read();
                    objFuncao._IdFuncao = (int)dr["idfuncao"];
                    objFuncao._IdFilial = (int)dr["idFilial"];
                    objFuncao._IdCliente= (int)dr["idcliente"];
                    objFuncao._Nome = (string)dr["nome"];
                }
                else
                {
                    objFuncao = null;
                }
                dr.Close();
                return objFuncao;
            }
            catch (Exception)
            {

                throw;
            }

        }

        /// <summary>
        /// Método para buscar uma lista de todos as funcoes ativas
        /// </summary>
        /// <returns>Retorna uma lista do tipo paciente</returns>
        public IList<Funcao> BuscarTodosFilialAtivo(Funcao ObjFuncao)
        {
            try
            {
                IList<Funcao> ListaFuncao = new List<Funcao>();
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("select * from funcao where idFilial = @idFilial and inativo = @inativo");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idFilial", ObjFuncao._IdFilial);
                comando.Parameters.AddWithValue("@inativo", ObjFuncao._Inativo);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        Funcao objFuncao = new Funcao();
                        objFuncao._IdFuncao = (int)dr["idfuncao"];
                        objFuncao._IdFilial = (int)dr["idFilial"];
                        objFuncao._IdCliente = (int)dr["idcliente"];
                        objFuncao._Nome = (string)dr["nome"];
                        objFuncao._Inativo = (bool)dr["inativo"];
                        ListaFuncao.Add(objFuncao);
                    }
                }
                else
                {
                    ListaFuncao = null;
                }
                dr.Close();
                return ListaFuncao;
            }
            catch (Exception)
            {

                throw;
            }

        }

        /// <summary>
        /// Método para buscar uma lista de todos as funcoes por filial
        /// </summary>
        /// <returns>Retorna uma lista do tipo paciente</returns>
        public IList<Funcao> BuscarTodosFilial(int idFilial)
        {
            try
            {
                IList<Funcao> ListaFuncao = new List<Funcao>();
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("select * from funcao where idFilial = @idFilial");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idFilial", idFilial);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        Funcao objFuncao = new Funcao();
                        objFuncao._IdFuncao = (int)dr["idfuncao"];
                        objFuncao._IdFilial = (int)dr["idFilial"];
                        objFuncao._IdCliente = (int)dr["idcliente"];
                        objFuncao._Nome = (string)dr["nome"];
                        objFuncao._Inativo = (bool)dr["inativo"];
                        ListaFuncao.Add(objFuncao);
                    }
                }
                else
                {
                    ListaFuncao = null;
                }
                dr.Close();
                return ListaFuncao;
            }
            catch (Exception)
            {

                throw;
            }

        }


        /// <summary>
        /// Método que inativa um registro de uma funcao
        /// </summary>
        /// <param name="idFuncao">recebe o identificador único do funcionário</param>
        public void Excluir(int idFuncao)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("update funcao set inativo = true where idfuncao=@idfuncao");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idfuncao", idFuncao);
                Conexao.Crud(comando);
            }
            catch (Exception)
            {

                throw;
            }

        }
    }
}
