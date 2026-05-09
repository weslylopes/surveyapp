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
    public class FilialDAO
    {
        StringBuilder sql = new StringBuilder();
        NpgsqlCommand comando = new NpgsqlCommand();
        Cliente ObjCliente;
        

        /// <summary>
        /// Método para gavar paciente
        /// </summary>
        /// <param name="objFuncionario">recebe um objeto do tipo Paciente</param>
        public int Gravar(Filial objFilial)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();

                sql.Append("insert into filial(razaoSocial, nomeFantasia, ramoAtividade, endereco, bairro, cidade, rg, cpf_cnpj, dataCadastro, idCliente, numero, estado, terminal, status, fonte, loopimport, loopexport, timeimport, timeexport)");
                sql.Append(" values(@razaoSocial, @nomeFantasia, @ramoAtividade, @endereco, @bairro, @cidade, @rg, @cpf_cnpj, @dataCadastro, @idCliente, @numero, @estado, @terminal, @status, @fonte, @loopimport, @loopexport, @timeimport, @timeexport);");
                sql.Append(" SELECT LASTVAL();");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@razaoSocial", objFilial._RazaoSocial);
                comando.Parameters.AddWithValue("@nomeFantasia", objFilial._NomeFantasia);
                comando.Parameters.AddWithValue("@ramoAtividade", objFilial._RamoAtividade);
                comando.Parameters.AddWithValue("@endereco", objFilial._Endereco);
                comando.Parameters.AddWithValue("@bairro", objFilial._Bairro);
                comando.Parameters.AddWithValue("@cidade", objFilial._Cidade);
                comando.Parameters.AddWithValue("@rg", objFilial._RG);
                comando.Parameters.AddWithValue("@cpf_cnpj", objFilial._Cpf_Cnpj);
                comando.Parameters.AddWithValue("@dataCadastro", objFilial._DataCadastro);
                comando.Parameters.AddWithValue("@idCliente", objFilial._Cliente._IdCliente);
                comando.Parameters.AddWithValue("@numero", objFilial._Numero);
                comando.Parameters.AddWithValue("@estado", objFilial._Estado);
                comando.Parameters.AddWithValue("@terminal", objFilial._Terminal);
                comando.Parameters.AddWithValue("@status", objFilial._Status);
                comando.Parameters.AddWithValue("@fonte", "h2");
                comando.Parameters.AddWithValue("@loopimport", "false");
                comando.Parameters.AddWithValue("@loopexport", "false");
                comando.Parameters.AddWithValue("@timeimport", "30");
                comando.Parameters.AddWithValue("@timeexport", "15");

                //executa um insert seguido de select para retornar id de auto_incremento
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                int IdFilial = 0;
                if (dr.HasRows)
                {
                    dr.Read();
                    //pega o resultado da consulta > SELECT LAST_INSERT_ID() as idFiliall; , na posicao zero da linha
                    IdFilial =Convert.ToInt32( dr.GetInt64(0));
                }
                dr.Close();
                return IdFilial;
            }
            catch (Exception)
            {

                throw;
            }


        }

        /// <summary>
        /// Método que altera os registros de um paciente
        /// </summary>
        /// <param name="objFilial">recebe um objeto do tipo Paciente</param>
        public void Alterar(Filial objFilial)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("update filial set razaoSocial=@razaoSocial, nomeFantasia=@nomeFantasia, ramoAtividade=@ramoAtividade, status=@status,");
                sql.Append(" endereco=@endereco, bairro=@bairro, cidade=@cidade, numero=@numero, estado=@estado, ");//fonte=@fonte, loopimport=@loopimport, loopexport=@loopexport, timeimport=@timeimport, timeexport=@timeexport,
                sql.Append(" terminal=@terminal, rg=@rg, cpf_cnpj=@cpf_cnpj, dataCadastro=@dataCadastro, idCliente=@idCliente where idFilial=@idFilial ");

                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idFilial", objFilial._IdFilial);
                comando.Parameters.AddWithValue("@razaoSocial", objFilial._RazaoSocial);
                comando.Parameters.AddWithValue("@nomeFantasia", objFilial._NomeFantasia);
                comando.Parameters.AddWithValue("@ramoAtividade", objFilial._RamoAtividade);
                comando.Parameters.AddWithValue("@endereco", objFilial._Endereco);
                comando.Parameters.AddWithValue("@bairro", objFilial._Bairro);
                comando.Parameters.AddWithValue("@cidade", objFilial._Cidade);
                comando.Parameters.AddWithValue("@rg", objFilial._RG);
                comando.Parameters.AddWithValue("@cpf_cnpj", objFilial._Cpf_Cnpj);
                comando.Parameters.AddWithValue("@dataCadastro", objFilial._DataCadastro);
                comando.Parameters.AddWithValue("@idCliente", objFilial._Cliente._IdCliente);
                comando.Parameters.AddWithValue("@numero", objFilial._Numero);
                comando.Parameters.AddWithValue("@estado", objFilial._Estado);
                comando.Parameters.AddWithValue("@terminal", objFilial._Terminal);
                comando.Parameters.AddWithValue("@status", objFilial._Status);
                //comando.Parameters.AddWithValue("@fonte", objFilial._Fonte);
                //comando.Parameters.AddWithValue("@loopimport", objFilial._Loopimport);
                //comando.Parameters.AddWithValue("@loopexport", objFilial._Loopexport);
                //comando.Parameters.AddWithValue("@timeimport", objFilial._Timeimport);
                //comando.Parameters.AddWithValue("@timeexport", objFilial._Timeexport);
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
        /// <param name="objFilial">recebe um objeto do tipo Paciente</param>
        public void AlterarQrCode(Filial objFilial)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("update filial set fonte=@fonte, loopimport=@loopimport, loopexport=@loopexport, timeimport=@timeimport, timeexport=@timeexport");
                sql.Append(" where idFilial=@idFilial ");

                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idFilial", objFilial._IdFilial);
                comando.Parameters.AddWithValue("@fonte", objFilial._Fonte);
                comando.Parameters.AddWithValue("@loopimport", objFilial._Loopimport);
                comando.Parameters.AddWithValue("@loopexport", objFilial._Loopexport);
                comando.Parameters.AddWithValue("@timeimport", objFilial._Timeimport);
                comando.Parameters.AddWithValue("@timeexport", objFilial._Timeexport);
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
        /// <param name=IdFilial>recebe identificador único de paciente</param>
        /// <returns>retorna um objeto do tipo Paciente</returns>
        public Filial BuscarPeloID(int IdFilial)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("Select * from filial where idFilial  = @idFilial");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idFilial", IdFilial);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);                
                Filial objFilial = new Filial(ObjCliente);
                ClienteDAO objClienteDAO = new ClienteDAO();
                MLoginDAO objLoginDAO = new MLoginDAO();
                if (dr.HasRows)
                {
                    dr.Read();
                    objFilial._IdFilial = (int)dr["idFilial"];
                    objFilial._RazaoSocial = (string)dr["razaoSocial"];
                    objFilial._NomeFantasia = (string)dr["nomeFantasia"];
                    objFilial._DataCadastro = (DateTime)dr["dataCadastro"];
                    objFilial._RamoAtividade = (string)dr["ramoAtividade"];
                    objFilial._Endereco = (string)dr["endereco"];
                    objFilial._Bairro = (string)dr["bairro"];
                    objFilial._Cidade = (string)dr["cidade"];
                    objFilial._Login = objLoginDAO.LoginFilialCliente((int)dr["idFilial"], "idFilial", "FILIAL").ToString();                    
                    objFilial._RG = (string)dr["rg"];
                    objFilial._Cpf_Cnpj = (string)dr["cpf_cnpj"];
                    objFilial._Cliente = objClienteDAO.BuscarPeloID((int)dr["idCliente"]);
                    objFilial._Numero = (string)dr["numero"];
                    objFilial._Estado = (string)dr["estado"];
                    objFilial._Terminal = (string)dr["terminal"];
                    objFilial._Status = (string)dr["status"];
                    objFilial._Fonte = (string)dr["fonte"];
                    objFilial._Loopimport = (string)dr["loopimport"];
                    objFilial._Loopexport = (string)dr["loopexport"];
                    objFilial._Timeimport = (string)dr["timeimport"];
                    objFilial._Timeexport = (string)dr["timeexport"];
                }
                else
                {
                    objFilial = null;
                }
                dr.Close();
                return objFilial;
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
        public IList<Filial> BuscarTodos()
        {
            try
            {
                IList<Filial> ListaFilial = new List<Filial>();
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("select * from filial");
                comando.CommandText = sql.ToString();
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                ClienteDAO objClienteDAO = new ClienteDAO();
                MLoginDAO objLoginDAO = new MLoginDAO();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        Filial objFilial = new Filial(ObjCliente);
                        objFilial._IdFilial = (int)dr["idFilial"];
                        objFilial._RazaoSocial = (string)dr["razaoSocial"];
                        objFilial._NomeFantasia = (string)dr["nomeFantasia"];
                        objFilial._DataCadastro = (DateTime)dr["dataCadastro"];
                        objFilial._RamoAtividade = (string)dr["ramoAtividade"];
                        objFilial._Endereco = (string)dr["endereco"];
                        objFilial._Bairro = (string)dr["bairro"];
                        objFilial._Cidade = (string)dr["cidade"];
                        objFilial._Login = objLoginDAO.LoginFilialCliente((int)dr["idFilial"], "idFilial", "FILIAL").ToString(); 
                        objFilial._RG = (string)dr["rg"];
                        objFilial._Cpf_Cnpj = (string)dr["cpf_cnpj"];
                        objFilial._Cliente = objClienteDAO.BuscarPeloID((int)dr["idCliente"]);
                        objFilial._Numero = (string)dr["numero"];
                        objFilial._Estado = (string)dr["estado"];
                        objFilial._Terminal = (string)dr["terminal"];
                        objFilial._Status = (string)dr["status"];
                        objFilial._Fonte = (string)dr["fonte"];
                        objFilial._Loopimport = (string)dr["loopimport"];
                        objFilial._Loopexport = (string)dr["loopexport"];
                        objFilial._Timeimport = (string)dr["timeimport"];
                        objFilial._Timeexport = (string)dr["timeexport"];
                        ListaFilial.Add(objFilial);
                    }
                }
                else
                {
                    ListaFilial = null;
                }
                dr.Close();
                return ListaFilial;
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
        public IList<Filial> BuscarTodosIdCLiente(int idCliente)
        {
            try
            {
                IList<Filial> ListaFilial = new List<Filial>();
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("select * from filial where idCliente=@idCliente");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idCliente", idCliente);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                ClienteDAO objClienteDAO = new ClienteDAO();
                //LoginDAO objLoginDAO = new LoginDAO();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        Filial objFilial = new Filial(ObjCliente);
                        objFilial._IdFilial = (int)dr["idFilial"];
                        objFilial._RazaoSocial = (string)dr["razaoSocial"];
                        objFilial._NomeFantasia = (string)dr["nomeFantasia"];
                        objFilial._DataCadastro = (DateTime)dr["dataCadastro"];
                        objFilial._RamoAtividade = (string)dr["ramoAtividade"];
                        objFilial._Endereco = (string)dr["endereco"];
                        objFilial._Bairro = (string)dr["bairro"];
                        objFilial._Cidade = (string)dr["cidade"];
                       // objFilial._Login = objLoginDAO.LoginFilialCliente((int)dr["idFilial"], "FILIAL").ToString(); 
                        objFilial._RG = (string)dr["rg"];
                        objFilial._Cpf_Cnpj = (string)dr["cpf_cnpj"];
                        objFilial._Cliente = objClienteDAO.BuscarPeloID((int)dr["idCliente"]);
                        objFilial._Numero = (string)dr["numero"];
                        objFilial._Estado = (string)dr["estado"];
                        objFilial._Terminal = (string)dr["terminal"];
                        objFilial._Status = (string)dr["status"];
                        objFilial._Fonte = (string)dr["fonte"];
                        objFilial._Loopimport = (string)dr["loopimport"];
                        objFilial._Loopexport = (string)dr["loopexport"];
                        objFilial._Timeimport = (string)dr["timeimport"];
                        objFilial._Timeexport = (string)dr["timeexport"];
                        ListaFilial.Add(objFilial);
                    }
                }
                else
                {
                    ListaFilial = null;
                }
                dr.Close();
                return ListaFilial;
            }
            catch (Exception)
            {

                throw;
            }

        }    

        
    }
}
