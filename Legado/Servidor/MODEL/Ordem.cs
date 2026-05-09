using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servidor.MODEL
{
    public class Ordem
    {
        private int idOrdem;

        private string definicao;

        private int sequencia;

        private int idFilial;

        private int idPergunta;

        private string tipoAvalia;

        private string ativo;

        private string objeto;

        
        //private Funcionario m_funcionario;        

        //private Filial m_filial;       

        private Pergunta m_pergunta;        

        //Cliente ObjCliente;
        public Ordem()
        {
            //m_funcionario = new Funcionario();
            //m_filial = new Filial(ObjCliente);
            m_pergunta = new Pergunta();
        }

        //======================================================

        //public Funcionario _Funcionario
        //{
        //    get { return m_funcionario; }
        //    set { m_funcionario = value; }
        //}

        //public Filial _Filial
        //{
        //    get { return m_filial; }
        //    set { m_filial = value; }
        //}

        public Pergunta _Pergunta
        {
            get { return m_pergunta; }
            set { m_pergunta = value; }
        }

        public string _TipoAvalia
        {
            get { return tipoAvalia; }
            set { tipoAvalia = value; }
        }

        public string _Objeto
        {
            get { return objeto; }
            set { objeto = value; }
        }

        public int _IdPergunta
        {
            get { return idPergunta; }
            set { idPergunta = value; }
        }

        public int _IdFilial
        {
            get { return idFilial; }
            set { idFilial = value; }
        }

        public int _Sequencia
        {
            get { return sequencia; }
            set { sequencia = value; }
        }

        public string _Definicao
        {
            get { return definicao; }
            set { definicao = value; }
        }

        public int _IdOrdem
        {
            get { return idOrdem; }
            set { idOrdem = value; }
        }

        public string _Ativo
        {
            get { return ativo; }
            set { ativo = value; }
        }
    }
}
