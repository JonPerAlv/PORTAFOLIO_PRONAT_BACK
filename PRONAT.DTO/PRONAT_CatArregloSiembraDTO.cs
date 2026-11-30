using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatArregloSiembraDTO
{
    public int iIdArregloSiembra { get; set; }

    public string cDescArregloSiembra { get; set; } = null!;

    public bool bActivo { get; set; }

    //public virtual ICollection<PRONAT_InstrumentoFrijolDTO> PRONAT_InstrumentoFrijol { get; set; } = new List<PRONAT_InstrumentoFrijolDTO>();
}
