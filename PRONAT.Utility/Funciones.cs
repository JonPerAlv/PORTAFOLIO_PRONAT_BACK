namespace PRONAT.Utility
{
    public class Funciones
    {
        public static int DiferenciaDiasHoy(DateTime fechaRevisar)
        {
            DateTime fechahoy = DateTime.Now;
            TimeSpan diferencia = fechahoy.Subtract(fechaRevisar);
            int diferenciaDias = diferencia.Days;

            return diferenciaDias;
        }
    }
}