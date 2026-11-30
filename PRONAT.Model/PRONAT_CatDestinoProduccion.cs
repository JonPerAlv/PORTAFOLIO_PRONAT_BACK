using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatDestinoProduccion
{
    public int iIdDestinoProduccion { get; set; }

    public string cDescDestinoProduccion { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoFrijol> PRONAT_InstrumentoFrijoliIdDestinoProduccion1Navigation { get; set; } = new List<PRONAT_InstrumentoFrijol>();

    public virtual ICollection<PRONAT_InstrumentoFrijol> PRONAT_InstrumentoFrijoliIdDestinoProduccion2Navigation { get; set; } = new List<PRONAT_InstrumentoFrijol>();

    public virtual ICollection<PRONAT_InstrumentoFrijol> PRONAT_InstrumentoFrijoliIdDestinoProduccion3Navigation { get; set; } = new List<PRONAT_InstrumentoFrijol>();

    public virtual ICollection<PRONAT_InstrumentoMaiz> PRONAT_InstrumentoMaiziIdDestinoProduccion1Navigation { get; set; } = new List<PRONAT_InstrumentoMaiz>();

    public virtual ICollection<PRONAT_InstrumentoMaiz> PRONAT_InstrumentoMaiziIdDestinoProduccion2Navigation { get; set; } = new List<PRONAT_InstrumentoMaiz>();

    public virtual ICollection<PRONAT_InstrumentoMaiz> PRONAT_InstrumentoMaiziIdDestinoProduccion3Navigation { get; set; } = new List<PRONAT_InstrumentoMaiz>();
}
