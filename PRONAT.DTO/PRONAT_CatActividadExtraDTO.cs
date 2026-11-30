using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatActividadExtraDTO
{
    public int iIdActividadExtra { get; set; }

    public string cDescActividadExtra { get; set; } = null!;

    public bool bActivo { get; set; }
}
