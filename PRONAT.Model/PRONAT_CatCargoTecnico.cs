using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatCargoTecnico
{
    public int iCveCargoTecnico { get; set; }

    public string? cDescCargoTecnico { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_Tecnico> PRONAT_Tecnico { get; set; } = new List<PRONAT_Tecnico>();
}
