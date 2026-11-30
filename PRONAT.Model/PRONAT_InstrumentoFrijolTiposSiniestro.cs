using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_InstrumentoFrijolTiposSiniestro
{
    public int iIdIntrumentoFrijolTipoSiniestro { get; set; }

    public long iIdIntrumentoFrijol { get; set; }

    public int iIdTipoSiniestro { get; set; }

    public virtual PRONAT_InstrumentoFrijol iIdIntrumentoFrijolNavigation { get; set; } = null!;

    public virtual PRONAT_CatTipoSiniestro iIdTipoSiniestroNavigation { get; set; } = null!;
}
