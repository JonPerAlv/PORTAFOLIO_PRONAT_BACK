namespace PRONAT.DTO
{
    /// <summary>
    /// DTO para reactivar una asignación de instrumento cancelada
    /// </summary>
    public class ReactivarAsignacionDTO
    {
        public long iCveInstrumentoAsignacion { get; set; }
        public int iCveUsuarioUltimaActualizacion { get; set; }
        public int iCveRolUsuario { get; set; }
    }
}
