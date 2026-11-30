using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatTipoOrdenadora
{
    public int iIdTipoOrdenadora { get; set; }

    public string cDescTipoOrdenadora { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoLeche> PRONAT_InstrumentoLeche { get; set; } = new List<PRONAT_InstrumentoLeche>();
}
