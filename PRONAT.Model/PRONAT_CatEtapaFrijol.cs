using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatEtapaFrijol
{
    public int iIdEtapa { get; set; }

    public string cDescEtapa { get; set; } = null!;

    public bool bActivo { get; set; }

    public int iOrdenMostrar { get; set; }

    public virtual ICollection<PRONAT_CatPracticaFrijol> PRONAT_CatPracticaFrijol { get; set; } = new List<PRONAT_CatPracticaFrijol>();

    public virtual ICollection<PRONAT_EtapaPracticaFrijol> PRONAT_EtapaPracticaFrijol { get; set; } = new List<PRONAT_EtapaPracticaFrijol>();

    public virtual ICollection<PRONAT_GastosEtapaFrijol> PRONAT_GastosEtapaFrijol { get; set; } = new List<PRONAT_GastosEtapaFrijol>();

    public virtual ICollection<PRONAT_LaboresFrijol> PRONAT_LaboresFrijol { get; set; } = new List<PRONAT_LaboresFrijol>();
}
