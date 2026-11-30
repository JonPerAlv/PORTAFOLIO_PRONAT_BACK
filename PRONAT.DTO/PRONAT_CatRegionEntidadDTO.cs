using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatRegionEntidadDTO
{
    public int? iCveRegistro { get; set; }

    public int? iCveEntidadFederativa { get; set; }

    public int? iCveRegion { get; set; }

    public bool? bEstatus { get; set; }

    //public virtual CatEntidadFederativa iCveEntidadFederativaNavigation { get; set; } = null!;

    //public virtual PRONAT_CatRegion iCveRegionNavigation { get; set; } = null!;
}
