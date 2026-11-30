using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatMetodoReproduccionDTO
{
    public int iIdMetodoReproduccion { get; set; }

    public string cDescMetodoReproduccion { get; set; } = null!;

    public bool bActivo { get; set; }

    //public virtual ICollection<PRONAT_InstrumentoLeche> PRONAT_InstrumentoLeche { get; set; } = new List<PRONAT_InstrumentoLeche>();
}
