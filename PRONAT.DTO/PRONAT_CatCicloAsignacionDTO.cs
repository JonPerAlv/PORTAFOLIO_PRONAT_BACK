using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatCicloAsignacionDTO
{
    public int? iCveCicloAsignacion { get; set; }

    public int? iAnio { get; set; }

    public int? iMes { get; set; }

    public bool? bActivo { get; set; }

    //public virtual ICollection<PRONAT_ProductorAsignacion> PRONAT_ProductorAsignacion { get; set; } = new List<PRONAT_ProductorAsignacion>();
}
