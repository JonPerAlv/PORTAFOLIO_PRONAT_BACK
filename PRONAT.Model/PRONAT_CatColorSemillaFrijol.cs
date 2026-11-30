using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatColorSemillaFrijol
{
    public int iIdColorSemilla { get; set; }

    public string cDescColorSemilla { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_CatColorVariedadSemilla> PRONAT_CatColorVariedadSemilla { get; set; } = new List<PRONAT_CatColorVariedadSemilla>();

    public virtual ICollection<PRONAT_InstrumentoFrijol> PRONAT_InstrumentoFrijol { get; set; } = new List<PRONAT_InstrumentoFrijol>();
}
