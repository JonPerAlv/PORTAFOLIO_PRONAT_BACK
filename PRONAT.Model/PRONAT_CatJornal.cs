using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatJornal
{
    public int iIdJornal { get; set; }

    public string cDescJornal { get; set; } = null!;

    public bool bActivo { get; set; }
}
