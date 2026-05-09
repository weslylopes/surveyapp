using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Npgsql;
using System.Configuration;
using System.Text;

namespace CamadaWEB
{
    public partial class wftestes : System.Web.UI.Page
    {
        StringBuilder sql = new StringBuilder();
        NpgsqlCommand comando = new NpgsqlCommand();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSql_Click(object sender, EventArgs e)
        {
            try
            {
                string strConnString = ConfigurationManager.ConnectionStrings["conexaoWebConfig"].ConnectionString;
                using (NpgsqlConnection con = new NpgsqlConnection(strConnString))
                {
                    using (NpgsqlCommand cmd = new NpgsqlCommand())
                    {
                        
                        cmd.CommandText = txtSql.Text;
                        cmd.Connection = con;
                        con.Open();
                        GridView1.DataSource = cmd.ExecuteReader();
                        GridView1.DataBind();
                        con.Close();
                    }
                }

            }
            catch (Exception)
            {

                throw;
            }



        }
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
        public static NpgsqlDataReader Selecionar(NpgsqlCommand comando)
        {
            try
            {
                NpgsqlConnection con = Conectar();
                comando.Connection = con;
                NpgsqlDataReader leitorDR = comando.ExecuteReader(CommandBehavior.CloseConnection);
                //NpgsqlDataReader leitorDR = comando.ExecuteReader();

                return leitorDR;
            }
            catch (Exception ERRO)
            {
                throw (new Exception("Erro na conexão com o banco:" + ERRO));
            }

        }
    }
}