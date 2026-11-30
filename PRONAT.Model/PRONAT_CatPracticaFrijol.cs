using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatPracticaFrijol
{
    public int iIdPractica { get; set; }

    public int iIdEtapaFrijol { get; set; }

    public string cDescPractica { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_CatInsumoFrijol> PRONAT_CatInsumoFrijol { get; set; } = new List<PRONAT_CatInsumoFrijol>();

    public virtual ICollection<PRONAT_EtapaPracticaFrijol> PRONAT_EtapaPracticaFrijol { get; set; } = new List<PRONAT_EtapaPracticaFrijol>();

    public virtual PRONAT_CatEtapaFrijol iIdEtapaFrijolNavigation { get; set; } = null!;
}
