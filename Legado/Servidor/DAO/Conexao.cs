using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using Npgsql;
using System.Configuration;

namespace Servidor.DAO
{
    public class Conexao
    {
        /// <summary>
        /// Criar um metodo para abrir a conexao com o banco
        /// </summary>
        /// <param name="comando"></param>
        public static NpgsqlConnection Conectar()
        {
            try
            {
                NpgsqlConnection.ClearAllPools();
                string stringConexao = ConfigurationManager.ConnectionStrings["conexaoWebConfig"].ConnectionString;
                NpgsqlConnection conexao = new NpgsqlConnection(stringConexao);

                conexao.Open();
                return conexao;
            }
            catch (Exception ERRO)
            {
                throw (new Exception("Erro na conexão com o banco:" + ERRO));
            }

        }

        /// <summary>
        /// método que realiza a conexão e mantem os dados do banco de dados,
        /// passando como parâmetro o comando da DAO.
        /// </summary>
        /// <param name="comando">executa comando no banco de dados.</param>
        public static void Crud(NpgsqlCommand comando)
        {
            try
            {
                NpgsqlConnection con = Conectar();
                comando.Connection = con;
                comando.ExecuteNonQuery();
                
                con.Close();
                
            }
            catch (Exception erro)
            {
                throw (new Exception("Erro na conexão com o banco: " + erro));
            }

        }

        /// <summary>
        /// método que realiza a conexão e seleciona os dados do banco de dados,
        /// passando como parâmetro o comando da DAO.
        /// </summary>
        /// <param name="comando">executa comando no banco de dados.</param>
        public static NpgsqlDataReader Selecionar(NpgsqlCommand comando)
        {
            try
            {
                NpgsqlConnection con = Conectar();
                comando.Connection = con;
                NpgsqlDataReader leitorDR = comando.ExecuteReader(CommandBehavior.CloseConnection);
                //NpgsqlDataReader leitorDR = comando.ExecuteReader();
                //con.Close();
                return leitorDR;
            }
            catch (Exception ERRO)
            {
                throw (new Exception("Erro na conexão com o banco:" + ERRO));
            }

        }
    }
}
