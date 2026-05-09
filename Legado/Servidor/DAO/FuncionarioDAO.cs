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
    public class FuncionarioDAO
    {
        StringBuilder sql = new StringBuilder();
        NpgsqlCommand comando = new NpgsqlCommand();
        Filial ObjFilial;

        /// <summary>
        /// Método para gavar paciente
        /// </summary>
        /// <param name="objFuncionario">recebe um objeto do tipo Paciente</param>
        public void Gravar(Funcionario objFuncionario)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();

                sql.Append("insert into funcionario(idCliente, nome,sobrenome, profissao, endereco, bairro, cidade, ");
                sql.Append(" rg, cpf, dataNascimento, foto, estado, idFilial, funcao, horaentrada, horasaida, imgtext, status)");

                sql.Append(" values(@idCliente, @nome, @sobrenome, @profissao, @endereco, @bairro, @cidade, ");
                sql.Append(" @rg, @cpf, @dataNascimento, @foto, @estado, @idFilial, @funcao, @horaentrada, @horasaida, @imgtext, @status)");

                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idCliente", objFuncionario._IdCliente);
                comando.Parameters.AddWithValue("@nome", objFuncionario._Nome);
                comando.Parameters.AddWithValue("@sobrenome", objFuncionario._Sobrenome);
                comando.Parameters.AddWithValue("@profissao", objFuncionario._Profissao);
                comando.Parameters.AddWithValue("@endereco", objFuncionario._Endereco);
                comando.Parameters.AddWithValue("@bairro", objFuncionario._Bairro);
                comando.Parameters.AddWithValue("@cidade", objFuncionario._Cidade);                
                comando.Parameters.AddWithValue("@rg", objFuncionario._RG);
                comando.Parameters.AddWithValue("@cpf", objFuncionario._Cpf);
                comando.Parameters.AddWithValue("@dataNascimento", objFuncionario._DataNascimento);
                comando.Parameters.AddWithValue("@foto", objFuncionario._Foto);
                comando.Parameters.AddWithValue("@estado", objFuncionario._Estado);
                comando.Parameters.AddWithValue("@idFilial", objFuncionario._IdFilial);
                comando.Parameters.AddWithValue("@funcao", objFuncionario._Funcao);
                comando.Parameters.AddWithValue("@horaentrada", objFuncionario._HoraEntrada);
                comando.Parameters.AddWithValue("@horasaida", objFuncionario._HoraSaida);
                comando.Parameters.AddWithValue("@imgtext", objFuncionario._Imgtext);
                comando.Parameters.AddWithValue("@status", objFuncionario._Status);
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
        public void Alterar(Funcionario objFuncionario)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("update funcionario set idCliente=@idCliente, nome=@nome, sobrenome=@sobrenome, profissao=@profissao, estado=@estado,");
                sql.Append(" endereco=@endereco, bairro=@bairro, cidade=@cidade, idFilial=@idFilial, funcao=@funcao, status=@status,");
                sql.Append(" rg=@rg, cpf=@cpf, dataNascimento=@dataNascimento, foto=@foto, horasaida=@horasaida, horaentrada=@horaentrada, imgtext=@imgtext");
                sql.Append(" where idFuncionario=@idFuncionario ");

                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idFuncionario", objFuncionario._IdFuncionario);
                comando.Parameters.AddWithValue("@idCliente", objFuncionario._IdCliente);
                comando.Parameters.AddWithValue("@nome", objFuncionario._Nome);
                comando.Parameters.AddWithValue("@sobrenome", objFuncionario._Sobrenome);
                comando.Parameters.AddWithValue("@profissao", objFuncionario._Profissao);
                comando.Parameters.AddWithValue("@endereco", objFuncionario._Endereco);
                comando.Parameters.AddWithValue("@bairro", objFuncionario._Bairro);
                comando.Parameters.AddWithValue("@cidade", objFuncionario._Cidade);
                comando.Parameters.AddWithValue("@rg", objFuncionario._RG);
                comando.Parameters.AddWithValue("@cpf", objFuncionario._Cpf);
                comando.Parameters.AddWithValue("@dataNascimento", objFuncionario._DataNascimento);
                comando.Parameters.AddWithValue("@foto", objFuncionario._Foto);
                comando.Parameters.AddWithValue("@estado", objFuncionario._Estado);
                comando.Parameters.AddWithValue("@idFilial", objFuncionario._IdFilial);
                comando.Parameters.AddWithValue("@funcao", objFuncionario._Funcao);
                comando.Parameters.AddWithValue("@horaentrada", objFuncionario._HoraEntrada);
                comando.Parameters.AddWithValue("@horasaida", objFuncionario._HoraSaida);
                comando.Parameters.AddWithValue("@imgtext", objFuncionario._Imgtext);
                comando.Parameters.AddWithValue("@status", objFuncionario._Status);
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
        /// <param name="IdFuncionario">recebe identificador único de paciente</param>
        /// <returns>retorna um objeto do tipo Paciente</returns>
        public Funcionario BuscarPeloID(int IdFuncionario)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("Select * from funcionario where idFuncionario  = @idFuncionario and deletado=0");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idFuncionario", IdFuncionario);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                Funcionario objFuncionario = new Funcionario();
                if (dr.HasRows)
                {                    
                    dr.Read();
                    objFuncionario._IdFuncionario = (int)dr["idFuncionario"];
                    objFuncionario._IdCliente = (int)dr["idCliente"];
                    objFuncionario._Nome = (string)dr["nome"];
                    objFuncionario._Sobrenome = (string)dr["sobrenome"];
                    objFuncionario._DataNascimento = (DateTime)dr["dataNascimento"];
                    objFuncionario._Profissao = (string)dr["profissao"];
                    objFuncionario._Endereco = (string)dr["endereco"];
                    objFuncionario._Bairro = (string)dr["bairro"];
                    objFuncionario._Cidade = (string)dr["cidade"];
                    objFuncionario._RG= (string)dr["rg"];
                    objFuncionario._Cpf= (string)dr["cpf"];
                    objFuncionario._Foto= (string)dr["foto"];
                    objFuncionario._Estado  = (string)dr["estado"];
                    objFuncionario._IdFilial = (int)dr["idFilial"];
                    objFuncionario._Funcao = (string)dr["funcao"];
                    objFuncionario._HoraEntrada = (string)dr["horaentrada"];
                    objFuncionario._HoraSaida = (string)dr["horasaida"];
                    objFuncionario._Imgtext = (string)dr["imgtext"];
                    objFuncionario._Status = (string)dr["status"];
                }
                else
                {
                    objFuncionario = null;
                }
                dr.Close();
                return objFuncionario;
            }
            catch (Exception)
            {

                throw;
            }

        }

        /// <summary>
        /// Método para buscar uma lista de funcionarios por filial
        /// </summary>
        /// <returns>Retorna uma lista do tipo paciente</returns>
        public IList<Funcionario> BuscarTodosFilial(int idFilial)
        {
            try
            {
                IList<Funcionario> ListaFuncionario = new List<Funcionario>();
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("select * from funcionario where deletado=0 and idFilial = @idFilial");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idFilial", idFilial);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        Funcionario objFuncionario = new Funcionario();
                        objFuncionario._IdFuncionario = (int)dr["idFuncionario"];
                        objFuncionario._IdCliente = (int)dr["idCliente"];
                        objFuncionario._Nome = (string)dr["nome"];
                        objFuncionario._Sobrenome = (string)dr["sobrenome"];
                        objFuncionario._DataNascimento = (DateTime)dr["dataNascimento"];
                        objFuncionario._Profissao = (string)dr["profissao"];
                        objFuncionario._Endereco = (string)dr["endereco"];
                        objFuncionario._Bairro = (string)dr["bairro"];
                        objFuncionario._Cidade = (string)dr["cidade"];
                        objFuncionario._RG = (string)dr["rg"];
                        objFuncionario._Cpf = (string)dr["cpf"];
                        objFuncionario._Foto = (string)dr["foto"];
                        objFuncionario._Estado = (string)dr["estado"];
                        objFuncionario._IdFilial = (int)dr["idFilial"];
                        objFuncionario._Funcao = (string)dr["funcao"];
                        objFuncionario._HoraEntrada = (string)dr["horaentrada"];
                        objFuncionario._HoraSaida = (string)dr["horasaida"];
                        objFuncionario._Imgtext = (string)dr["imgtext"];
                        objFuncionario._Status = (string)dr["status"];
                        ListaFuncionario.Add(objFuncionario);
                    }
                }
                else
                {
                    ListaFuncionario = null;
                }
                dr.Close();
                return ListaFuncionario;
            }
            catch (Exception)
            {

                throw;
            }

        }

        /// <summary>
        /// Método para buscar uma lista de todos o funcionarios de uma filial e turno
        /// </summary>
        /// <returns>Retorna uma lista de funcionários</returns>
        public IList<Funcionario> BuscarTodosFilialHora(int idFilial, string hora)
        {
            try
            {
                IList<Funcionario> ListaFuncionario = new List<Funcionario>();
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                //sql.Append("select * from funcionario where deletado=0 and status='ATIVO' and idFilial = @idFilial and @hora BETWEEN  horaentrada and horasaida");
                sql.Append("select * from funcionario where deletado=0 and status='ATIVO' and idFilial = @idFilial");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idFilial", idFilial);
                comando.Parameters.AddWithValue("@hora", hora);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        Funcionario objFuncionario = new Funcionario();
                        objFuncionario._IdFuncionario = (int)dr["idFuncionario"];
                        objFuncionario._IdCliente = (int)dr["idCliente"];
                        objFuncionario._Nome = (string)dr["nome"];
                        objFuncionario._Sobrenome = (string)dr["sobrenome"];
                        objFuncionario._DataNascimento = (DateTime)dr["dataNascimento"];
                        objFuncionario._Profissao = (string)dr["profissao"];
                        objFuncionario._Endereco = (string)dr["endereco"];
                        objFuncionario._Bairro = (string)dr["bairro"];
                        objFuncionario._Cidade = (string)dr["cidade"];
                        objFuncionario._RG = (string)dr["rg"];
                        objFuncionario._Cpf = (string)dr["cpf"];
                        objFuncionario._Foto = (string)dr["foto"];
                        objFuncionario._Estado = (string)dr["estado"];
                        objFuncionario._IdFilial = (int)dr["idFilial"];
                        objFuncionario._Funcao = (string)dr["funcao"];
                        objFuncionario._HoraEntrada = (string)dr["horaentrada"];
                        objFuncionario._HoraSaida = (string)dr["horasaida"];
                        objFuncionario._Imgtext = (string)dr["imgtext"];
                        objFuncionario._Status = (string)dr["status"];
                        ListaFuncionario.Add(objFuncionario);
                    }
                }
                else
                {
                    ListaFuncionario = null;
                }
                dr.Close();
                return ListaFuncionario;
            }
            catch (Exception)
            {

                throw;
            }

        }

        /// <summary>
        /// Método que busca uma lista de funcionários pelo nome
        /// </summary>
        /// <param name="objFilial">recebe o nome do funcionário como parámetro</param>
        /// <returns>retorna uma lista do tipo funcinário</returns>
        public IList<Funcionario> TodosFuncionarioNome(Filial objFilial, string nome)
        {
            try
            {
                IList<Funcionario> ListaFuncionario = new List<Funcionario>();
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("select * from funcionario where deletado=0 and  idFilial = @idFilial and nome Like @NomeFuncionario  ");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@NomeFuncionario", "%" + nome + "%");
                comando.Parameters.AddWithValue("@idFilial", objFilial._IdFilial);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        Funcionario objFuncionario = new Funcionario();
                        objFuncionario._IdFuncionario = (int)dr["idFuncionario"];
                        objFuncionario._IdCliente = (int)dr["idCliente"];
                        objFuncionario._Nome = (string)dr["nome"];
                        objFuncionario._Sobrenome = (string)dr["sobrenome"];
                        objFuncionario._DataNascimento = (DateTime)dr["dataNascimento"];
                        objFuncionario._Profissao = (string)dr["profissao"];
                        objFuncionario._Endereco = (string)dr["endereco"];
                        objFuncionario._Bairro = (string)dr["bairro"];
                        objFuncionario._Cidade = (string)dr["cidade"];
                        objFuncionario._RG = (string)dr["rg"];
                        objFuncionario._Cpf = (string)dr["cpf"];
                        objFuncionario._Foto = (string)dr["foto"];
                        objFuncionario._Estado = (string)dr["estado"];
                        objFuncionario._IdFilial = (int)dr["idFilial"];
                        objFuncionario._Funcao = (string)dr["funcao"];
                        objFuncionario._HoraEntrada = (string)dr["horaentrada"];
                        objFuncionario._HoraSaida = (string)dr["horasaida"];
                        objFuncionario._Imgtext = (string)dr["imgtext"];
                        objFuncionario._Status = (string)dr["status"];
                        ListaFuncionario.Add(objFuncionario);
                    }
                }
                else
                {
                    ListaFuncionario = null;
                }
                dr.Close();
                return ListaFuncionario;
            }
            catch (Exception)
            {

                throw;
            }

        }        

        /// <summary>
        /// Método que exclui um registro de funcionário
        /// </summary>
        /// <param name="idFuncionario">recebe o identificador único do funcionário</param>
        public void Excluir(int idFuncionario)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("update funcionario set deletado=1 where idfuncionario=@idfuncionario");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idFuncionario", idFuncionario);
                Conexao.Crud(comando);
            }
            catch (Exception)
            {

                throw;
            }

        }
        
    }
}
