using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatOtrosIngresosDTO
{
    public int iIdOtrosIngresos { get; set; }

    public string cDescOtrosIngresos { get; set; } = null!;

    public bool bActivo { get; set; }

    //public virtual ICollection<PRONAT_InstrumentoLecheDTO> PRONAT_InstrumentoLeche { get; set; } = new List<PRONAT_InstrumentoLecheDTO>();
}
