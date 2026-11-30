using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatRegimenHidricoFrijol
{
    public int iIdRegimenHidrico { get; set; }

    public string cDescRegimenHidrico { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoFrijol> PRONAT_InstrumentoFrijol { get; set; } = new List<PRONAT_InstrumentoFrijol>();
}
