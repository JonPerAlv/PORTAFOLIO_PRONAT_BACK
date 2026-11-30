using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatPorcentajeSiniestro
{
    public int iIdPorcentajeSiniestro { get; set; }

    public string cDescPorcentajeSiniestro { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoFrijol> PRONAT_InstrumentoFrijol { get; set; } = new List<PRONAT_InstrumentoFrijol>();

    public virtual ICollection<PRONAT_InstrumentoMaiz> PRONAT_InstrumentoMaiz { get; set; } = new List<PRONAT_InstrumentoMaiz>();
}
