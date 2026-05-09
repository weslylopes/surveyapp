using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servidor.MODEL
{
    public class Principal
    {
        private int idPrincipal;

        private int idCliente;

        private int idFilial;
        
        private int idObjeto;

        private DateTime data;

        private string objeto;

        private string tipoPesquisa;

        private string nota;

        private string indicacao;

        public string _Indicacao
        {
            get { return indicacao; }
            set { indicacao = value; }
        }

        public int _IdPrincipal { get { return idPrincipal; } set { idPrincipal = value; } }

        public int _IdCliente { get { return idCliente; } set { idCliente = value; } }
        
        public int _IdFilial  { get { return idFilial; }  set { idFilial = value; } }

        public int _IdObjeto { get { return idObjeto; } set { idObjeto = value; } }

        public DateTime _Data { get { return data; } set { data = value; } }

        public string _Objeto { get { return objeto; } set { objeto = value; } }

        public string _TipoPesquisa { get { return tipoPesquisa; } set { tipoPesquisa = value; } }

        public string _Nota { get { return nota; } set { nota = value; } }

        

    }
}
