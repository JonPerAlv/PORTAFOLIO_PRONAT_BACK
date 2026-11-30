using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatSistemaProductivo
{
    public int iIdSistProd { get; set; }

    public string cDescSistProd { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoLeche> PRONAT_InstrumentoLeche { get; set; } = new List<PRONAT_InstrumentoLeche>();
}
