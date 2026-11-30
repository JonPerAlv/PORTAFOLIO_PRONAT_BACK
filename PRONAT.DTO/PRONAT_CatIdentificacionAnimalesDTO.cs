using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatIdentificacionAnimalesDTO
{
    public int iIdIdentificacionAnimales { get; set; }

    public string cDescIdentificacionAnimales { get; set; } = null!;

    public bool bActivo { get; set; }
}
