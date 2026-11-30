using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatCausaDesechoDTO
{
    public int iIdCausaDesecho { get; set; }

    public string cDescCausaDesecho { get; set; } = null!;

    public bool bActivo { get; set; }
}
