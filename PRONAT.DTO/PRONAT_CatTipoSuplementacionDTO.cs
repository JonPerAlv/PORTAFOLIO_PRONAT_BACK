using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatTipoSuplementacionDTO
{
    public int iIdTipoSuplementacion { get; set; }

    public string cDescTipoSuplementacion { get; set; } = null!;

    public bool bActivo { get; set; }
}
