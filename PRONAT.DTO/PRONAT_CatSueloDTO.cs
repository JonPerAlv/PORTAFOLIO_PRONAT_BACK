using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatSueloDTO
{
    public int iIdSuelo { get; set; }

    public string cDescSuelo { get; set; } = null!;

    public bool bActivo { get; set; }

   // public virtual ICollection<PRONAT_CatSubSueloDTO> PRONAT_CatSubSuelo { get; set; } = new List<PRONAT_CatSubSueloDTO>();
}
