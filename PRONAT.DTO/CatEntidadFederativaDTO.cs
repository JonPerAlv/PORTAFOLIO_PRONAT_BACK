using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class CatEntidadFederativaDTO
{
    public int? iCveEntidadFederativa { get; set; }

    public int? iOrden { get; set; }

    public string? cDescEntidadFederativa { get; set; }

    public bool? bEstatus { get; set; }

    //public virtual ICollection<PRONAT_CatRegionEntidad> PRONAT_CatRegionEntidad { get; set; } = new List<PRONAT_CatRegionEntidad>();

    //public virtual ICollection<PRONAT_Predio> PRONAT_Predio { get; set; } = new List<PRONAT_Predio>();

    //public virtual ICollection<PRONAT_Productor> PRONAT_Productor { get; set; } = new List<PRONAT_Productor>();
}
