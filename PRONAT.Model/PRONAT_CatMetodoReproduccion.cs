using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatMetodoReproduccion
{
    public int iIdMetodoReproduccion { get; set; }

    public string cDescMetodoReproduccion { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoLeche> PRONAT_InstrumentoLeche { get; set; } = new List<PRONAT_InstrumentoLeche>();
}
