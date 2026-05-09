using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Servidor.MODEL;
using System.Data;
using System.Data.SqlClient; 
using Npgsql;

namespace Servidor.DAO
{
    public class PrincipalDAO
    {
        StringBuilder sql = new StringBuilder();
        NpgsqlCommand comando = new NpgsqlCommand();

        /// <summary>
        /// Método para gavar paciente
        /// </summary>
        /// <param name="objPrincipal">recebe um objeto do tipo Paciente</param>
        public void GravarPrincipal(Principal objPrincipal)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();

                sql.Append("insert into principal(idCliente, idObjeto, idFilial, data, objeto, tipoPesquisa, nota, indicacao)");
                sql.Append("              values(@idCliente, @idObjeto, @idFilial, @data, @objeto, @tipoPesquisa, @nota, @indicacao)");

                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idCliente", objPrincipal._IdCliente);
                comando.Parameters.AddWithValue("@idFilial", objPrincipal._IdFilial);
                comando.Parameters.AddWithValue("@idObjeto", objPrincipal._IdObjeto);
                comando.Parameters.AddWithValue("@data", objPrincipal._Data);
                comando.Parameters.AddWithValue("@objeto", objPrincipal._Objeto);
                comando.Parameters.AddWithValue("@tipoPesquisa", objPrincipal._TipoPesquisa);
                comando.Parameters.AddWithValue("@nota", objPrincipal._Nota);
                comando.Parameters.AddWithValue("@indicacao", objPrincipal._Indicacao);
                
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
        /// <param name="objPrincipal">recebe um objeto do tipo Paciente</param>
        public void Alterar(Principal objPrincipal)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("update principal set idCliente=@idCliente, idObjeto=@idObjeto, data=@data, idFilial=@idFilial,");
                sql.Append(" objeto=@objeto, tipoPesquisa=@tipoPesquisa, nota=@nota, indicacao=@indicacao where idPrincipal=@idPrincipal ");

                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idCliente", objPrincipal._IdCliente);
                comando.Parameters.AddWithValue("@idFilial", objPrincipal._IdFilial);
                comando.Parameters.AddWithValue("@idObjeto", objPrincipal._IdObjeto);
                comando.Parameters.AddWithValue("@data", objPrincipal._Data);
                comando.Parameters.AddWithValue("@objeto", objPrincipal._Objeto);
                comando.Parameters.AddWithValue("@tipoPesquisa", objPrincipal._TipoPesquisa);
                comando.Parameters.AddWithValue("@nota", objPrincipal._Nota);
                comando.Parameters.AddWithValue("@idPrincipal", objPrincipal._IdPrincipal);
                comando.Parameters.AddWithValue("@indicacao", objPrincipal._Indicacao);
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
        /// <param name="IdPrincipal">recebe identificador único de paciente</param>
        /// <returns>retorna um objeto do tipo Paciente</returns>
        public Principal BuscarPeloID(int IdPrincipal)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("Select * from principal where idPrincipal  = @idPrincipal");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idPrincipal", IdPrincipal);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                Principal objPrincipal = new Principal();
                if (dr.HasRows)
                {           
                    dr.Read();
                    objPrincipal._IdPrincipal = (int)dr["idPrincipal"];
                    objPrincipal._IdCliente = (int)dr["idCliente"];
                    objPrincipal._IdObjeto = (int)dr["idObjeto"];
                    objPrincipal._IdFilial = (int)dr["idFilial"];
                    objPrincipal._Data = (DateTime)dr["data"];
                    objPrincipal._Objeto = (string)dr["objeto"];
                    objPrincipal._TipoPesquisa = (string)dr["tipoPesquisa"];
                    objPrincipal._Nota = (string)dr["nota"];
                    objPrincipal._Indicacao = (string)dr["indicacao"];
                }
                else
                {
                    objPrincipal = null;
                }
                dr.Close();
                return objPrincipal;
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
        public IList<Principal> BuscarTodos()
        {
            try
            {
                IList<Principal> ListaPrincipal = new List<Principal>();
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("select * from principal");
                comando.CommandText = sql.ToString();
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        Principal objPrincipal = new Principal();
                        objPrincipal._IdPrincipal = (int)dr["idPrincipal"];
                        objPrincipal._IdCliente = (int)dr["idCliente"];
                        objPrincipal._IdObjeto = (int)dr["idObjeto"];
                        objPrincipal._IdFilial = (int)dr["idFilial"];
                        objPrincipal._Data = (DateTime)dr["data"];
                        objPrincipal._Objeto = (string)dr["objeto"];
                        objPrincipal._TipoPesquisa = (string)dr["tipoPesquisa"];
                        objPrincipal._Nota = (string)dr["nota"];
                        objPrincipal._Indicacao = (string)dr["indicacao"];

                        ListaPrincipal.Add(objPrincipal);
                    }
                }
                else
                {
                    ListaPrincipal = null;
                }
                dr.Close();
                return ListaPrincipal;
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
        public IList<Principal> BuscarTodosPorFilial(int idCliente)
        {
            try
            {
                IList<Principal> ListaPrincipal = new List<Principal>();
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("select * from principal where idCliente=@idCliente");
                comando.CommandText = sql.ToString();
                comando.Parameters.AddWithValue("@idCliente", idCliente);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        Principal objPrincipal = new Principal();
                        objPrincipal._IdPrincipal = (int)dr["idPrincipal"];
                        objPrincipal._IdCliente = (int)dr["idCliente"];
                        objPrincipal._IdObjeto = (int)dr["idObjeto"];
                        objPrincipal._IdFilial = (int)dr["idFilial"];
                        objPrincipal._Data = (DateTime)dr["data"];
                        objPrincipal._Objeto = (string)dr["objeto"];
                        objPrincipal._TipoPesquisa = (string)dr["tipoPesquisa"];
                        objPrincipal._Nota = (string)dr["nota"];
                        objPrincipal._Indicacao = (string)dr["indicacao"];

                        ListaPrincipal.Add(objPrincipal);
                    }
                }
                else
                {
                    ListaPrincipal = null;
                }
                dr.Close();
                return ListaPrincipal;
            }
            catch (Exception)
            {

                throw;
            }

        }

        /// <summary>
        /// Método para buscar uma lista de filiais 
        /// com a soma das indicacoes positivas e negativas
        /// </summary>
        /// <param name="IdPrincipal">id da matriz</param>
        /// <returns>idFilial, sum(negativo), sum(positivo)</returns>
        public IList<SomaIndPosNeg> BuscarTodosFilialPorCliente(int idCliente, string ano)
        {
            try
            {
                IList<SomaIndPosNeg> listaResult = new List<SomaIndPosNeg>();
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("    SELECT idFilial,                                                ");
                sql.Append("   sum(case when indicacao = '1' then soma else 0 end) AS negativo,   ");
                sql.Append("   sum(case when indicacao = '2' then soma else 0 end) AS positivo    ");
                sql.Append("   FROM (                                                           ");
                sql.Append("    select idFilial                                                 ");
                sql.Append("         , indicacao                                                ");
                sql.Append("         , count(indicacao) as soma                                 ");
                sql.Append("    from principal                                                  ");                
                sql.Append("    where idCliente = "+idCliente+"                                    ");
                sql.Append("            and EXTRACT(year FROM data) = '"+ano+"'                      ");
                sql.Append("    group by indicacao, idFilial                                    ");
                sql.Append(" ) as nivelOne group by idFilial;                                   ");


                comando.CommandText = sql.ToString();
                //comando.Parameters.AddWithValue("@idCliente", idCliente);
                //comando.Parameters.AddWithValue("@ano", ano);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        SomaIndPosNeg obj = new SomaIndPosNeg();
                        obj._Id = (int)dr["idFilial"];
                        obj._Negativo = (decimal)dr["negativo"];
                        obj._Positivo = (decimal)dr["positivo"];
                        listaResult.Add(obj);
                    }
                }
                else
                {
                    listaResult = null;
                }
                dr.Close();
                return listaResult;
            }
            catch (Exception)
            {

                throw;
            }

        }


        /// <summary>
        /// Método para buscar uma lista de funcionarios
        /// com a soma de humor por tipo de humor ex:Bom
        /// somente do tipo Atemdente ou Caixa ou os dois
        /// </summary>
        /// <param name="IdPrincipal">id da matriz, ano vigente, objeto(atendente, caixa, todos)</param>
        /// <returns>idFilial, sum(negativo), sum(positivo)</returns>
        public IList<SomaHumorFunc> BuscaFuncPorFilialHumor(int idFilial, string ano, string objeto)
        {
            try
            {
                IList<SomaHumorFunc> listaResult = new List<SomaHumorFunc>();
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("    select idObjeto,                                                "); 
	            sql.Append("    nota as idHumor,                                                ");    
                sql.Append("    count(nota) as sumHumor                                         "); 
                sql.Append("    from                                                            ");
                sql.Append("    (SELECT * FROM principal where idFilial= "+ idFilial +" and   ");
                if (objeto == "Todos")                
                   sql.Append(" objeto in ('Atendente','Caixa')                                 ");
                else
                    sql.Append(" objeto = '"+objeto+"'                                               ");
                sql.Append("     and EXTRACT(year FROM data) = '"+ano+"'                                          ");                      
                sql.Append("     and tipoPesquisa = 'Humor') as NivelOne                        "); 
                sql.Append("     group by idObjeto, nota                                        ");


                comando.CommandText = sql.ToString();
                //comando.Parameters.AddWithValue("@idFilial", idFilial);
                //comando.Parameters.AddWithValue("@objeto", objeto);
                //comando.Parameters.AddWithValue("@ano", ano);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        SomaHumorFunc obj = new SomaHumorFunc();
                        obj._IdObjeto = dr["idObjeto"] == DBNull.Value ? 0 : (int)dr["idObjeto"];
                        obj._IdHumor = dr["idHumor"] == DBNull.Value ? 0 : Convert.ToInt32((string)dr["idHumor"]);
                        obj._SumHumor = dr["sumHumor"] == DBNull.Value ? 0 : (Int64)dr["sumHumor"];
                        listaResult.Add(obj);
                    }
                }
                else
                {
                    listaResult = null;
                }
                dr.Close();
                return listaResult;
            }
            catch (Exception)
            {

                throw;
            }

        }

        /// <summary>
        /// Método para buscar uma lista de resultados entre datas definidas pelo usuário
        /// com a soma de humor por tipo de humor de um funcioanrio ex:Bom
        /// somente do tipo Atemdente e Caixa
        /// </summary>
        /// <param name="IdPrincipal">id da matriz</param>
        /// <returns>idFilial, sum(negativo), sum(positivo)</returns>
        public IList<SomaHumorFunc> BuscaFuncPorFilialHumorBetween(int idFilial, string dtInicial, string dtFinal, int idFuncionario)
        {
            try
            {
                IList<SomaHumorFunc> listaResult = new List<SomaHumorFunc>();
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append(" select idObjeto, ");
                sql.Append(" nota as idHumor, ");
                sql.Append(" count(nota) as sumHumor ");
                sql.Append(" from ");
                sql.Append(" (SELECT * FROM principal where idFilial= "+idFilial+" and ");
                sql.Append("      principal.data between '"+dtInicial+"' and '"+dtFinal+ "'     and                  ");
                sql.Append(" objeto in ('Atendente','Caixa') and tipoPesquisa = 'Humor' and idObjeto = "+idFuncionario+") as NivelOne ");
                sql.Append(" group by idObjeto, nota");


                comando.CommandText = sql.ToString();
                //comando.Parameters.AddWithValue("@idFilial", idFilial);
                //comando.Parameters.AddWithValue("@dtInicial", dtInicial);
                //comando.Parameters.AddWithValue("@dtFinal", dtFinal);
                //comando.Parameters.AddWithValue("@idFuncionario", idFuncionario);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        SomaHumorFunc obj = new SomaHumorFunc();
                        obj._IdObjeto = dr["idObjeto"] == DBNull.Value ? 0 : (int)dr["idObjeto"];
                        obj._IdHumor = dr["idHumor"] == DBNull.Value ? 0 : Convert.ToInt32((string)dr["idHumor"]);
                        obj._SumHumor = dr["sumHumor"] == DBNull.Value ? 0 : (Int64)dr["sumHumor"];
                        listaResult.Add(obj);
                    }
                }
                else
                {
                    listaResult = null;
                }
                dr.Close();
                return listaResult;
            }
            catch (Exception)
            {

                throw;
            }

        }

        /// <summary>
        /// Método para buscar uma lista de funcionarios
        /// com a média de estrelas por mes    
        /// </summary>
        /// <param name="IdFilial">id da filial, ano(2015), TObeto(Atendente, Caixa)</param>
        /// <returns>idFuncionario, mes(1-12), media(ex:2.6)</returns>
        public IList<MediaMesEstrelaFunc> BuscaFuncPorMediaMesEstrela(int idFilial, string ano, string TObjeto)
        {
            try
            {
                IList<MediaMesEstrelaFunc> listaResult = new List<MediaMesEstrelaFunc>();
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append(" select nv2.id                                              ");
                sql.Append("     , nv2.mes                                              ");
                sql.Append("     ,round( AVG(CAST(nv2.nota AS decimal) ),1) as media    ");
                sql.Append(" from(                                                      ");
                sql.Append("      select  nv1.idObjeto as id                            ");
                sql.Append("           ,  EXTRACT(month from (nv1.data)) as mes        ");
                sql.Append("           ,  nv1.nota                                      ");       
                sql.Append("      from(                                                 ");
                sql.Append("           select * from principal                          ");
                sql.Append("           where EXTRACT(year FROM data) = "+ano+"                          ");
                sql.Append("               and idFilial = "+idFilial+"                     ");
                if (TObjeto != "Todos")
                    sql.Append("               and objeto = '"+TObjeto+"'                     ");
                sql.Append("               and tipoPesquisa = 'Estrela'                 ");
                sql.Append("          ) as NV1                                          ");
                sql.Append("      order by nv1.idObjeto, mes                            ");
                sql.Append("      ) as nv2                                              ");
                sql.Append(" group by nv2.id, nv2.mes                                   ");
                sql.Append(" order by nv2.mes                                           ");
                comando.CommandText = sql.ToString();
                //comando.Parameters.AddWithValue("@ano", ano);
                //comando.Parameters.AddWithValue("@idFilial", idFilial);
                //comando.Parameters.AddWithValue("@objeto", TObjeto);
                
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        MediaMesEstrelaFunc obj = new MediaMesEstrelaFunc();
                        obj._IdObjeto = dr["id"] == DBNull.Value ? 0 : (int)dr["id"];
                        var mes = dr["mes"];
                        obj._Mes = mes == DBNull.Value ? "0" : mes.ToString();
                        obj._Media = dr["media"] == DBNull.Value ? 0 : (decimal)dr["media"];
                        listaResult.Add(obj);
                    }
                }
                else
                {
                    listaResult = null;
                }
                dr.Close();
                return listaResult;
            }
            catch (Exception)
            {

                throw;
            }

        }

        /// <summary>
        /// Método para buscar uma lista de funcionarios
        /// com a média de estrelas por mes    
        /// </summary>
        /// <param name="IdFilial">id da filial, ano(2015), idFuncioanrio</param>
        /// <returns>idFuncionario, mes(1-12), media(ex:2.6)</returns>
        public IList<MediaMesEstrelaFunc> BuscaFuncPorMediaMesEstrela(int idFilial, string ano, int idFuncioanrio)
        {
            try
            {
                IList<MediaMesEstrelaFunc> listaResult = new List<MediaMesEstrelaFunc>();
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append(" select nv2.id                                              ");
                sql.Append("     , nv2.mes                                              ");
                sql.Append("     , round( AVG(CAST(nv2.nota AS decimal) ),1) as media   ");
                sql.Append(" from(                                                      ");
                sql.Append("      select  nv1.idObjeto as id                            ");
                sql.Append("           ,  EXTRACT(month from (nv1.data)) as mes         ");
                sql.Append("           ,  nv1.nota                                      ");
                sql.Append("      from(                                                 ");
                sql.Append("           select * from principal                          ");
                sql.Append("           where EXTRACT(year FROM data) = '"+ano+"'        ");
                sql.Append("               and idFilial = "+idFilial+"                  ");
                sql.Append("               and idObjeto = "+idFuncioanrio+"             ");
                sql.Append("               and tipoPesquisa = 'Estrela'                 ");
                sql.Append("          ) as NV1                                          ");
                sql.Append("      order by nv1.idObjeto, mes                            ");
                sql.Append("      ) as nv2                                              ");
                sql.Append(" group by nv2.id, nv2.mes                                   ");
                sql.Append(" order by nv2.mes                                           ");
                comando.CommandText = sql.ToString();
                //comando.Parameters.AddWithValue("@ano", ano);
                //comando.Parameters.AddWithValue("@idFilial", idFilial);
                //comando.Parameters.AddWithValue("@idFuncioanrio", idFuncioanrio);

                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        MediaMesEstrelaFunc obj = new MediaMesEstrelaFunc();
                        obj._IdObjeto = dr["id"] == DBNull.Value ? 0 : (int)dr["id"];
                        obj._Mes = dr["mes"] == DBNull.Value ? "0" : ((double)dr["mes"]).ToString();
                        obj._Media = dr["media"] == DBNull.Value ? 0 : (decimal)dr["media"];
                        listaResult.Add(obj);
                    }
                }
                else
                {
                    listaResult = null;
                }
                dr.Close();
                return listaResult;
            }
            catch (Exception)
            {

                throw;
            }

        }
        /// <summary>
        /// Método para buscar dados de um funcionario entre datas
        /// determinadas pelo usuario com a média de estrelas por mes    
        /// </summary>
        /// <param name="IdFilial">id da filial, data inicial(dtInicial), data final(dtFinal),
        /// TObeto(Atendente, Caixa), id do funcionario</param>
        /// <returns>idFuncionario, mes(1-12), media(ex:2.6)?</returns>
        public IList<MediaMesEstrelaFunc> BuscaPorFuncMediaMesEstrela(int idFilial, string dtInicial, string dtFinal, string TObjeto, int idFuncionario)
        {
            try
            {
                IList<MediaMesEstrelaFunc> listaResult = new List<MediaMesEstrelaFunc>();
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append(" select nv2.id                                                  ");
                sql.Append("     , nv2.mes                                                  ");
                sql.Append("     , round( AVG(CAST(nv2.nota AS decimal) ),1) as media     ");
                sql.Append(" from(                                                          ");
                sql.Append("      select  nv1.idObjeto as id                                ");
                sql.Append("           ,  EXTRACT(month from (nv1.data)) as mes             ");
                sql.Append("           ,  nv1.nota                                          ");
                sql.Append("      from(                                                     ");
                sql.Append("           select * from principal                              ");
                sql.Append("           where principal.data between '"+dtInicial+"' and '"+dtFinal+ "'");
                sql.Append("               and idFilial = "+idFilial+"                         ");
                sql.Append("               and objeto = '"+TObjeto+"'                             ");
                sql.Append("               and tipoPesquisa = 'Estrela'                     ");
                sql.Append("               and idObjeto = "+idFuncionario+"                    ");
                sql.Append("          ) as NV1                                              ");
                sql.Append("      order by nv1.idObjeto, mes                                ");
                sql.Append("      ) as nv2                                                  ");
                sql.Append(" group by nv2.id, nv2.mes                                       ");
                sql.Append(" order by nv2.mes                                               ");
                comando.CommandText = sql.ToString();
                //comando.Parameters.AddWithValue("@dtInicial", dtInicial);
                //comando.Parameters.AddWithValue("@dtFinal", dtFinal);
                //comando.Parameters.AddWithValue("@idFilial", idFilial);
                //comando.Parameters.AddWithValue("@objeto", TObjeto);
                //comando.Parameters.AddWithValue("@idFuncionario", idFuncionario);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        MediaMesEstrelaFunc obj = new MediaMesEstrelaFunc();
                        obj._IdObjeto = dr["id"] == DBNull.Value ? 0 : (int)dr["id"];
                        obj._Mes = dr["mes"] == DBNull.Value ? "0" : ((double)dr["mes"]).ToString();
                        obj._Media = dr["media"] == DBNull.Value ? 0 : (decimal)dr["media"];
                        listaResult.Add(obj);
                    }
                }
                else
                {
                    listaResult = null;
                }
                dr.Close();
                return listaResult;
            }
            catch (Exception)
            {

                throw;
            }

        }

        /// <summary>
        /// Método para buscar dados de um funcionario entre datas
        /// determinadas pelo usuario com a soma das indicações     
        /// </summary>
        /// <param name="IdFilial">id da filial, data inicial(dtInicial), data final(dtFinal),
        ///  id do funcionario</param>
        /// <returns>idFuncionario, sum(positivo), sum(negativo)°</returns>
        public SumIndicaPorFunc BuscaSumIndicaPorFunc(int idFilial, string dtInicial, string dtFinal, int idFuncionario)
        {
            try
            {
                
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append(" select idobjeto, sum(negativo) as negativo, sum(positivo) as positivo              ");           
                sql.Append("    from	(                                                                       ");
	            sql.Append("        select  idobjeto, data	                                                    ");
		        sql.Append("            , sum(case when indicacao = '1' then 1 else 0 end) AS negativo          ");
		        sql.Append("            , sum(case when indicacao = '2' then 1 else 0 end) AS positivo          ");
	            sql.Append("            from (                                                                  ");
		        sql.Append("            select idObjeto, data,  indicacao                                       ");
		        sql.Append("            from principal                                                          ");
                sql.Append("            where principal.data between '" + dtInicial + "' and '" + dtFinal + "'  ");
                sql.Append("                and idFilial = "+idFilial+"                                            ");
                sql.Append("                and idObjeto = "+idFuncionario+"                                       ");
			    sql.Append("                group by idObjeto, data,  indicacao                                 ");
			    sql.Append("                ) as nv1                                                            ");
	            sql.Append("        group by  idobjeto, data                                                    ");
                sql.Append("        )nv2                                                                        ");
                sql.Append("    group by  idobjeto                                                              ");
                
                
                comando.CommandText = sql.ToString();
                //comando.Parameters.AddWithValue("@dtInicial", dtInicial);
                //comando.Parameters.AddWithValue("@dtFinal", dtFinal);
                //comando.Parameters.AddWithValue("@idFilial", idFilial);                
                //comando.Parameters.AddWithValue("@idFuncionario", idFuncionario);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                SumIndicaPorFunc obj = new SumIndicaPorFunc();
                if (dr.HasRows)
                {
                    dr.Read();

                    obj.idFuncionario = dr["idObjeto"] == DBNull.Value ? 0 : (int)dr["idObjeto"];
                    obj.positivo = dr["positivo"] == DBNull.Value ? 0 : Convert.ToDecimal((Int64)dr["positivo"]);
                    obj.negativo = dr["negativo"] == DBNull.Value ? 0 : Convert.ToDecimal((Int64)dr["negativo"]);

                }
                else
                {
                    obj = null;
                }
                dr.Close();
                return obj;
            }
            catch (Exception)
            {
               
                throw;
            }

        }

        /// <summary>
        /// Método para buscar dados de relacionados nas pesquisas de um funcionario entre datas
        /// determinadas pelo usuario com a soma das indicações por mes    
        /// </summary>
        /// <param name="IdFilial">id da filial, data inicial(dtInicial), data final(dtFinal),
        ///  id do funcionario</param>
        /// <returns>idFuncionario, sum(positivo), sum(negativo)</returns>
        public IList<SumIndicaPorFunc> BuscaSumIndicaRelacionaPorFunc(int idFilial, string dtInicial, string dtFinal, int idFuncionario)
        {
            try
            {
                IList<SumIndicaPorFunc> Lista = new List<SumIndicaPorFunc>();
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append("  select idObjeto                                                                   ");    
                sql.Append("           , sum(case when indicacao = '1' then 1 else 0 end) AS negativo           ");     
                sql.Append("           , sum(case when indicacao = '2' then 1 else 0 end) AS positivo           ");
                sql.Append("  from( select idObjeto, data, indicacao                                            ");
                sql.Append("        from( select *                                                              ");
                sql.Append("              from principal                                                        ");
                sql.Append("              where data in ( select distinct data                                  ");
                sql.Append("                              from principal                                        ");
                sql.Append("                              where  idFilial = "+idFilial+"    		                ");
                sql.Append("                              and data between '" + dtInicial + "' and '" + dtFinal + "'");                
                sql.Append("                               and idObjeto = "+idFuncionario+")                       ");
                sql.Append("             and idObjeto <> "+idFuncionario+"                                         ");
                sql.Append("             and objeto <> 'Filial'                                                 ");
                sql.Append("             and objeto <> (select funcao from funcionario                          ");
                sql.Append("                             where idfuncionario = "+idFuncionario+") ) as dd          ");                                                        
                sql.Append("             group by idObjeto, data, indicacao                                     ");
                sql.Append("  ) as ff group by idObjeto                                                         ");

                comando.CommandText = sql.ToString();
                //comando.Parameters.AddWithValue("@dtInicial", dtInicial);
                //comando.Parameters.AddWithValue("@dtFinal", dtFinal);
                //comando.Parameters.AddWithValue("@idFilial", idFilial);
                //comando.Parameters.AddWithValue("@idFuncionario", idFuncionario);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        SumIndicaPorFunc obj = new SumIndicaPorFunc();
                        obj.idFuncionario = dr["idObjeto"] == DBNull.Value ? 0 : (int)dr["idObjeto"];
                        obj.positivo = dr["positivo"] == DBNull.Value ? 0 : Convert.ToDecimal((Int64)dr["positivo"]);
                        obj.negativo = dr["negativo"] == DBNull.Value ? 0 : Convert.ToDecimal((Int64)dr["negativo"]);
                        Lista.Add(obj);
                    }
                }
                else
                {
                    Lista = null;
                }
                dr.Close();
                return Lista;
            }
            catch (Exception)
            {

                throw;
            }

        }

        /// <summary>
        /// Método para buscar dados de um funcionario 
        ///  com a média de estrelas   
        /// </summary>
        /// <param name="IdFilial">id da filial, id do funcionario</param>
        /// <returns>MediaEstrelas</returns>
        public string BuscaMediaEstrelaFunc(int idFilial, int idFuncionario)
        {
            try
            {

                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append(" SELECT round( avg(CAST(nota AS decimal)) , 1) as MediaEstrelas          ");
                sql.Append(" FROM principal                                                          ");
                sql.Append("     where idFilial= "+idFilial+"                                                  ");
                sql.Append("          and tipoPesquisa = 'Estrela'                                          ");
                sql.Append("           and idObjeto = "+idFuncionario+"                                        ");
                

                comando.CommandText = sql.ToString();                
                //comando.Parameters.AddWithValue("@idFilial", idFilial);
                //comando.Parameters.AddWithValue("@idFuncionario", idFuncionario);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                string MediaEstrelas;
                if (dr.HasRows)
                {
                    dr.Read();
                    if (dr["MediaEstrelas"] is DBNull)
                        MediaEstrelas = "0";
                    else
                        MediaEstrelas = ((decimal)dr["MediaEstrelas"]).ToString();                    
                }
                else
                    MediaEstrelas = null;
                
                dr.Close();
                return MediaEstrelas;
            }
            catch (Exception)
            {

                throw;
            }

        }

        /// <summary>
        /// Método para buscar media mensal de indicacao de uma filial     
        /// </summary>
        /// <param name="IdFilial">id da filial, ano</param>
        /// <returns>idfilial, mes, sum(positivo), sum(negativo)</returns>
        public IList<MediaIndicaFilialMes> BuscaIndicaFilialMes(int idFilial, string ano)
        {
            try
            {
                IList<MediaIndicaFilialMes> objlista = new List<MediaIndicaFilialMes>();
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append(" select nvl1.idObjeto,                                          ");
                sql.Append("  EXTRACT(month from (nvl1.data)) as mes,                       ");
                sql.Append("  sum(case when indicacao = '1' then 1 else 0 end) AS negativo,   ");
                sql.Append("  sum(case when indicacao = '2' then 1 else 0 end) AS positivo    ");
                sql.Append(" from (                                                         ");
                sql.Append(" 		SELECT * FROM principal                                 ");
                sql.Append("         where idFilial= "+idFilial+"                              ");
                sql.Append("         and objeto = 'Filial'                                  ");
                sql.Append("         and EXTRACT(year FROM data) = '"+ano+"'                                  ");
                sql.Append("         order by data                                          ");
                sql.Append("         ) as nvl1                                              ");
                sql.Append(" group by idObjeto, mes                                         ");               

                comando.CommandText = sql.ToString();
                //comando.Parameters.AddWithValue("@idFilial", idFilial);
                //comando.Parameters.AddWithValue("@ano", ano);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        MediaIndicaFilialMes obj = new MediaIndicaFilialMes();
                        obj._IdFilial = (int)dr["idObjeto"];
                        //obj._Mes = Convert.ToInt32((double)dr["mes"]);
                        var mes = dr["mes"];
                        obj._Mes = mes == DBNull.Value ? 0 : Convert.ToInt32(mes);
                        obj._Positivo = dr["positivo"] == DBNull.Value ? 0 : Convert.ToInt32((Int64)dr["positivo"]);
                        obj._Negativo = dr["negativo"] == DBNull.Value ? 0 : Convert.ToInt32((Int64)dr["negativo"]);
                        objlista.Add(obj);
                    }
                }
                else
                {
                    objlista = null;
                }
                dr.Close();
                return objlista;
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        /// <summary>
        /// Método para buscar dados de uma filial, com os 4 humor em porcentagem e media de estrelas    
        /// </summary>
        /// <param name="IdFilial">id da filial, ano</param>
        /// <returns>%: pessimo, mau, bom, otimo, estrelas</returns>
        public MediaHumorFilialAno BuscaSumIndicaPorFunc(int idFilial, string ano)
        {
            try
            {
                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append(" select                                                                 ");
                sql.Append(" round((nvl2.pessimo * 100 / nvl2.total),0) as pessimo,                 ");
                sql.Append(" round((nvl2.mau * 100 / nvl2.total),0) as mau,                         ");
                sql.Append(" round((nvl2.bom * 100 / nvl2.total),0) as bom,                         ");
                sql.Append(" round((nvl2.otimo * 100 / nvl2.total),0) as otimo,                     ");
                sql.Append(" round((SELECT avg(CAST(nota AS decimal)) as estrelas                   ");
                sql.Append(" 			FROM principal                                              ");
                sql.Append(" 			where idFilial= "+idFilial+"                                   ");
                sql.Append(" 			and tipoPesquisa = 'Estrela'                                ");
                //sql.Append(" 			and EXTRACT(year FROM data) = @ano                          ");
                sql.Append(" 			    ) * 10 *2 ,1) as estrela                                ");                            
                sql.Append(" from(                                                                  ");
                sql.Append(" 	select                                                              ");
                sql.Append(" 	 sum(case when nvl1.nota = '1' then 1 else 0 end) AS pessimo,       ");
                sql.Append(" 	 sum(case when nvl1.nota = '2' then 1 else 0 end) AS mau,           ");
                sql.Append(" 	 sum(case when nvl1.nota = '3' then 1 else 0 end) AS bom,           ");
                sql.Append(" 	 sum(case when nvl1.nota = '4' then 1 else 0 end) AS otimo,         ");
                sql.Append(" 	 count(nvl1.nota) as total                                          ");
                sql.Append(" 	from (                                                              ");
                sql.Append(" 			SELECT *                                                    ");
                sql.Append(" 			FROM principal                                              ");
                sql.Append(" 			where idFilial= "+idFilial+"                                   ");
                sql.Append(" 			and tipoPesquisa = 'Humor'                                  ");
                //sql.Append(" 			and EXTRACT(year FROM data) = @ano                          ");
                sql.Append(" 		   ) as nvl1                                                    ");
                sql.Append("      )nvl2      												        ");
                

                comando.CommandText = sql.ToString();
                
                //comando.Parameters.AddWithValue("@idFilial", idFilial);
                //comando.Parameters.AddWithValue("@ano", ano);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                MediaHumorFilialAno obj = new MediaHumorFilialAno();
                if (dr.HasRows)
                {
                    dr.Read();
                    obj.bom = dr["bom"] == DBNull.Value ? 0 : (decimal)dr["bom"];
                    obj.mau = dr["mau"] == DBNull.Value ? 0 : (decimal)dr["mau"];
                    obj.otimo = dr["otimo"] == DBNull.Value ? 0 : (decimal)dr["otimo"];
                    obj.pessimo = dr["pessimo"] == DBNull.Value ? 0 : (decimal)dr["pessimo"];
                    obj.estrela = dr["estrela"] == DBNull.Value ? 0 : (decimal)dr["estrela"];
                }
                else
                {
                    obj = null;
                }
                dr.Close();
                return obj;
            }
            catch (Exception)
            {

                throw;
            }

        }

        /// <summary>
        /// Método para buscar dados das filiais por cliente, com os 4 humor em porcentagem e media de estrelas    
        /// </summary>
        /// <param name="IdFilial">id da filial, ano</param>
        /// <returns>%: pessimo, mau, bom, otimo, estrelas</returns>
        public IList<MediaHumorFilialAno> BuscaHumorFilialporCliente(int idMatriz, string ano)
        {
            try
            {

                sql.Remove(0, sql.Length);
                comando.Parameters.Clear();
                sql.Append(" select    idFilial,                                                        ");
                sql.Append(" round((nvl2.pessimo * 100 / nvl2.total),0) as pessimo,                     ");
                sql.Append(" round((nvl2.mau * 100 / nvl2.total),0) as mau,                             ");
                sql.Append(" round((nvl2.bom * 100 / nvl2.total),0) as bom,                             ");
                sql.Append(" round((nvl2.otimo * 100 / nvl2.total),0) as otimo,                         ");
                sql.Append(" round((SELECT avg(CAST(nota AS decimal)) as estrelas                       ");
                sql.Append(" 			FROM principal                                                  ");
                sql.Append(" 			where idFilial=   nvl2.idFilial                                 ");
                sql.Append(" 			and tipoPesquisa = 'Estrela'                                    ");
                //sql.Append(" 			and EXTRACT(year FROM data) = @ano                              ");
                sql.Append(" 			    ) * 10 *2 ,1) as estrela                                    ");
                sql.Append(" from(                                                                      ");
                sql.Append(" 	select   idFilial,                                                      ");
                sql.Append(" 	 sum(case when nvl1.nota = '1' then 1 else 0 end) AS pessimo,           ");
                sql.Append(" 	 sum(case when nvl1.nota = '2' then 1 else 0 end) AS mau,               ");
                sql.Append(" 	 sum(case when nvl1.nota = '3' then 1 else 0 end) AS bom,               ");
                sql.Append(" 	 sum(case when nvl1.nota = '4' then 1 else 0 end) AS otimo,             ");
                sql.Append(" 	 count(nvl1.nota) as total                                              ");
                sql.Append(" 	from (                                                                  ");
                sql.Append(" 			SELECT *                                                        ");
                sql.Append(" 			FROM principal                                                  ");
                sql.Append(" 			where idCliente= "+idMatriz+"                                      ");
                sql.Append(" 			and tipoPesquisa = 'Humor'                                      ");
                //sql.Append(" 			and EXTRACT(year FROM data) = @ano                              ");
                sql.Append(" 		   ) as nvl1    group by idFilial                                   ");
                sql.Append("      )nvl2      												            ");


                comando.CommandText = sql.ToString();

                //comando.Parameters.AddWithValue("@idMatriz", idMatriz);
                //comando.Parameters.AddWithValue("@ano", ano);
                NpgsqlDataReader dr = Conexao.Selecionar(comando);
                IList<MediaHumorFilialAno> Lista = new List<MediaHumorFilialAno>();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        MediaHumorFilialAno obj = new MediaHumorFilialAno();
                        obj.bom = dr["bom"] == DBNull.Value ? 0 : (decimal)dr["bom"];
                        obj.mau = dr["mau"] == DBNull.Value ? 0 : (decimal)dr["mau"];
                        obj.otimo = dr["otimo"] == DBNull.Value ? 0 : (decimal)dr["otimo"];
                        obj.pessimo = dr["pessimo"] == DBNull.Value ? 0 : (decimal)dr["pessimo"];
                        obj.estrela = dr["estrela"] == DBNull.Value ? 0 : (decimal)dr["estrela"];
                        obj.idFilial = dr["idFilial"] == DBNull.Value ? 0 : (int)dr["idFilial"];
                        Lista.Add(obj);
                    }
                }
                else
                {
                    Lista = null;
                }
                dr.Close();
                
                return Lista;
            }
            catch (Exception)
            {

                throw;
            }

        }
    }
}

