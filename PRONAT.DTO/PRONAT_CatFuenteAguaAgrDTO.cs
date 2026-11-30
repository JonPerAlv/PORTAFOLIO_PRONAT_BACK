using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatFuenteAguaAgrDTO
{
    public int iIdFuenteAguaAgr { get; set; }

    public string cDescFuenteAguaAgr { get; set; } = null!;

    public bool bActivo { get; set; }
}
