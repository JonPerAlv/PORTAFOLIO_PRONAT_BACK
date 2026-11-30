using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatSistemaPastoreoDTO
{
    public int iIdSistemaPastoreo { get; set; }

    public string cDescSistemaPastoreo { get; set; } = null!;

    public bool bActivo { get; set; }
}
