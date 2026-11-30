using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_Predio
{
    public int iCvePredio { get; set; }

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

    public int? iNumeroCabezasGanado { get; set; }

    public int? iNumColmenas { get; set; }

    public virtual ICollection<PRONAT_Productor_Predio> PRONAT_Productor_Predio { get; set; } = new List<PRONAT_Productor_Predio>();

    public virtual CatMunicipio? iCve { get; set; }

    public virtual PRONAT_CatCategoriaCultivo? iCveCategoriaCultivoNavigation { get; set; }

    public virtual PRONAT_CatCultivoSistema? iCveCultivoSistemaNavigation { get; set; }

    public virtual CatEntidadFederativa? iCveEntidadFederativaNavigation { get; set; }

    public virtual PRONAT_CatEstatusOperacion? iCveEstatusOperacionNavigation { get; set; }

    public virtual PRONAT_CatRegimenHidrico? iCveRegimenHidricoNavigation { get; set; }

    public virtual MIG_Usuarios? iCveUsuarioRegistroNavigation { get; set; }

    public virtual MIG_Usuarios? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
