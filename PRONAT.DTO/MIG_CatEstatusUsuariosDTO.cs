using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class MIG_CatEstatusUsuariosDTO
{
    public int? iCveEstatus { get; set; }

    public string? cDescEstatus { get; set; }

    public bool? bActivo { get; set; }

    //public virtual ICollection<MIG_Usuarios> MIG_Usuarios { get; set; } = new List<MIG_Usuarios>();
}
