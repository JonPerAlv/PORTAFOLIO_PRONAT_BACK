using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatCategoriaSemilla
{
    public int iIdCategoriaSemilla { get; set; }

    public string cDescCategoriaSemilla { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoFrijol> PRONAT_InstrumentoFrijol { get; set; } = new List<PRONAT_InstrumentoFrijol>();
}
