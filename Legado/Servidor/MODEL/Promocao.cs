using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servidor.MODEL
{
    public class Promocao
    {
        private int idPromocao;

        private string telefone;

        private DateTime data;

        private int idFilial;

        private int idCliente;

        public int _IdCliente
        {
            get { return idCliente; }
            set { idCliente = value; }
        }

        public int _IdFilial
        {
            get { return idFilial; }
            set { idFilial = value; }
        }

        public DateTime _Data
        {
            get { return data; }
            set { data = value; }
        }

        public string _Telefone
        {
            get { return telefone; }
            set { telefone = value; }
        }

        protected int _IdPromocao
        {
            get { return idPromocao; }
            set { idPromocao = value; }
        }
    }
}
