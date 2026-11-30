using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatTipoOrdenadoraDTO
{
    public int iIdTipoOrdenadora { get; set; }

    public string cDescTipoOrdenadora { get; set; } = null!;

    public bool bActivo { get; set; }
}
