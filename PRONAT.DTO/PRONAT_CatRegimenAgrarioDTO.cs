using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatRegimenAgrarioDTO
{
    public int? iCveRegimenAgrario { get; set; }

    public string? cDescRegimenAgrario { get; set; } = null!;

    public bool? bActivo { get; set; }
}
