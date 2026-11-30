using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatRealizaEmpadreDTO
{
    public int iIdRealizaEmpadre { get; set; }

    public string cDescRealizaEmpadre { get; set; } = null!;

    public bool bActivo { get; set; }
}
