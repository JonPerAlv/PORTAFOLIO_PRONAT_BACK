using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatColorVariedadSemillaDTO
{
    public int iIdColorVariedadSemilla { get; set; }

    public int iIdColorSemilla { get; set; }

    public string cDescColorVariedadSemilla { get; set; } = null!;

    public bool bActivo { get; set; }

    /*
    public virtual ICollection<PRONAT_InstrumentoFrijolDTO> PRONAT_InstrumentoFrijol { get; set; } = new List<PRONAT_InstrumentoFrijol>();

    public virtual PRONAT_CatColorSemillaFrijolDTO iIdColorSemillaNavigation { get; set; } = null!;
    */
}
