using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatSuelo
{
    public int iIdSuelo { get; set; }

    public string cDescSuelo { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_CatSubSuelo> PRONAT_CatSubSuelo { get; set; } = new List<PRONAT_CatSubSuelo>();
}
