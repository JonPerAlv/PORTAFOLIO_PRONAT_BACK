using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class CatMunicipio
{
    public int iCveEntidadFederativa { get; set; }

    public int iCveMunicipio { get; set; }

    public string? cDescMunicipio { get; set; }

    public bool bEstatus { get; set; }

    public virtual ICollection<PRONAT_ECA> PRONAT_ECA { get; set; } = new List<PRONAT_ECA>();

    public virtual ICollection<PRONAT_Predio> PRONAT_Predio { get; set; } = new List<PRONAT_Predio>();

    public virtual ICollection<PRONAT_Productor> PRONAT_ProductoriCve { get; set; } = new List<PRONAT_Productor>();

    public virtual ICollection<PRONAT_Productor> PRONAT_ProductoriCveNavigation { get; set; } = new List<PRONAT_Productor>();

    public virtual ICollection<PRONAT_Tecnico> PRONAT_Tecnico { get; set; } = new List<PRONAT_Tecnico>();

    public virtual CatEntidadFederativa iCveEntidadFederativaNavigation { get; set; } = null!;
}
