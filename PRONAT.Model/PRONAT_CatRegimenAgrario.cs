using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatRegimenAgrario
{
    public int iCveRegimenAgrario { get; set; }

    public string cDescRegimenAgrario { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_Productor> PRONAT_Productor { get; set; } = new List<PRONAT_Productor>();
}
