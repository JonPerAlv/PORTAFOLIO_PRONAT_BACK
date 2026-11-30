using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatEspecieDTO
{
    public int iIdEspecie { get; set; }

    public string cDescEspecie { get; set; } = null!;

    public bool bActivo { get; set; }

    //public virtual ICollection<PRONAT_InstrumentoFrijolDTO> PRONAT_InstrumentoFrijol { get; set; } = new List<PRONAT_InstrumentoFrijolDTO>();
}
