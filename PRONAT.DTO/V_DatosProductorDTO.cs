using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class V_DatosProductorDTO
{
    public int iCveProductor { get; set; }

    public int? iCveEntidadFederativa { get; set; }

    public string? cDescEntidadFederativa { get; set; }

    public int? iCveMunicipio { get; set; }

    public string? cDescMunicipio { get; set; }

    public string? cPrimerApellido { get; set; }

    public string? cSegundoApellido { get; set; }

    public string cNombre { get; set; } = null!;

    public string? cSexo { get; set; }

    public string? cCURP { get; set; }

    public string? cLocalidad_Comunidad { get; set; }

    public int? iCveEstatusOperacion { get; set; }

    public string? cDescEstatusOperacion { get; set; }

    public string? cTipoEstatusOperacion { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public string? cRFC { get; set; }

    public int? iCveLenguaIndigena { get; set; }

    public int? iCveGrupoIndigena { get; set; }

    public int? iCveRegimenAgrario { get; set; }

    public string? cDescRegimenAgrario { get; set; }

    public bool? bCreditoCosechandoS { get; set; }

    public bool? bProductorInovador { get; set; }

    public DateTime? dFechaInicio { get; set; }

    public DateTime? dFechaBaja { get; set; }


    public int? iCveEntidadFederativa_Part { get; set; }

    public string? cDescEntidadFederativa_Part { get; set; }

    public string? cDescMunicipio_Part { get; set; }

    public int? iCveMunicipio_Part { get; set; }

    public int? iCveCategoriaCultivo { get; set; }

    public string? cDescCategoriaCultivo { get; set; }

    public int? iCveCultivoSistema { get; set; }

    public string? cDescCultivoSistema { get; set; }

    public bool? bSemillaEspecial { get; set; }

    public int? iCveTipoComercializacion { get; set; }

    public string? cDescTipoComercializacion { get; set; }

}
