using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatPracticaOrdena
{
    public int iIdPracticaOrdena { get; set; }

    public string cDescPracticaOrdena { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoLechePracticaOrdena> PRONAT_InstrumentoLechePracticaOrdena { get; set; } = new List<PRONAT_InstrumentoLechePracticaOrdena>();
}
