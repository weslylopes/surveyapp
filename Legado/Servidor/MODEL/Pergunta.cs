using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servidor.MODEL
{
    public class Pergunta
    {
        private int idPergunta;

        private string html;

        private string descricao;

        //private int idFuncionario;

        private int idFilial;

        public int _IdFilial
        {
            get { return idFilial; }
            set { idFilial = value; }
        }

        public string _Descricao
        {
            get { return descricao; }
            set { descricao = value; }
        }

        public string _Html
        {
            get { return html; }
            set { html = value; }
        }

        public int _IdPergunta
        {
            get { return idPergunta; }
            set { idPergunta = value; }
        }
    }
}
