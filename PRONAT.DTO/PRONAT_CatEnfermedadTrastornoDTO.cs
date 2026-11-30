using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatEnfermedadTrastornoDTO
{
    public int iIdEnfermedadTrastorno { get; set; }

    public string cDescEnfermedadTrastorno { get; set; } = null!;

    public bool bActivo { get; set; }
}
