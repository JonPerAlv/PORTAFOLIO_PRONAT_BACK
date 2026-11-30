using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatOrp
{
    public int iIdOrp { get; set; }

    public string cDescOrp { get; set; } = null!;

    public bool bActivo { get; set; }
}
