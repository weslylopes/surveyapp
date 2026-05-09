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
    public class ClienteDAO
    {
        StringBuilder sql = new StringBuilder();
        NpgsqlCommand comando = new NpgsqlCommand();

        /// <summary>
        /// Método para gavar paciente
        /// </summary>
        /// <param name="objFuncionario">recebe um objeto do tipo Paciente</param>
        public int Gravar(Cliente objCliente)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();

                sql.Append("insert into cliente(razaoSocial, nomeFantasia, ramoAtividade, endereco, bairro, cidade, login, senha, rg, cpf_cnpj, dataCadastro, status, foto, ipservidor, porta)");
                sql.Append(" values(@razaoSocial, @nomeFantasia, @ramoAtividade, @endereco, @bairro, @cidade, @login, @senha, @rg, @cpf_cnpj, @dataCadastro, @status, @foto, @ipservidor, @porta);");
                sql.Append(" SELECT LASTVAL();");

                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@razaoSocial", objCliente._RazaoSocial);
                comando.Parameters.AddWithValue("@nomeFantasia", objCliente._NomeFantasia);
                comando.Parameters.AddWithValue("@ramoAtividade", objCliente._RamoAtividade);
                comando.Parameters.AddWithValue("@endereco", objCliente._Endereco);
                comando.Parameters.AddWithValue("@bairro", objCliente._Bairro);
                comando.Parameters.AddWithValue("@cidade", objCliente._Cidade);
                comando.Parameters.AddWithValue("@login", objCliente._Numero);
                comando.Parameters.AddWithValue("@senha", objCliente._Estado);
                comando.Parameters.AddWithValue("@rg", objCliente._RG);
                comando.Parameters.AddWithValue("@cpf_cnpj", objCliente._Cpf_Cnpj);
                comando.Parameters.AddWithValue("@dataCadastro", objCliente._DataCadastro);
                comando.Parameters.AddWithValue("@status", objCliente._Status);
                comando.Parameters.AddWithValue("@foto", objCliente._Foto);
                comando.Parameters.AddWithValue("@ipservidor", objCliente._IpServidor);
                comando.Parameters.AddWithValue("@porta", objCliente._Porta);

                //executa um insert seguido de select para retornar id de auto_incremento
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                //int idFilial = ConexaoMySQL.Crud(comando);
                int IdMatriz = 0;
                if (dr.HasRows)
                {
                    dr.Read();
                    //pega o resultado da consulta > SELECT LAST_INSERT_ID() as idFiliall; , na posicao zero da linha
                    IdMatriz = Convert.ToInt32(dr.GetInt64(0));
                }
                dr.Close();
                return IdMatriz;
            }
            catch (Exception)
            {

                throw;
            }


        }

        /// <summary>
        /// Método que altera os registros de um paciente
        /// </summary>
        /// <param name="objCliente">recebe um objeto do tipo Paciente</param>
        public void Alterar(Cliente objCliente)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("update cliente set razaoSocial=@razaoSocial, nomeFantasia=@nomeFantasia, ramoAtividade=@ramoAtividade,");
                sql.Append(" endereco=@endereco, bairro=@bairro, cidade=@cidade, login=@login, senha=@senha, status=@status,");
                sql.Append(" foto=@foto, rg=@rg, ipservidor=@ipservidor, porta=@porta, cpf_cnpj=@cpf_cnpj, dataCadastro=@dataCadastro where idCliente=@idCliente ");

                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idCliente", objCliente._IdCliente);
                comando.Parameters.AddWithValue("@razaoSocial", objCliente._RazaoSocial);
                comando.Parameters.AddWithValue("@nomeFantasia", objCliente._NomeFantasia);
                comando.Parameters.AddWithValue("@ramoAtividade", objCliente._RamoAtividade);
                comando.Parameters.AddWithValue("@endereco", objCliente._Endereco);
                comando.Parameters.AddWithValue("@bairro", objCliente._Bairro);
                comando.Parameters.AddWithValue("@cidade", objCliente._Cidade);
                comando.Parameters.AddWithValue("@login", objCliente._Numero);
                comando.Parameters.AddWithValue("@senha", objCliente._Estado);
                comando.Parameters.AddWithValue("@rg", objCliente._RG);
                comando.Parameters.AddWithValue("@cpf_cnpj", objCliente._Cpf_Cnpj);
                comando.Parameters.AddWithValue("@dataCadastro", objCliente._DataCadastro);
                comando.Parameters.AddWithValue("@status", objCliente._Status);
                comando.Parameters.AddWithValue("@foto", objCliente._Foto);
                comando.Parameters.AddWithValue("@ipservidor", objCliente._IpServidor);
                comando.Parameters.AddWithValue("@porta", objCliente._Porta);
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
        /// <param name="IdCliente">recebe identificador único de paciente</param>
        /// <returns>retorna um objeto do tipo Paciente</returns>
        public Cliente BuscarPeloID(int IdCliente)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("Select * from cliente where idCliente  = @idCliente");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idCliente", IdCliente);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                Cliente objCliente = new Cliente();
                MLoginDAO objLoginDAO = new MLoginDAO();
                if (dr.HasRows)
                {
                    dr.Read();
                    objCliente._IdCliente = (int)dr["idCliente"];
                    objCliente._RazaoSocial = (string)dr["razaoSocial"];
                    objCliente._NomeFantasia = (string)dr["nomeFantasia"];
                    objCliente._DataCadastro = (DateTime)dr["dataCadastro"];
                    objCliente._RamoAtividade = (string)dr["ramoAtividade"];
                    objCliente._Endereco = (string)dr["endereco"];
                    objCliente._Bairro = (string)dr["bairro"];
                    objCliente._Cidade = (string)dr["cidade"];
                    objCliente._Numero = (string)dr["login"];
                    objCliente._Estado = (string)dr["senha"];
                    objCliente._RG = (string)dr["rg"];
                    objCliente._Cpf_Cnpj = (string)dr["cpf_cnpj"];
                    objCliente._Status = (string)dr["status"];
                    objCliente._Foto = (string)dr["foto"];
                    objCliente._IpServidor = (string)dr["ipservidor"];
                    objCliente._Porta = (string)dr["porta"];
                    objCliente._Login = objLoginDAO.LoginFilialCliente((int)dr["idCliente"], "idCliente", "MATRIZ").ToString();
                }
                else
                {
                    objCliente = null;
                }
                dr.Close();
                return objCliente;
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
        public IList<Cliente> BuscarTodos()
        {
            try
            {
                IList<Cliente> ListaCliente = new List<Cliente>();
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("select * from cliente");
                comando.CommandText = sql.ToString();
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                MLoginDAO objLoginDAO = new MLoginDAO();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        Cliente objCliente = new Cliente();
                        objCliente._IdCliente = (int)dr["idCliente"];
                        objCliente._RazaoSocial = (string)dr["razaoSocial"];
                        objCliente._NomeFantasia = (string)dr["nomeFantasia"];
                        objCliente._DataCadastro = (DateTime)dr["dataCadastro"];
                        objCliente._RamoAtividade = (string)dr["ramoAtividade"];
                        objCliente._Endereco = (string)dr["endereco"];
                        objCliente._Bairro = (string)dr["bairro"];
                        objCliente._Cidade = (string)dr["cidade"];
                        objCliente._Numero = (string)dr["login"];
                        objCliente._Estado = (string)dr["senha"];
                        objCliente._RG = (string)dr["rg"];
                        objCliente._Cpf_Cnpj = (string)dr["cpf_cnpj"];
                        objCliente._Status = (string)dr["status"];
                        objCliente._Foto = (string)dr["foto"];
                        objCliente._IpServidor = (string)dr["ipservidor"];
                        objCliente._Porta = (string)dr["porta"];
                        objCliente._Login = objLoginDAO.LoginFilialCliente((int)dr["idCliente"], "idCliente", "MATRIZ").ToString();
                        ListaCliente.Add(objCliente);
                    }
                }
                else
                {
                    ListaCliente = null;
                }
                dr.Close();
                return ListaCliente;
            }
            catch (Exception)
            {

                throw;
            }

        }
    }
}
