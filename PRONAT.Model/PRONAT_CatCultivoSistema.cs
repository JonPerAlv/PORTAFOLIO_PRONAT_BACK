using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatCultivoSistema
{
    public int iCveCultivoSistema { get; set; }

    public int iCveCategoriaCultivo { get; set; }

    public string? cDescCultivoSistema { get; set; }

    public string? cClave { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_ECA> PRONAT_ECA { get; set; } = new List<PRONAT_ECA>();

    public virtual ICollection<PRONAT_Predio> PRONAT_Predio { get; set; } = new List<PRONAT_Predio>();

    public virtual ICollection<PRONAT_Tecnico> PRONAT_Tecnico { get; set; } = new List<PRONAT_Tecnico>();

    public virtual PRONAT_CatCategoriaCultivo iCveCategoriaCultivoNavigation { get; set; } = null!;
}
