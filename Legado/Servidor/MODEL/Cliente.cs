using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servidor.MODEL
{
    public class Cliente
    {
        /// <summary>
        /// Identificador único do sistema para funcionario.
        /// </summary>
        private int idCliente;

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
        private string numero;

        /// <summary>
        /// Senha definida pelo usuário.
        /// </summary>
        private string estado;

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

        private string status;

        private string foto;

        private string login;

        private string senha;

        private string ipservidor;

        private string porta;

        //----------------------------------------------------
        /// <summary>
        /// Identificador único do sistema para funcionario.
        /// </summary>
        public int _IdCliente
        {
            get
            {
                return idCliente;
            }
            set
            {
                idCliente = value;
            }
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
        public string _Numero
        {
            get
            {
                return numero;
            }
            set
            {
                numero = value;
            }
        }

        /// <summary>
        /// Senha definida pelo usuário.
        /// </summary>
        public string _Estado
        {
            get
            {
                return estado;
            }
            set
            {
                estado = value;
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
        /// Número do RG do funcionário.
        /// </summary>
        public string _Status
        {
            get
            {
                return status;
            }
            set
            {
                status = value;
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

        public string _Foto
        {
            get { return foto; }
            set { foto = value; }
        }

        public string _Senha
        {
            get { return senha; }
            set { senha = value; }
        }

        public string _Login
        {
            get { return login; }
            set { login = value; }
        }

        public string _IpServidor
        {
            get { return ipservidor; }
            set { ipservidor = value; }
        }

        public string _Porta
        {
            get { return porta; }
            set { porta = value; }
        }
    }
}
