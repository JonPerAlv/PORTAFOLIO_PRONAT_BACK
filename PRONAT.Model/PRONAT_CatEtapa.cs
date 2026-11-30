using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatEtapa
{
    public int iIdEtapa { get; set; }

    public string cDescEtapa { get; set; } = null!;

    public bool bActivo { get; set; }

    public int iOrdenMostrar { get; set; }

    public virtual ICollection<PRONAT_CatPractica> PRONAT_CatPractica { get; set; } = new List<PRONAT_CatPractica>();

    public virtual ICollection<PRONAT_EtapaPractica> PRONAT_EtapaPractica { get; set; } = new List<PRONAT_EtapaPractica>();

    public virtual ICollection<PRONAT_GastosEtapaMaiz> PRONAT_GastosEtapaMaiz { get; set; } = new List<PRONAT_GastosEtapaMaiz>();

    public virtual ICollection<PRONAT_LaboresMaiz> PRONAT_LaboresMaiz { get; set; } = new List<PRONAT_LaboresMaiz>();
}
