using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class MIG_CatHerramientaDTO
{
    public int? iCveHerramienta { get; set; }

    public string? cDescHerramienta { get; set; }

    public bool? bActivo { get; set; }

    //public virtual ICollection<MIG_CatPagina> MIG_CatPagina { get; set; } = new List<MIG_CatPagina>();
}
