using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatCategoriaCultivo
{
    public int iCveCategoriaCultivo { get; set; }

    public string? cDescCategoriaCultivo { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_CatCultivoSistema> PRONAT_CatCultivoSistema { get; set; } = new List<PRONAT_CatCultivoSistema>();

    public virtual ICollection<PRONAT_ECA> PRONAT_ECA { get; set; } = new List<PRONAT_ECA>();

    public virtual ICollection<PRONAT_Predio> PRONAT_Predio { get; set; } = new List<PRONAT_Predio>();

    public virtual ICollection<PRONAT_Tecnico> PRONAT_Tecnico { get; set; } = new List<PRONAT_Tecnico>();
}
