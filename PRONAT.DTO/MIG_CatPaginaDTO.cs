using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class MIG_CatPaginaDTO
{
    public int? iCvePagina { get; set; }

    public int? iCveHerramienta { get; set; }

    public string? cRuta { get; set; }

    public bool? bActivo { get; set; }

    //public virtual ICollection<MIG_RolOperacion> MIG_RolOperacion { get; set; } = new List<MIG_RolOperacion>();

    //public virtual MIG_CatHerramienta? iCveHerramientaNavigation { get; set; }
}
