using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatGeneroDTO
{
    public int iIdGenero { get; set; }

    public string cDescGenero { get; set; } = null!;

    public bool bActivo { get; set; }
}
