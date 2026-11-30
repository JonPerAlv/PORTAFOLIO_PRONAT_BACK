using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_LaboresMaizDTO
{
    public int iIdLabor { get; set; }

    public int iIdEtapa { get; set; }

    public double fMinimo { get; set; }

    public double fMaximo { get; set; }

    public bool bActivo { get; set; }

    //public virtual PRONAT_CatEtapa iIdEtapaNavigation { get; set; } = null!;
}
