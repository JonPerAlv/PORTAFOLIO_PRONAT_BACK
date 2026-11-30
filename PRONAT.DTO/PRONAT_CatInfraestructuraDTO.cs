using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatInfraestructuraDTO
{
    public int iIdInfraestructura { get; set; }

    public string cDescInfraestructura { get; set; } = null!;

    public bool bActivo { get; set; }
}
