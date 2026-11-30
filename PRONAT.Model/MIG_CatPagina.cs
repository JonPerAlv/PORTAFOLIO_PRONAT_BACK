using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class MIG_CatPagina
{
    public int iCvePagina { get; set; }

    public int? iCveHerramienta { get; set; }

    public string? cRuta { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<MIG_RolOperacion> MIG_RolOperacion { get; set; } = new List<MIG_RolOperacion>();

    public virtual MIG_CatHerramienta? iCveHerramientaNavigation { get; set; }
}
