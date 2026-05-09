using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servidor.MODEL
{
    public class Funcionario
    {
        /// <summary>
        /// Identificador único do sistema para funcionario.
        /// </summary>
        private int idFuncionario;

        /// <summary>
        /// Identificador único do sistema para funcionario.
        /// </summary>
        private int idCliente;

        /// <summary>
        /// Identificador único do sistema para funcionario.
        /// </summary>
        private int idFilial;

        /// <summary>
        /// Nome completo do profissional de saúde.
        /// </summary>
        private string nome;

        /// <summary>
        /// Nome completo do profissional de saúde.
        /// </summary>
        private string sobrenome;


        /// <summary>
        /// Descrição da profissão do profissional de saúde.
        /// </summary>
        private string profissao;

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
        /// Número do RG do funcionário.
        /// </summary>
        private string rg;

        /// <summary>
        /// Número do cpf do funcionário.
        /// </summary>
        private string cpf;        

        /// <summary>
        /// Data de nascimento do funcionário.
        /// </summary>
        private DateTime dataNascimento;

        private string foto;

        private string estado;

        private string funcao;

        private string horaEntrada;

        private string horaSaida;

        private string imgtext;

        private string status;

        /// <summary>
        /// Nome completo do profissional de saúde.
        /// </summary>
        public string _Nome
        {
            get
            {
                return nome;
            }
            set
            {
                nome = value;
            }
        }


        /// <summary>
        /// sobrenome completo
        /// </summary>
        public string _Sobrenome
        {
            get { return sobrenome; }
            set { sobrenome = value; }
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
        /// Data de nascimento do funcionário.
        /// </summary>
        public DateTime _DataNascimento
        {
            get { return dataNascimento; }
            set { dataNascimento = value; }
        }

        /// <summary>
        /// Descrição da profissão do profissional de saúde.
        /// </summary>
        public string _Profissao
        {
            get
            {
                return profissao;
            }
            set
            {
                profissao = value;
            }
        }

        /// <summary>
        /// Endereco completo do paciente, com logradouro, número e bairro.
        /// </summary>
        public string _Endereco
        {
            get {return endereco;}
            set { endereco = value;}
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
        /// Identificador único do sistema para funcionario.
        /// </summary>
        public int _IdFuncionario
        {
            get
            {
                return idFuncionario;
            }
            set
            {
                idFuncionario = value;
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
        public string _Cpf
        {
            get { return cpf; }
            set { cpf = value; }
        }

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
        /// Identificador único do sistema para funcionario.
        /// </summary>
        public int _IdFilial
        {
            get
            {
                return idFilial;
            }
            set
            {
                idFilial = value;
            }
        }

        public string _Foto
        {
            get { return foto; }
            set { foto = value; }
        }

        public string _Estado
        {
            get { return estado; }
            set { estado = value; }
        }

        public string _Funcao
        {
            get { return funcao; }
            set { funcao = value; }
        }

        public string _HoraEntrada
        {
            get { return horaEntrada; }
            set { horaEntrada = value; }
        }

        public string _HoraSaida
        {
            get { return horaSaida; }
            set { horaSaida = value; }
        }

        public string _Imgtext
        {
            get { return imgtext; }
            set { imgtext = value; }
        }

        public string _Status
        {
            get { return status; }
            set { status = value; }
        }
    }
}
