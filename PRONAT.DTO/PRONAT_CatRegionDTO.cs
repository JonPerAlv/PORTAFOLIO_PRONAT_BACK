using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatRegionDTO
{
    public int? iCveRegion { get; set; }

    public string? cDescRegion { get; set; }

    public bool? bActivo { get; set; }

    //public virtual ICollection<PRONAT_CatRegionEntidad> PRONAT_CatRegionEntidad { get; set; } = new List<PRONAT_CatRegionEntidad>();
}
