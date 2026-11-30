using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatTipoSuplementacion
{
    public int iIdTipoSuplementacion { get; set; }

    public string cDescTipoSuplementacion { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoLecheTipoSuplementacion> PRONAT_InstrumentoLecheTipoSuplementacion { get; set; } = new List<PRONAT_InstrumentoLecheTipoSuplementacion>();
}
