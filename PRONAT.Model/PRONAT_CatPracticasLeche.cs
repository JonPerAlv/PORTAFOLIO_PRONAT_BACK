using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatPracticasLeche
{
    public int iIdPracticaLeche { get; set; }

    public string cDescPracticaLeche { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoLechePracticas> PRONAT_InstrumentoLechePracticas { get; set; } = new List<PRONAT_InstrumentoLechePracticas>();
}
