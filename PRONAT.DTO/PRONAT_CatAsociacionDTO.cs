using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatAsociacionDTO
{
    public int iIdAsociacion { get; set; }

    public string cDescAsociacion { get; set; } = null!;

    public bool bActivo { get; set; }
}
