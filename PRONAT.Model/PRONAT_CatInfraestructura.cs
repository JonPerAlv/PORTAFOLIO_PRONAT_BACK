using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatInfraestructura
{
    public int iIdInfraestructura { get; set; }

    public string cDescInfraestructura { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoLecheInfraestructura> PRONAT_InstrumentoLecheInfraestructura { get; set; } = new List<PRONAT_InstrumentoLecheInfraestructura>();
}
