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
    public class OrdemDAO
    {
        StringBuilder sql = new StringBuilder();
        NpgsqlCommand comando = new NpgsqlCommand();

        /// <summary>
        /// Método para gavar paciente
        /// </summary>
        /// <param name="objOrdem">recebe um objeto do tipo Paciente</param>
        public void Gravar(Ordem objOrdem)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();

                sql.Append("insert into ordem(definicao, sequencia, idFilial, idPergunta, tipoAvalia, objeto)");
                sql.Append(" values(@definicao, @sequencia, @idFilial, @idPergunta, @tipoAvalia, @objeto)");

                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@definicao", objOrdem._Definicao);
                comando.Parameters.AddWithValue("@sequencia", objOrdem._Sequencia);
                comando.Parameters.AddWithValue("@idFilial", objOrdem._IdFilial);
                comando.Parameters.AddWithValue("@idPergunta", objOrdem._IdPergunta);
                comando.Parameters.AddWithValue("@tipoAvalia", objOrdem._TipoAvalia);
                comando.Parameters.AddWithValue("@objeto", objOrdem._Objeto);
                Conexao.Crud(comando);
            }
            catch (Exception)
            {

                throw;
            }


        }

        /// <summary>
        /// Método que altera os registros de um paciente
        /// </summary>
        /// <param name="objFuncionario">recebe um objeto do tipo Paciente</param>
        public void Alterar(Ordem objOrdem)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("update ordem set definicao=@definicao, sequencia=@sequencia, tipoAvalia=@tipoAvalia,");
                sql.Append(" idFilial=@idFilial, idPergunta=@idPergunta, objeto=@objeto where idOrdem=@idOrdem ");

                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idOrdem", objOrdem._IdOrdem);
                comando.Parameters.AddWithValue("@definicao", objOrdem._Definicao);
                comando.Parameters.AddWithValue("@sequencia", objOrdem._Sequencia);
                comando.Parameters.AddWithValue("@idFilial", objOrdem._IdFilial);
                comando.Parameters.AddWithValue("@idPergunta", objOrdem._IdPergunta);
                comando.Parameters.AddWithValue("@tipoAvalia", objOrdem._TipoAvalia);
                comando.Parameters.AddWithValue("@objeto", objOrdem._Objeto);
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
        /// <param name="IdOrdem">recebe identificador único de paciente</param>
        /// <returns>retorna um objeto do tipo Paciente</returns>
        public Ordem BuscarPeloID(int IdOrdem)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("Select * from ordem where idOrdem = @idOrdem");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idOrdem", IdOrdem);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                Ordem objOrdem = new Ordem();
                PerguntaDAO objPerguntaDAO = new PerguntaDAO();
                if (dr.HasRows)
                {
                    dr.Read();
                    objOrdem._Definicao = (string)dr["definicao"];
                    objOrdem._Sequencia = (int)dr["sequencia"];
                    objOrdem._IdFilial = (int)dr["idFilial"];
                    objOrdem._Pergunta = objPerguntaDAO.BuscarPeloID((int)dr["idPergunta"]);
                    objOrdem._IdOrdem = (int)dr["idOrdem"];
                    objOrdem._TipoAvalia = (string)dr["tipoAvalia"];
                    objOrdem._Objeto = (string)dr["objeto"];
                }
                else
                {
                    objOrdem = null;
                }
                dr.Close();
                return objOrdem;
            }
            catch (Exception)
            {

                throw;
            }

        }

        /// <summary>
        /// Método para buscar uma lista de todos o pacientes
        /// </summary>
        /// <returns>Retorna uma lista do tipo paciente</returns>
        public IList<Ordem> BuscarTodosFilial(int IdFilial)
        {
            try
            {
                IList<Ordem> ListaOrdem = new List<Ordem>();
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("select * from ordem where idFilial=@idFilial ORDER BY sequencia");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idFilial", IdFilial);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                FuncionarioDAO objFuncionarioDAO = new FuncionarioDAO();
                FilialDAO objFilialDAO = new FilialDAO();
                PerguntaDAO objPerguntaDAO = new PerguntaDAO();

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        Ordem objOrdem = new Ordem();
                        objOrdem._Definicao = (string)dr["definicao"];
                        objOrdem._Sequencia = (int)dr["sequencia"];
                        objOrdem._IdFilial = (int)dr["idFilial"];
                        objOrdem._Pergunta = objPerguntaDAO.BuscarPeloID((int)dr["idPergunta"]);
                        objOrdem._IdOrdem = (int)dr["idOrdem"];
                        objOrdem._TipoAvalia = (string)dr["tipoAvalia"];
                        objOrdem._Objeto = (string)dr["objeto"];
                        ListaOrdem.Add(objOrdem);
                    }
                }
                else
                {
                    ListaOrdem = null;
                }
                dr.Close();
                return ListaOrdem;
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// Método para buscar uma lista de todos o pacientes
        /// </summary>
        /// <returns>Retorna uma lista do tipo paciente</returns>
        public IList<Ordem> BuscarTodosFilialSemPergunta(int IdFilial)
        {
            try
            {
                IList<Ordem> ListaOrdem = new List<Ordem>();
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("select * from ordem where idFilial=@idFilial ORDER BY sequencia");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idFilial", IdFilial);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                FuncionarioDAO objFuncionarioDAO = new FuncionarioDAO();
                FilialDAO objFilialDAO = new FilialDAO();

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        Ordem objOrdem = new Ordem();
                        objOrdem._Definicao = (string)dr["definicao"];
                        objOrdem._Sequencia = (int)dr["sequencia"];
                        objOrdem._IdFilial = (int)dr["idFilial"];
                        objOrdem._IdPergunta = (int)dr["idPergunta"];
                        objOrdem._IdOrdem = (int)dr["idOrdem"];
                        objOrdem._TipoAvalia = (string)dr["tipoAvalia"];
                        objOrdem._Objeto = (string)dr["objeto"];
                        ListaOrdem.Add(objOrdem);
                    }
                }
                else
                {
                    ListaOrdem = null;
                }
                dr.Close();
                return ListaOrdem;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void Apagar(int id)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("delete from ordem where idOrdem=@idOrdem");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idOrdem", id);
                Conexao.Crud(comando);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
    }
}
