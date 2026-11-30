using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatCategoriaSemillaDTO
{
    public int iIdCategoriaSemilla { get; set; }

    public string cDescCategoriaSemilla { get; set; } = null!;

    public bool bActivo { get; set; }

    //public virtual ICollection<PRONAT_InstrumentoFrijolDTO> PRONAT_InstrumentoFrijol { get; set; } = new List<PRONAT_InstrumentoFrijolDTO>();
}
