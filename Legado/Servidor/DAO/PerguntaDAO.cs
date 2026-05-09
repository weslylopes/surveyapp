using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient; using Npgsql;
using Servidor.MODEL;

namespace Servidor.DAO
{
    public class PerguntaDAO
    {
        StringBuilder sql = new StringBuilder();
        NpgsqlCommand comando = new NpgsqlCommand();
        //Filial ObjFilial;

        /// <summary>
        /// Método para gavar paciente
        /// </summary>
        /// <param name="objPergunta">recebe um objeto do tipo Paciente</param>
        public void Gravar(Pergunta objPergunta)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();

                sql.Append("insert into pergunta(html, descricao, idFilial)");
                sql.Append(" values(@html, @descricao, @idFilial)");

                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@html", objPergunta._Html);
                comando.Parameters.AddWithValue("@descricao", objPergunta._Descricao);
                comando.Parameters.AddWithValue("@idFilial", objPergunta._IdFilial);
                Conexao.Crud(comando);
            }
            catch (Exception)
            {

                throw;
            }


        }

        /// <summary>
        /// Método que altera os registros de uma Pergunta
        /// </summary>
        /// <param name="objPergunta">recebe um objeto do tipo Paciente</param>
        public void Alterar(Pergunta objPergunta)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("update pergunta set html=@html, descricao=@descricao, idFilial=@idFilial where idPergunta=@idPergunta ");

                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idPergunta", objPergunta._IdPergunta);
                comando.Parameters.AddWithValue("@html", objPergunta._Html);
                comando.Parameters.AddWithValue("@descricao", objPergunta._Descricao);
                comando.Parameters.AddWithValue("@idFilial", objPergunta._IdFilial);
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
        /// <param name="IdPergunta">recebe identificador único de paciente</param>
        /// <returns>retorna um objeto do tipo Paciente</returns>
        public Pergunta BuscarPeloID(int IdPergunta)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("Select * from Pergunta where idPergunta  = @idPergunta");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idPergunta", IdPergunta);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                Pergunta objPergunta = new Pergunta();
                if (dr.HasRows)
                {
                    dr.Read();
                    objPergunta._IdPergunta = (int)dr["idPergunta"];
                    objPergunta._IdFilial = (int)dr["idFilial"];
                    objPergunta._Descricao= (string)dr["descricao"];                    
                    objPergunta._Html = (string)dr["html"];                    
                }
                else
                {
                    objPergunta = null;
                }
                dr.Close();
                return objPergunta;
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
        public IList<Pergunta> BuscarTodosFilial(Filial objFilial)
        {
            try
            {
                IList<Pergunta> ListaPergunta = new List<Pergunta>();
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("select * from pergunta where idFilial = @idFilial");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idFilial", objFilial._IdFilial);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        Pergunta objPergunta = new Pergunta();
                        objPergunta._IdPergunta = (int)dr["idPergunta"];
                        objPergunta._IdFilial = (int)dr["idFilial"];
                        objPergunta._Descricao = (string)dr["descricao"];
                        objPergunta._Html = (string)dr["html"];   
                        ListaPergunta.Add(objPergunta);
                    }
                }
                else
                {
                    ListaPergunta = null;
                }
                dr.Close();
                return ListaPergunta;
            }
            catch (Exception)
            {

                throw;
            }

        }

        /// <summary>
        /// Método que exclui um registro de funcionário
        /// </summary>
        /// <param name="idPergunta">recebe o identificador único do funcionário</param>
        public void Excluir(int idPergunta)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("delete from pergunta where idPergunta=@idPergunta");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idPergunta", idPergunta);
                Conexao.Crud(comando);
            }
            catch (Exception)
            {

                throw;
            }

        }
    }
}
