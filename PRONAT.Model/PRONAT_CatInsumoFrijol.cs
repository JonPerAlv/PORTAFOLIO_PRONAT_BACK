using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatInsumoFrijol
{
    public int iIdInsumo { get; set; }

    public int iIdPracticaFrijol { get; set; }

    public string cDescInsumo { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_EtapaPracticaFrijol> PRONAT_EtapaPracticaFrijol { get; set; } = new List<PRONAT_EtapaPracticaFrijol>();

    public virtual PRONAT_CatPracticaFrijol iIdPracticaFrijolNavigation { get; set; } = null!;
}
