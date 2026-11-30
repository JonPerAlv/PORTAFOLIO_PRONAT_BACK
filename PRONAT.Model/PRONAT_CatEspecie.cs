using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatEspecie
{
    public int iIdEspecie { get; set; }

    public string cDescEspecie { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoFrijol> PRONAT_InstrumentoFrijol { get; set; } = new List<PRONAT_InstrumentoFrijol>();
}
