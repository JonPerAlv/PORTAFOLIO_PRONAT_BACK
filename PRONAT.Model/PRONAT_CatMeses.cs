using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatMeses
{
    public int iIdMes { get; set; }

    public string cDescMes { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_EtapaPractica> PRONAT_EtapaPractica { get; set; } = new List<PRONAT_EtapaPractica>();

    public virtual ICollection<PRONAT_EtapaPracticaFrijol> PRONAT_EtapaPracticaFrijol { get; set; } = new List<PRONAT_EtapaPracticaFrijol>();

    public virtual ICollection<PRONAT_InstrumentoLechePracticas> PRONAT_InstrumentoLechePracticas { get; set; } = new List<PRONAT_InstrumentoLechePracticas>();
}
