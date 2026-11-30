using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatQuienInseminaDTO
{
    public int iIdQuienInsemina { get; set; }

    public string cDescQuienInsemina { get; set; } = null!;

    public bool bActivo { get; set; }
}
