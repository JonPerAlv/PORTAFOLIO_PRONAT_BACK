using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatBioinsumosDTO
{
    public int iIdBioinsumos { get; set; }

    public string cDescBioinsumos { get; set; } = null!;

    public bool bActivo { get; set; }
}
