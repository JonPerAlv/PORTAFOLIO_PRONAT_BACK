using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatTipoRegistro
{
    public int iIdTipoRegistro { get; set; }

    public string cDescTipoRegistro { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoLecheTipoRegistro> PRONAT_InstrumentoLecheTipoRegistro { get; set; } = new List<PRONAT_InstrumentoLecheTipoRegistro>();
}
