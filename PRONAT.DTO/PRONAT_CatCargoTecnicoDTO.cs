using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatCargoTecnicoDTO
{
    public int? iCveCargoTecnico { get; set; }

    public string? cDescCargoTecnico { get; set; }

    public bool? bActivo { get; set; }

    //public virtual ICollection<PRONAT_Tecnico> PRONAT_Tecnico { get; set; } = new List<PRONAT_Tecnico>();
}
