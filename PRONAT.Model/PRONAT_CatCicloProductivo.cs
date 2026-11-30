using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatCicloProductivo
{
    public int iCveCicloProductivo { get; set; }

    public string? cDescCicloProductivo { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<PRONAT_ECA> PRONAT_ECA { get; set; } = new List<PRONAT_ECA>();
}
