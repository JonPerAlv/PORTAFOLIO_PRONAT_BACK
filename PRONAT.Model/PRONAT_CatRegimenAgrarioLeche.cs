using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatRegimenAgrarioLeche
{
    public int iIdRegimenAgrarioLeche { get; set; }

    public string cDescRegimenAgrarioLeche { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoLeche> PRONAT_InstrumentoLeche { get; set; } = new List<PRONAT_InstrumentoLeche>();
}
