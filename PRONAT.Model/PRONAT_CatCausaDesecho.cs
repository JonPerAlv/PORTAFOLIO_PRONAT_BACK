using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatCausaDesecho
{
    public int iIdCausaDesecho { get; set; }

    public string cDescCausaDesecho { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoLecheCausaDesecho> PRONAT_InstrumentoLecheCausaDesecho { get; set; } = new List<PRONAT_InstrumentoLecheCausaDesecho>();
}
