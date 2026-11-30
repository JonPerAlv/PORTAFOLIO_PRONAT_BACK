using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatRegimenHidrico
{
    public int iCveRegimenHidrico { get; set; }

    public string cDescRegimenHidrico { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_ECA> PRONAT_ECA { get; set; } = new List<PRONAT_ECA>();

    public virtual ICollection<PRONAT_Predio> PRONAT_Predio { get; set; } = new List<PRONAT_Predio>();
}
