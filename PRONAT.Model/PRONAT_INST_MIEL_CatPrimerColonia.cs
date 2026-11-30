using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_INST_MIEL_CatPrimerColonia
{
    public int iIdPrimerColonia { get; set; }

    public string? cDescPrimerColonia { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoMielMeliponinaEspecie> PRONAT_InstrumentoMielMeliponinaEspecie { get; set; } = new List<PRONAT_InstrumentoMielMeliponinaEspecie>();
}
