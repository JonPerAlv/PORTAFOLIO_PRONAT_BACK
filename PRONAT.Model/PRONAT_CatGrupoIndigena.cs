using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatGrupoIndigena
{
    public int iCveGrupoIndigena { get; set; }

    public string? cDescGrupoIndigena { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<PRONAT_Productor> PRONAT_Productor { get; set; } = new List<PRONAT_Productor>();

    public virtual ICollection<PRONAT_Tecnico> PRONAT_Tecnico { get; set; } = new List<PRONAT_Tecnico>();
}
