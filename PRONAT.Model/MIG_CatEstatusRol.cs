using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class MIG_CatEstatusRol
{
    public int iCveEstatus { get; set; }

    public string? cDescEstatus { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<MIG_CatRol> MIG_CatRol { get; set; } = new List<MIG_CatRol>();
}
