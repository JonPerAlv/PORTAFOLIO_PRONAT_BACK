using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatTipoRegistroDTO
{
    public int iIdTipoRegistro { get; set; }

    public string cDescTipoRegistro { get; set; } = null!;

    public bool bActivo { get; set; }
}
