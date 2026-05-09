using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servidor.MODEL
{
    public class Filial
    {
        /// <summary>
        /// Identificador único do sistema para funcionario.
        /// </summary>
        private int idFilial;

        /// <summary>
        /// Nome completo do profissional de saúde.
        /// </summary>
        private string razaoSocial;

        /// <summary>
        /// Nome completo do profissional de saúde.
        /// </summary>
        private string nomeFantasia;

        /// <summary>
        /// Descrição da profissão do profissional de saúde.
        /// </summary>
        private string ramoAtividade;

        /// <summary>
        /// Endereco completo do paciente, com logradouro, número e bairro.
        /// </summary>
        private string endereco;

        /// <summary>
        /// Nome do bairro de residência do funcionário.
        /// </summary>
        private string bairro;

        /// <summary>
        /// Nome completo da cidade do profissional de saúde.
        /// </summary>
        private string cidade;

        /// <summary>
        /// Nome de autenticação do usuário.
        /// </summary>
        private string login;

        /// <summary>
        /// Senha definida pelo usuário.
        /// </summary>
        private string senha;

        /// <summary>
        /// Número do RG do funcionário.
        /// </summary>
        private string rg;

        /// <summary>
        /// Número do cpf do funcionário.
        /// </summary>
        private string cpf_cnpj;

        /// <summary>
        /// Data de nascimento do funcionário.
        /// </summary>
        private DateTime dataCadastro;
        
        private Cliente m_Cliente;

        private string status;

        private string numero;

        private string estado;

        private string terminal;

        private string fonte;

        private string loopimport;

        private string loopexport;

        private string timeimport;

        private string timeexport;


        //private IList<Funcionario> m_Funcionario;

        //public IList<Funcionario> _Funcionario
        //{
        //    get { return m_Funcionario; }
        //    set { m_Funcionario = value; }
        //}



        //public Cliente _Cliente
        //{
        //    get { return m_Cliente; }
        //    set { m_Cliente = value; }
        //}

        public Filial(Cliente cliente)
        {
            m_Cliente = cliente;            
        }

        public Cliente _Cliente
        {
            get
            { return m_Cliente; }
            set
            { m_Cliente = value; }
        }
        

        public string _Terminal
        {
            get { return terminal; }
            set { terminal = value; }
        }

        public string _Estado
        {
            get { return estado; }
            set { estado = value; }
        }

        public string _Numero
        {
            get { return numero; }
            set { numero = value; }
        }

        public string _Status
        {
            get { return status; }
            set { status = value; }
        }
        /// <summary>
        /// Identificador único do sistema para funcionario.
        /// </summary>
        public int _IdFilial
        {
            get
            { return idFilial;}
            set
            { idFilial = value;}
        }

        /// <summary>
        /// Nome completo do profissional de saúde.
        /// </summary>
        public string _RazaoSocial
        {
            get
            {
                return razaoSocial;
            }
            set
            {
                razaoSocial = value;
            }
        }

        /// <summary>
        /// Nome completo do profissional de saúde.
        /// </summary>
        public string _NomeFantasia
        {
            get
            {
                return nomeFantasia;
            }
            set
            {
                nomeFantasia = value;
            }
        }

        /// <summary>
        /// Nome completo do profissional de saúde.
        /// </summary>
        public string _RamoAtividade
        {
            get
            {
                return ramoAtividade;
            }
            set
            {
                ramoAtividade = value;
            }
        }

        /// <summary>
        /// Descrição do nome da profissão do profissional de saúde.
        /// </summary>
        public string _Bairro
        {
            get { return bairro; }
            set { bairro = value; }
        }


        /// <summary>
        /// Endereco completo do paciente, com logradouro, número e bairro.
        /// </summary>
        public string _Endereco
        {
            get
            {
                return endereco;
            }
            set
            {
                endereco = value;
            }
        }

        /// <summary>
        /// Nome completo da cidade do profissional de saúde.
        /// </summary>
        public string _Cidade
        {
            get
            {
                return cidade;
            }
            set
            {
                cidade = value;
            }
        }

        /// <summary>
        /// Nome de autenticação do usuário.
        /// </summary>
        public string _Login
        {
            get
            {
                return login;
            }
            set
            {
                login = value;
            }
        }

        /// <summary>
        /// Senha definida pelo usuário.
        /// </summary>
        public string _Senha
        {
            get
            {
                return senha;
            }
            set
            {
                senha = value;
            }
        }



        /// <summary>
        /// Número do RG do funcionário.
        /// </summary>
        public string _RG
        {
            get
            {
                return rg;
            }
            set
            {
                rg = value;
            }
        }

        /// <summary>
        /// Número do cpf do funcionário.
        /// </summary>
        public string _Cpf_Cnpj
        {
            get { return cpf_cnpj; }
            set { cpf_cnpj = value; }
        }

        /// <summary>
        /// Data de nascimento do funcionário.
        /// </summary>
        public DateTime _DataCadastro
        {
            get { return dataCadastro; }
            set { dataCadastro = value; }
        }

        public string _Timeexport
        {
            get
            {
                return timeexport;
            }

            set
            {
                timeexport = value;
            }
        }

        public string _Timeimport
        {
            get
            {
                return timeimport;
            }

            set
            {
                timeimport = value;
            }
        }

        public string _Loopexport
        {
            get
            {
                return loopexport;
            }

            set
            {
                loopexport = value;
            }
        }

        public string _Loopimport
        {
            get
            {
                return loopimport;
            }

            set
            {
                loopimport = value;
            }
        }

        public string _Fonte
        {
            get
            {
                return fonte;
            }

            set
            {
                fonte = value;
            }
        }
    }
}
