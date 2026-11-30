using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class MIG_EstatusPageDTO
{
    public int? iCveRegistro { get; set; }

    public int? iCveCatEstatusPage { get; set; }

    public DateTime? dFechaAplicacion { get; set; }

    public bool? bActivo { get; set; }

    //public virtual MIG_CatEstatusPage iCveCatEstatusPageNavigation { get; set; } = null!;
}
