using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_INST_MIEL_CatPresenciaAgroquimicos
{
    public int iIdPresenciaAgroquimicos { get; set; }

    public string? cDescPresenciaAgroquimicos { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoMiel_Apis> PRONAT_InstrumentoMiel_Apis { get; set; } = new List<PRONAT_InstrumentoMiel_Apis>();

    public virtual ICollection<PRONAT_InstrumentoMiel_Meliponina> PRONAT_InstrumentoMiel_Meliponina { get; set; } = new List<PRONAT_InstrumentoMiel_Meliponina>();
}
