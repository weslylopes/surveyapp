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
    public class PromocaoDAO
    {
        StringBuilder sql = new StringBuilder();
        NpgsqlCommand comando = new NpgsqlCommand();

        /// <summary>
        /// Método para gavar paciente
        /// </summary>
        /// <param name="objPromocao">recebe um objeto do tipo Paciente</param>
        public void Gravar(Promocao objPromocao)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();

                sql.Append("insert into promocao(telefone, data, idFilial, idCliente)");
                sql.Append(" values(@telefone, @data, @idFilial, @idCliente)");

                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@telefone", objPromocao._Telefone);
                comando.Parameters.AddWithValue("@data", objPromocao._Data);
                comando.Parameters.AddWithValue("@idFilial", objPromocao._IdFilial);
                comando.Parameters.AddWithValue("@idCliente", objPromocao._IdCliente);

                Conexao.Crud(comando);
            }
            catch (Exception)
            {

                throw;
            }


        }
    }
}
