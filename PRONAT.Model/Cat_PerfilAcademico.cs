using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class Cat_PerfilAcademico
{
    public int iCvePerfilAcademico { get; set; }

    public string? cDescPerfilAcademico { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<PRONAT_Tecnico> PRONAT_Tecnico { get; set; } = new List<PRONAT_Tecnico>();
}
