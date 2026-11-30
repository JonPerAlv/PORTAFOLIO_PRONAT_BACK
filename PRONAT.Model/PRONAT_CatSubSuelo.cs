using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatSubSuelo
{
    public int iIdSubSuelo { get; set; }

    public int iIdSuelo { get; set; }

    public string cDescSubSuelo { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual PRONAT_CatSuelo iIdSueloNavigation { get; set; } = null!;
}
