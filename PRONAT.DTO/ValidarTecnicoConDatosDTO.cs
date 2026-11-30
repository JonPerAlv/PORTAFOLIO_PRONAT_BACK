namespace PRONAT.DTO
{
    /// <summary>
    /// DTO para resultado de validación de técnico con datos
    /// </summary>
    public class ValidarTecnicoConDatosDTO
    {
        public bool bTieneDatos { get; set; }
        public string? cTablasConDatos { get; set; }
        public int iTotalRegistros { get; set; }
    }
}
