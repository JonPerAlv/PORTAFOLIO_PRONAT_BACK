using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatColorSemillaFrijolDTO
{
    public int iIdColorSemilla { get; set; }

    public string cDescColorSemilla { get; set; } = null!;

    public bool bActivo { get; set; }

    //public virtual ICollection<PRONAT_CatColorVariedadSemillaDTO> PRONAT_CatColorVariedadSemilla { get; set; } = new List<PRONAT_CatColorVariedadSemillaDTO>();

    //public virtual ICollection<PRONAT_InstrumentoFrijolDTO> PRONAT_InstrumentoFrijol { get; set; } = new List<PRONAT_InstrumentoFrijolDTO>();
}
