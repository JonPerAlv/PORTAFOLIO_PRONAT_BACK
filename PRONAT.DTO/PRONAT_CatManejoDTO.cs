using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatManejoDTO
{
    public int iIdManejo { get; set; }

    public string cDescManejo { get; set; } = null!;

    public bool bActivo { get; set; }

    //public virtual ICollection<PRONAT_InstrumentoFrijolDTO> PRONAT_InstrumentoFrijol { get; set; } = new List<PRONAT_InstrumentoFrijolDTO>();
}
