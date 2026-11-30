using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatTenenciaTanqueDTO
{
    public int iIdTenenciaTanque { get; set; }

    public string cDescTenenciaTanque { get; set; } = null!;

    public bool bActivo { get; set; }
}
