using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_LaboresFrijol
{
    public int iIdLabor { get; set; }

    public int iIdEtapa { get; set; }

    public double fMinimo { get; set; }

    public double fMaximo { get; set; }

    public bool bActivo { get; set; }

    public virtual PRONAT_CatEtapaFrijol iIdEtapaNavigation { get; set; } = null!;
}
