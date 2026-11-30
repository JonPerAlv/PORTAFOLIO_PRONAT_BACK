using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class MIG_CatEstatusPage
{
    public int iCveCatEstatusPage { get; set; }

    public string? cDescEstatusPage { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<MIG_EstatusPage> MIG_EstatusPage { get; set; } = new List<MIG_EstatusPage>();
}
