using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Servidor.MODEL;

namespace Servidor.BO
{
    public class UtilitarioBO
    {

        public DataTable EnumCidadeList(string estado)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Codigo", typeof(string));
            #region
            switch (estado)
            {
                case "AC":
                    foreach (AC item in EnumToList<AC>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }                    
                    break;
                case "AL":
                    foreach (AL item in EnumToList<AL>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                case "AP":
                    foreach (AP item in EnumToList<AP>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                case "AM":
                    foreach (AM item in EnumToList<AM>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                case "BA":
                    foreach (BA item in EnumToList<BA>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                case "CE":
                    foreach (CE item in EnumToList<CE>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                case "DF":
                    foreach (DF item in EnumToList<DF>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                case "ES":
                    foreach (ES item in EnumToList<ES>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                case "GO":
                    foreach (GO item in EnumToList<GO>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                case "MA":
                    foreach (MA item in EnumToList<MA>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                case "MT":
                    foreach (MT item in EnumToList<MT>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                case "MS":
                    foreach (MSL item in EnumToList<MSL>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                case "MG":
                    foreach (MG item in EnumToList<MG>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                case "PA":
                    foreach (PA item in EnumToList<PA>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                case "PB":
                    foreach (PB item in EnumToList<PB>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                case "PR":
                    foreach (PR item in EnumToList<PR>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                case "PE":
                    foreach (PE item in EnumToList<PE>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                case "PI":
                    foreach (PI item in EnumToList<PI>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                case "RR":
                    foreach (RR item in EnumToList<RR>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                case "RO":
                    foreach (RO item in EnumToList<RO>()) 
                    { 
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }                    
                    break;
                case "RJ":
                    foreach (RJ item in EnumToList<RJ>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                case "RN":
                    foreach (RN item in EnumToList<RN>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                case "RS":
                    foreach (RS item in EnumToList<RS>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                case "SC":
                    foreach (SC item in EnumToList<SC>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                case "SP":
                    foreach (SP item in EnumToList<SP>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                case "SE":
                    foreach (SE item in EnumToList<SE>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                case "TO":
                    foreach (TO item in EnumToList<TO>())
                    {
                        DataRow dr = dt.NewRow();
                        dr["Name"] = GetEnumDescription(item);
                        dr["Codigo"] = item;
                        dt.Rows.Add(dr);
                    }
                    break;
                default:
                    break;
            }
#endregion

            return dt;
            //object obj = GetInstance(Enumn);

            //foreach (obj item in EnumToList<GetInstance(Enumn)>())
            //    ddlCidade.Items.Add(GetEnumDescription(item));


            //DataTable dt = new DataTable();
            //dt.Columns.Add("Name", typeof(string));
            
            //DataRow dr = dt.NewRow();
            //dr["Name"] = "Mohammad"; // or dr[0]="Mohammad";
            //dt.Rows.Add(dr);

            //return dt;
        }

        



        /// <summary>
        /// Método que convert string em nome de Classe ou nome Enum
        /// </summary>
        /// <param name="nomeObjeto"></param>
        /// <returns>Tipo de Classe ou enum</returns>
        public object GetInstance(string nomeObjeto)
        {
            Type t = Type.GetType(nomeObjeto);
            return Activator.CreateInstance(t);
        }



        /// <summary>
        /// Método que recupera o a descrição dos itens de Enuns
        /// </summary>
        /// <param name="value"></param>
        /// <returns>String</returns>
        public static string GetEnumDescription(Enum value)
        {
            FieldInfo fi = value.GetType().GetField(value.ToString());

            DescriptionAttribute[] attributes =
                (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);

            if (attributes != null && attributes.Length > 0)
                return attributes[0].Description;
            else
                return value.ToString();
        }



        /// <summary>
        /// Método que monta uma lista de enuns
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static IEnumerable<T> EnumToList<T>()
        {
            Type enumType = typeof(T);

            // Can't use generic type constraints on value types,
            // so have to do check like this
            if (enumType.BaseType != typeof(Enum))
                throw new ArgumentException("T must be of type System.Enum");

            Array enumValArray = Enum.GetValues(enumType);
            List<T> enumValList = new List<T>(enumValArray.Length);

            foreach (int val in enumValArray)
            {
                enumValList.Add((T)Enum.Parse(enumType, val.ToString()));
            }

            return enumValList;
        }
    }
}
