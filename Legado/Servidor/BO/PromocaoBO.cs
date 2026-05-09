using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Servidor.MODEL;
using Servidor.DAO;

namespace Servidor.BO
{
    public class PromocaoBO
    {
        /// <summary>
        /// Método que grava um paciente
        /// </summary>
        /// <param name="objPromocao">recebe um objeto do tipo paciente</param>
        public void Gravar(Promocao objPromocao)
        {
            try
            {
                DateTime datateste;
                string stringDtMat = objPromocao._Data.ToString();
                if (String.IsNullOrEmpty(objPromocao._Telefone))
                    throw new Exception("CAMPO: Telefone, NÃO PODE SER VAZIO!");                
                else if (!DateTime.TryParse(stringDtMat, out datateste))
                    throw new Exception("CAMPO: DATA É INVÁLIDO!");
                
                if (objPromocao != null)
                {
                    PromocaoDAO objPromocaoDAO = new PromocaoDAO();
                    objPromocaoDAO.Gravar(objPromocao);
                }
            }
            catch (Exception erro)
            {
                throw new Exception(erro.Message);
            }

        }
    }
}
