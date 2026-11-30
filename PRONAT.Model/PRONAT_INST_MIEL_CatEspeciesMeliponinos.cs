using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_INST_MIEL_CatEspeciesMeliponinos
{
    public int iIdEspeciesMeliponinos { get; set; }

    public string? cDescEspeciesMeliponinos { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoMielMeliponinaEspecie> PRONAT_InstrumentoMielMeliponinaEspecie { get; set; } = new List<PRONAT_InstrumentoMielMeliponinaEspecie>();
}
