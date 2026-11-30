using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatTexturaDTO
{
    public int? iIdTextura { get; set; }

    public string? cDescTextura { get; set; } = null!;

    public bool? bActivo { get; set; }
}
