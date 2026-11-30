using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_MapeoPredioProductoresXTecnicoDTO
{
    public int? iCveTecnico { get; set; }

    public int? iCveProductor { get; set; }
    public string? cCURP { get; set; }


    public double? fLatitud { get; set; }

    public double? fLongitud { get; set; }

}