//select nv2.id
//     , nv2.mes
//     , truncate(sum(nv2.nota) / count(nv2.nota),1) as media
//from(
//    select  nv1.idObjeto as id 
//         ,	MONTH(nv1.data) as mes
//         ,	nv1.nota        
//    from(
//        select * from principal 
//        where principal.data between '2015-02-01' and '2015-03-30' 
//            and idFilial = 10 
//            and objeto = 'Atendente' 
//            and tipoPesquisa = 'Estrela'
//            and idObjeto = 1
//        ) as NV1
//    order by nv1.idObjeto, mes
//    ) as nv2
//group by nv2.id, nv2.mes
//order by nv2.mes


//select idObjeto, sum(negativo) as negativo, sum(positivo) as positivo
//From(
//    select idObjeto
//         , sum(case when indicacao = 1 then indicacao else 0 end) AS negativo
//         , sum(case when indicacao = 2 then indicacao else 0 end) AS positivo	 
//    from principal 
//    where principal.data between '2015-02-01' and '2015-03-30' 
//                and idFilial = 10              
//                and tipoPesquisa = 'SimNao'
//                and idObjeto = 10
//    group by idObjeto,indicacao ) as aa
//group by idObjeto

//selecionar relacao relacionados as pesquisas delegate um funcionario
//select idObjeto                                                                 
//          , sum(case when indicacao = 1 then 1 else 0 end) AS negativo            
//          , sum(case when indicacao = 2 then 1 else 0 end) AS positivo 
//from(
//    select idObjeto, data, indicacao
//    from( select *     
//          from principal
//          where data in ( select distinct data
//                          from principal                                                           
//                          where  idFilial = 34								
//                             and idObjeto = 15) 
//           and idObjeto <> 15
//           and objeto <> 'Filial') as dd 
//) as ff group by idObjeto

