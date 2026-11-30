using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_ECA
{
    public int iCveECA { get; set; }

    public string? cCveECA_SADER { get; set; }

    public string? cCveECA_PRONAT { get; set; }

    public int? iCveEntidadFederativa { get; set; }

    public int? iCveMunicipio { get; set; }

    public int? iCveCategoriaCultivo { get; set; }

    public int? iCveCultivoSistema { get; set; }

    public int? iCveCicloProductivo { get; set; }

    public int? iCveRegimenHidrico { get; set; }

    public string? cLocalidad { get; set; }

    public double? fLatitud { get; set; }

    public double? fLongitud { get; set; }

    public double? fSuperficie { get; set; }

    public double? fTerritorioFuncional { get; set; }

    public bool? bProductorInovador { get; set; }

    public string? cNombreECA { get; set; }

    public int? iCveEstatusOperacion { get; set; }

    public DateTime? dFechaCreacion { get; set; }

    public DateTime? dFechaBaja { get; set; }

    public string? cMotivoBaja { get; set; }

    public string? cDetalleBioInsumos { get; set; }

    public string? cDetalleGermoplasma { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual ICollection<PRONAT_ECA_PRODUCTOR> PRONAT_ECA_PRODUCTOR { get; set; } = new List<PRONAT_ECA_PRODUCTOR>();

    public virtual ICollection<PRONAT_Tecnico_ECA> PRONAT_Tecnico_ECA { get; set; } = new List<PRONAT_Tecnico_ECA>();

    public virtual CatMunicipio? iCve { get; set; }

    public virtual PRONAT_CatCategoriaCultivo? iCveCategoriaCultivoNavigation { get; set; }

    public virtual PRONAT_CatCicloProductivo? iCveCicloProductivoNavigation { get; set; }

    public virtual PRONAT_CatCultivoSistema? iCveCultivoSistemaNavigation { get; set; }

    public virtual CatEntidadFederativa? iCveEntidadFederativaNavigation { get; set; }

    public virtual PRONAT_CatEstatusOperacion? iCveEstatusOperacionNavigation { get; set; }

    public virtual PRONAT_CatRegimenHidrico? iCveRegimenHidricoNavigation { get; set; }

    public virtual MIG_Usuarios? iCveUsuarioRegistroNavigation { get; set; }

    public virtual MIG_Usuarios? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
