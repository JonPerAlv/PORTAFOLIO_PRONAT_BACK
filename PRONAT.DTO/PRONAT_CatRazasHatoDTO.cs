using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatRazasHatoDTO
{
    public int iIdRazasHato { get; set; }

    public string cDescRazasHato { get; set; } = null!;

    public bool bActivo { get; set; }

    //public virtual ICollection<PRONAT_InstrumentoLeche> PRONAT_InstrumentoLeche { get; set; } = new List<PRONAT_InstrumentoLeche>();
}
