using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatTipoComercializacion
{
    public int iCveTipoComercializacion { get; set; }

    public string? cDescTipoComercializacion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_Productor> PRONAT_Productor { get; set; } = new List<PRONAT_Productor>();
}
