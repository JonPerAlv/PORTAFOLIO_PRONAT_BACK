using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatCultivoSistemaDTO
{
    public int? iCveCultivoSistema { get; set; }

    public int? iCveCategoriaCultivo { get; set; }

    public string? cDescCultivoSistema { get; set; }

    public string? cClave { get; set; }

    public bool? bActivo { get; set; }

   // public virtual PRONAT_CatCategoriaCultivo iCveCategoriaCultivoNavigation { get; set; } = null!;
}
