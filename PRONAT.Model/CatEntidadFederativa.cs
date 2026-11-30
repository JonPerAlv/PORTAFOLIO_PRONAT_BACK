using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class CatEntidadFederativa
{
    public int iCveEntidadFederativa { get; set; }

    public int? iOrden { get; set; }

    public string? cDescEntidadFederativa { get; set; }

    public bool bEstatus { get; set; }

    public virtual ICollection<CatMunicipio> CatMunicipio { get; set; } = new List<CatMunicipio>();

    public virtual ICollection<MIG_Usuarios> MIG_Usuarios { get; set; } = new List<MIG_Usuarios>();

    public virtual ICollection<MIG_UsuariosDetalle> MIG_UsuariosDetalle { get; set; } = new List<MIG_UsuariosDetalle>();

    public virtual ICollection<PRONAT_CatLimiteRendimientoEntidad> PRONAT_CatLimiteRendimientoEntidad { get; set; } = new List<PRONAT_CatLimiteRendimientoEntidad>();

    public virtual ICollection<PRONAT_CatRegionEntidad> PRONAT_CatRegionEntidad { get; set; } = new List<PRONAT_CatRegionEntidad>();

    public virtual ICollection<PRONAT_ECA> PRONAT_ECA { get; set; } = new List<PRONAT_ECA>();

    public virtual ICollection<PRONAT_Predio> PRONAT_Predio { get; set; } = new List<PRONAT_Predio>();

    public virtual ICollection<PRONAT_Productor> PRONAT_ProductoriCveEntidadFederativaNavigation { get; set; } = new List<PRONAT_Productor>();

    public virtual ICollection<PRONAT_Productor> PRONAT_ProductoriCveEntidadFederativa_PartNavigation { get; set; } = new List<PRONAT_Productor>();

    public virtual ICollection<PRONAT_Tecnico> PRONAT_Tecnico { get; set; } = new List<PRONAT_Tecnico>();
}
