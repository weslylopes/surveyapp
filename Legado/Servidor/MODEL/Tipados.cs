using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servidor.MODEL
{
    /// <summary>
    /// Classe para guardar id, e somas de indicacoes, positivas e nagativas
    /// do grafico de procentagem de indicacoes Positivas e nagativas de rede de lojas
    /// </summary>
    public class SomaIndPosNeg
    {
        /// <summary>
        /// id da filial
        /// </summary>
        private int id;
        /// <summary>
        /// soma de indicacoes positivas na filial
        /// </summary>
        private decimal positivo;
        /// <summary>
        /// soma de indicacoes negativas na filial
        /// </summary>
        private decimal negativo;

        public decimal _Negativo
        {
            get { return negativo; }
            set { negativo = value; }
        }

        public decimal _Positivo
        {
            get { return positivo; }
            set { positivo = value; }
        }

        public int _Id
        {
            get { return id; }
            set { id = value; }
        }
    }
    /// <summary>
    /// Classe que busca lista de funcionarios por filial e as somas da satisfacao(humor)
    /// </summary>
    public class SomaHumorFunc
    {

        private int idObjeto;

        private int idHumor;

        private Int64 sumHumor;
        /// <summary>
        /// Soma de humor do mesmo tipo ex:Bom
        /// </summary>
        public Int64 _SumHumor
        {
            get { return sumHumor; }
            set { sumHumor = value; }
        }
        /// <summary>
        /// identificacao do humor
        /// </summary>
        public int _IdHumor
        {
            get { return idHumor; }
            set { idHumor = value; }
        }
        /// <summary>
        /// identificador do funcionario
        /// </summary>
        public int _IdObjeto
        {
            get { return idObjeto; }
            set { idObjeto = value; }
        }
        
    }

    /// <summary>
    /// Classe de média de estrelas por mes de cada funcionario
    /// </summary>
    public class MediaMesEstrelaFunc
    {
        private int idObjeto;

        private string mes;

        private decimal media;

        public decimal _Media
        {
            get { return media; }
            set { media = value; }
        }

        public string _Mes
        {
            get { return mes; }
            set { mes = value; }
        }

        public int _IdObjeto
        {
            get { return idObjeto; }
            set { idObjeto = value; }
        }
    }

    /// <summary>
    /// classe para auxiliar na construcao de listas serializadas JSON
    /// </summary>
    public class ChartEx
    {
        public string name { get; set; }
        public List<Decimal> data { get; set; }
        public List<string> mes { get; set; }
    }

    /// <summary>
    /// classe para auxiliar na construcao de listas serializadas JSON de graficos linear de indicacao
    /// </summary>
    public class ChartExLinear
    {
        public string name { get; set; }
        public List<Decimal> dataPos { get; set; }
        public List<Decimal> dataNeg { get; set; }
        public List<string> mes { get; set; }
    }

    
    /// <summary>
    /// classe para auxiliar na construcao de listas serializadas JSON
    /// </summary>
    public class SumIndicaPorFunc
    {
        public Funcionario funcionario { get; set; }
        public int idFuncionario { get; set; }
        public decimal positivo { get; set; }
        public decimal negativo { get; set; }
    }

    /// <summary>
    /// classe que auxilia ns dados de indicacoa da filial
    /// </summary>
    public class MediaIndicaFilialMes
    {
        private int idFilial;
        private int mes;
        private int positivo;
        private int negativo;

        public int _Negativo
        {
          get { return negativo; }
          set { negativo = value; }
        }

        public int _Positivo
        {
          get { return positivo; }
          set { positivo = value; }
        }
        public int _Mes
        {
          get { return mes; }
          set { mes = value; }
        }

        public int _IdFilial
        {
          get { return idFilial; }
          set { idFilial = value; }
        }
    }

    /// <summary>
    /// Classe que auxilia media de humor da fifial no mes
    /// </summary>
    public class MediaHumorFilialAno
    {
        public decimal pessimo { get; set; }
        public decimal mau { get; set; }
        public decimal bom { get; set; }
        public decimal otimo { get; set; }
        public decimal estrela { get; set; }
        public int idFilial { get; set; }
    }

   
}
