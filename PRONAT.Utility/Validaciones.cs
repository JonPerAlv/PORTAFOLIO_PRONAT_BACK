using System.Text.RegularExpressions;

namespace PRONAT.Utility
{
    public class Validaciones
    {
        public static bool CurpValida(string curp)
        {
            var re = @"^([A-Z][AEIOUX][A-Z]{2}\d{2}(?:0[1-9]|1[0-2])(?:0[1-9]|[12]\d|3[01])[HM](?:AS|B[CS]|C[CLMSH]|D[FG]|G[TR]|HG|JC|M[CNS]|N[ETL]|OC|PL|Q[TR]|S[PLR]|T[CSL]|VZ|YN|ZS)[B-DF-HJ-NP-TV-Z]{3}[A-Z\d])(\d)$";
            Regex rx = new Regex(re, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            var validado = rx.IsMatch(curp);

            if (!validado)  //Coincide con el formato general?
                return false;

            //Validar que coincida el dígito verificador
            if (!curp.EndsWith(DigitoVerificador(curp.ToUpper())))
                return false;

            return true; //Validado
        }

        public static string DigitoVerificador(string curp17)
        {
            //Fuente https://consultas.curp.gob.mx/CurpSP/
            var diccionario = "0123456789ABCDEFGHIJKLMNÑOPQRSTUVWXYZ";
            var suma = 0.0;
            var digito = 0.0;
            for (var i = 0; i < 17; i++)
                suma = suma + diccionario.IndexOf(curp17[i]) * (18 - i);
            digito = 10 - suma % 10;
            if (digito == 10) return "0";
            return digito.ToString();
        }

        public static bool CURPNino(string value)
        {
            bool resultado = false;

            string cFechaCurp = value.Substring(4, 6);
            string AnioFecha = value.Substring(4, 2);
            DateTime dFechaNacimiento;

            int iAnioFecha = Int32.Parse(AnioFecha);

            if (iAnioFecha > Int32.Parse(DateTime.Now.Year.ToString().Substring(2, 2)))
            {
                cFechaCurp = "19" + cFechaCurp;
            }
            else
            {
                cFechaCurp = "20" +
                    "" +
                    "" + cFechaCurp;
            }

            dFechaNacimiento = DateTime.Parse(cFechaCurp.Substring(0, 4) + "/" + cFechaCurp.Substring(4, 2) + "/" + cFechaCurp.Substring(6, 2));

            if (edad(dFechaNacimiento) <= 18)
            {
                resultado = true;
            }
            return resultado;
        }

        public static int edad(DateTime fch_naciminto)
        {
            int year = DateTime.Now.Year - fch_naciminto.Year;
            int month = DateTime.Now.Month - fch_naciminto.Month;
            int day = DateTime.Now.Day - fch_naciminto.Day;
            if (month < 0)
            {
                return year - 1;
            }
            else if (month == 0)
            {
                return day <= 0 ? year : year - 1;
            }
            else
            {
                return year;
            }
        }
    }
}