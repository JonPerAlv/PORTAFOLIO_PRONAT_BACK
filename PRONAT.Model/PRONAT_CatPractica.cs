using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatPractica
{
    public int iIdPractica { get; set; }

    public int iIdEtapa { get; set; }

    public string cDescPractica { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_EtapaPractica> PRONAT_EtapaPractica { get; set; } = new List<PRONAT_EtapaPractica>();

    public virtual PRONAT_CatEtapa iIdEtapaNavigation { get; set; } = null!;
}
