using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatCategoriaCultivoDTO
{
    public int? iCveCategoriaCultivo { get; set; }

    public string? cDescCategoriaCultivo { get; set; }

    public bool? bActivo { get; set; }

    //public virtual ICollection<PRONAT_CatCultivoSistema> PRONAT_CatCultivoSistema { get; set; } = new List<PRONAT_CatCultivoSistema>();
}
