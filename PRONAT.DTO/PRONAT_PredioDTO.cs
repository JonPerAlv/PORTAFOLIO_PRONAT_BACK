using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_PredioDTO
{
    public int? iCvePredio { get; set; }

    public int? iCveEntidadFederativa { get; set; }

    public int? iCveMunicipio { get; set; }

    public int? iCveCategoriaCultivo { get; set; }

    public int? iCveCultivoSistema { get; set; }

    public int? iCveRegimenHidrico { get; set; }

    public string? cLocalidad_Comunidad { get; set; }

    public double? fSuperficie { get; set; }

    public double? fLatitud { get; set; }

    public double? fLongitud { get; set; }

    public string? cTelefono { get; set; }

    public int? iCveEstatusOperacion { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    // public virtual ICollection<PRONAT_Productor_PredioDTO> PRONAT_Productor_Predio { get; set; } = new List<PRONAT_Productor_PredioDTO>();

    // public virtual CatMunicipio? iCve { get; set; }

    // public virtual CatEntidadFederativa? iCveEntidadFederativaNavigation { get; set; }

    // public virtual PRONAT_CatEstatusOperacionDTO? iCveEstatusOperacionNavigation { get; set; }

    // public virtual PRONAT_CatRegimenHidrico? iCveRegimenHidricoNavigation { get; set; }

    // public virtual MIG_Usuarios? iCveUsuarioRegistroNavigation { get; set; }

    // public virtual MIG_Usuarios? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
