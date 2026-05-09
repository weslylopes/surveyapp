using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servidor.MODEL
{
    public class MLogin
    {
        private int idLogin;

        private string loginNome;

        private string senha;

        private string tipoAcesso;

        private int idAvalia;

        private int? idFilial;

        private int? idCliente;

        //================================================
        /// <summary>
        /// ID dae uma filial ou empresa
        /// </summary>
        public int? _IdFilial
        {
            get { return idFilial; }
            set { idFilial = value; }
        }

        public int? _IdCliente
        {
            get { return idCliente; }
            set { idCliente = value; }
        }
        
        /// <summary>
        /// ???????
        /// </summary>
        public int _IdAvalia
        {
            get { return idAvalia; }
            set { idAvalia = value; }
        }

        /// <summary>
        /// tipo de acesso ex: matrix, filial, modo avaliacao, developer
        /// </summary>
        public string _TipoAcesso
        {
            get { return tipoAcesso; }
            set { tipoAcesso = value; }
        }

        /// <summary>
        /// senha de acesso
        /// </summary>
        public string _Senha
        {
            get { return senha; }
            set { senha = value; }
        }

        /// <summary>
        /// login de acesso
        /// </summary>
        public string _LoginNome
        {
            get { return loginNome; }
            set { loginNome = value; }
        }

        /// <summary>
        /// identificador único de login
        /// </summary>
        public int _IdLogin
        {
            get { return idLogin; }
            set { idLogin = value; }
        }
    }
}
