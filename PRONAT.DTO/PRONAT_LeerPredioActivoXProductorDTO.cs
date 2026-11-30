public partial class PRONAT_LeerPredioActivoXProductorDTO
{
    public int? iCveProductor { get; set; }
    public int? iCveRegistro { get; set; }
    public int? iCvePredio { get; set; }
    public int? iCveEntidadFederativa { get; set; }
    public string? cDescEntidadFederativa { get; set; }
    public int? iCveMunicipio { get; set; }
    public string? cDescMunicipio { get; set; }
    public int? iCveCategoriaCultivo { get; set; }
    public string? cDescCategoriaCultivo { get; set; }
    public int? iCveCultivoSistema { get; set; }
    public string? cDescCultivoSistema { get; set; }
    public int? iCveRegimenHidrico { get; set; }
    public string? cDescRegimenHidrico { get; set; }
    public string? cLocalidad_Comunidad { get; set; }
    public double? fSuperficie { get; set; }
    public double? fLatitud { get; set; }
    public double? fLongitud { get; set; }
    public string? cTelefono { get; set; }
    public int? iNumeroCabezasGanado { get; set; }  // NUEVO
    public int? iNumColmenas { get; set; }          // NUEVO
    public int? iCveEstatusOperacion { get; set; }
    public int? iCveUsuarioRegistro { get; set; }
    public DateTime? dFechaRegistro { get; set; }
    public int? iCveUsuarioUltimaActualizacion { get; set; }
    public DateTime? dFechaUltimaActualizacion { get; set; }

}