using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servidor.MODEL
{
    public class Funcao
    {
        public int _IdFuncao { get; set; }

        public int _IdFilial { get; set; }

        public int _IdCliente { get; set; }

        public string _Nome { get; set; }

        public bool _Inativo { get; set; }
    }
}
