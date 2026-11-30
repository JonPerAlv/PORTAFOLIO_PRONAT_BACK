namespace PRONAT.DTO;

public class MIG_UsuariosListaDTO
{
    public int? iCveUsuario { get; set; }
    public int? iCveUnica { get; set; }
    public int? iCveEstatus { get; set; }
    public int? iCveRol { get; set; }
    public string? cDescRol { get; set; }
    public string? cCveDelegacion { get; set; }
    public string? cDelegacion { get; set; }
    public string? cUsuario { get; set; }
    public string? cEmail { get; set; }
    public DateTime? dFechaUltimaActualizacion { get; set; }
    public string? Unidad { get; set; }
}