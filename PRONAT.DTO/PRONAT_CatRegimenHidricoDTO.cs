using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatRegimenHidricoDTO
{
    public int? iCveRegimenHidrico { get; set; }

    public string? cDescRegimenHidrico { get; set; } = null!;

    public bool? bActivo { get; set; }

    //public virtual ICollection<PRONAT_Predio> PRONAT_Predio { get; set; } = new List<PRONAT_Predio>();
}
