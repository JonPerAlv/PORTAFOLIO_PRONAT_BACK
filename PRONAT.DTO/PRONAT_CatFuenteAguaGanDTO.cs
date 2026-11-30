using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatFuenteAguaGanDTO
{
    public int iIdFuenteAguaGan { get; set; }

    public string cDescFuenteAguaGan { get; set; } = null!;

    public bool bActivo { get; set; }
}
