using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatUnidad
{
    public int iIdUnidad { get; set; }

    public string cDescUnidad { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_EtapaPractica> PRONAT_EtapaPractica { get; set; } = new List<PRONAT_EtapaPractica>();

    public virtual ICollection<PRONAT_EtapaPracticaFrijol> PRONAT_EtapaPracticaFrijol { get; set; } = new List<PRONAT_EtapaPracticaFrijol>();
}
