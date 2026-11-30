using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatArregloSiembra
{
    public int iIdArregloSiembra { get; set; }

    public string cDescArregloSiembra { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoFrijol> PRONAT_InstrumentoFrijol { get; set; } = new List<PRONAT_InstrumentoFrijol>();
}
