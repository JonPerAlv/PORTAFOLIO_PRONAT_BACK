using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class V_DatosTecnicoDTO
{
    public int? iCveTecnico { get; set; }

    public int? cREGION_SADER { get; set; }

    public int? iCveEntidadFederativa { get; set; }

    public string? cDescEntidadFederativa { get; set; }

    public int? iCveMunicipio { get; set; }

    public string? cDescMunicipio { get; set; }

    public int? iCveEntidadFederativa_Part { get; set; }

    public string? cDescEntidadFederativa_Part { get; set; }

    public int? iCveMunicipio_Part { get; set; }

    public string? cDescMunicipio_Part { get; set; }



    public string? cLocalidad { get; set; }

    public int? iCveCategoriaCultivo { get; set; }

    public string? cDescCategoriaCultivo { get; set; }

    public int? iCveCultivoSistema { get; set; }

    public string? cDescCultivoSistema { get; set; }

    public int? iCveTecnicoCargo { get; set; }

    public string? cDescCargoTecnico { get; set; }

    public int? iCvePerfilAcademico { get; set; }

    public string? cDescPerfilAcademico { get; set; }

    public string? cPrimerApellido { get; set; }

    public string? cSegundoApellido { get; set; }

    public string? cNombre { get; set; }

    public string? cCURP { get; set; }

    public string? cTelefono { get; set; }

    public string? cEmail { get; set; }

    public DateTime? dFechaIngreso { get; set; }

    public int? iCveEstatusOperacion { get; set; }

    public string? cDescEstatusOperacion { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public int? iCveLenguaIndigena { get; set; }

    public int? iCveGrupoIndigena { get; set; }
}
