using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatPendienteDTO
{
    public int iIdPendiente { get; set; }

    public string cDescPendiente { get; set; } = null!;

    public bool bActivo { get; set; }
}
