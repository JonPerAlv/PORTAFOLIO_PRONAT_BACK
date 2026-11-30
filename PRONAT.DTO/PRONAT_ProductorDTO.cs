using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_ProductorDTO
{
    public int? iCveProductor { get; set; }

    public int? iCveEntidadFederativa { get; set; }

    public int? iCveMunicipio { get; set; }

    public string? cPrimerApellido { get; set; }

    public string? cSegundoApellido { get; set; }

    public string cNombre { get; set; } = null!;

    public string? cSexo { get; set; }

    public string? cCURP { get; set; }

    public string? cRFC { get; set; }

    public string? cLocalidad_Comunidad { get; set; }

    public int? iCveEstatusOperacion { get; set; }

    public int? iCveLenguaIndigena { get; set; }

    public int? iCveGrupoIndigena { get; set; }

    public int? iCveRegimenAgrario { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public bool? bCreditoCosechandoS { get; set; }

    public bool? bProductorInovador { get; set; }

    public DateTime? dFechaInicio { get; set; }

    public DateTime? dFechaBaja { get; set; }

    public int? iCveEntidadFederativa_Part { get; set; }

    public int? iCveMunicipio_Part { get; set; }

    public int? iCveCategoriaCultivo { get; set; }

    public int? iCveCultivoSistema { get; set; }

    public bool? bSemillaEspecial { get; set; }

    public int? iCveTipoComercializacion { get; set; }



    // public virtual CatMunicipio? iCve { get; set; }

    // public virtual CatEntidadFederativa? iCveEntidadFederativaNavigation { get; set; }

    // public virtual PRONAT_CatEstatusOperacionDTO? iCveEstatusOperacionNavigation { get; set; }

    // public virtual MIG_Usuarios? iCveUsuarioRegistroNavigation { get; set; }

    // public virtual MIG_Usuarios? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
