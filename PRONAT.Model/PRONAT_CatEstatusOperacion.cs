using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatEstatusOperacion
{
    public int iCveEstatusOperacion { get; set; }

    public string cTipoEstatusOperacion { get; set; } = null!;

    public string? cDescEstatusOperacion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_ECA> PRONAT_ECA { get; set; } = new List<PRONAT_ECA>();

    public virtual ICollection<PRONAT_Predio> PRONAT_Predio { get; set; } = new List<PRONAT_Predio>();

    public virtual ICollection<PRONAT_Productor> PRONAT_Productor { get; set; } = new List<PRONAT_Productor>();

    public virtual ICollection<PRONAT_Tecnico> PRONAT_Tecnico { get; set; } = new List<PRONAT_Tecnico>();
}