// BUSCAR LISTA DE FILIAIS POR MATRIZ COM HUMOR E MEDIA DE ESTRELAS
//select    idFilial,                                                     
//round((nvl2.pessimo * 100 / nvl2.total),0) as pessimo,         
//round((nvl2.mau * 100 / nvl2.total),0) as mau,                 
//round((nvl2.bom * 100 / nvl2.total),0) as bom,                 
//round((nvl2.otimo * 100 / nvl2.total),0) as otimo,             
//round((SELECT avg(nota) as estrelas                                  
//            FROM principal                               
//            where idFilial=   nvl2.idFilial                         
//            and tipoPesquisa = 'Estrela'                        
//            and year(data) = '2015'  ) * 10 *2 ,1) as estrela          
//from(                                                          
//    select   idFilial,                                                   
//     sum(case when nvl1.nota = 1 then 1 else 0 end) AS pessimo, 
//     sum(case when nvl1.nota = 2 then 1 else 0 end) AS mau,     
//     sum(case when nvl1.nota = 3 then 1 else 0 end) AS bom,     
//     sum(case when nvl1.nota = 4 then 1 else 0 end) AS otimo,   
//     count(nvl1.nota) as total                                  
//    from (                                                      
//            SELECT *                                            
//            FROM principal                               
//            where idCliente= 14                           
//            and tipoPesquisa = 'Humor'                          
//            and year(data) = '2015'                               
//           ) as nvl1    group by idFilial                                         
//     )nvl2 