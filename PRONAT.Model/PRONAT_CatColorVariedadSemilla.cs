using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatColorVariedadSemilla
{
    public int iIdColorVariedadSemilla { get; set; }

    public int iIdColorSemilla { get; set; }

    public string cDescColorVariedadSemilla { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoFrijol> PRONAT_InstrumentoFrijol { get; set; } = new List<PRONAT_InstrumentoFrijol>();

    public virtual PRONAT_CatColorSemillaFrijol iIdColorSemillaNavigation { get; set; } = null!;
}
