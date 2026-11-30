using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatPracticaOrdenaDTO
{
    public int iIdPracticaOrdena { get; set; }

    public string cDescPracticaOrdena { get; set; } = null!;

    public bool bActivo { get; set; }
}
