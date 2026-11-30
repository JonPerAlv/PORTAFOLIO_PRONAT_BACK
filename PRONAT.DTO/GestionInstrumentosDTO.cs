namespace PRONAT.DTO
{
    /// <summary>
    /// DTO para validar si un instrumento tiene datos en tablas hijas
    /// </summary>
    public class ValidarInstrumentoHijosDTO
    {
        public long iIdInstrumento { get; set; }
        public int iCveCultivoSistema { get; set; }
        public long iCveInstrumentoAsignacion { get; set; }
    }

    /// <summary>
    /// DTO para la respuesta de validación de hijos
    /// </summary>
    public class ValidarInstrumentoHijosResponseDTO
    {
        public bool tieneHijos { get; set; }
        public int totalRegistros { get; set; }
        public string mensaje { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO para eliminar un instrumento físicamente
    /// </summary>
    public class EliminarInstrumentoDTO
    {
        public long iIdInstrumento { get; set; }
        public long iCveInstrumentoAsignacion { get; set; }
        public int iCveCultivoSistema { get; set; }
        public int iCveUsuarioUltimaActualizacion { get; set; }
        public bool forzarEliminacion { get; set; } = false; // Para roles 0 y 6
    }

    /// <summary>
    /// DTO para cancelar un instrumento
    /// </summary>
    public class CancelarInstrumentoDTO
    {
        public long iCveInstrumentoAsignacion { get; set; }
        public int iCveUsuarioUltimaActualizacion { get; set; }
        public string motivoCancelacion { get; set; } = string.Empty;
    }
}
