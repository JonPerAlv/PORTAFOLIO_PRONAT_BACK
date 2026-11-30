using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_INST_MIEL_CatTipoLimite
{
    public int iIdTipoLimite { get; set; }

    public string? cDescTipoLimite { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<PRONAT_INST_MIEL_CatLimites> PRONAT_INST_MIEL_CatLimites { get; set; } = new List<PRONAT_INST_MIEL_CatLimites>();
}
