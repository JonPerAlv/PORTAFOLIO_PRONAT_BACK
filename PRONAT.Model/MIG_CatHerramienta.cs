using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class MIG_CatHerramienta
{
    public int iCveHerramienta { get; set; }

    public string? cDescHerramienta { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<MIG_CatPagina> MIG_CatPagina { get; set; } = new List<MIG_CatPagina>();
}
