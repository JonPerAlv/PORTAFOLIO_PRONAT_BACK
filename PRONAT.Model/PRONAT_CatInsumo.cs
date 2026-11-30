using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatInsumo
{
    public int iIdInsumo { get; set; }

    public string cDescInsumo { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_EtapaPractica> PRONAT_EtapaPractica { get; set; } = new List<PRONAT_EtapaPractica>();
}
