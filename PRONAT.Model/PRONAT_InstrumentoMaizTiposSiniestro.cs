using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_InstrumentoMaizTiposSiniestro
{
    public int iIdIntrumentoMaizTipoSiniestro { get; set; }

    public long iIdIntrumentoMaiz { get; set; }

    public int iIdTipoSiniestro { get; set; }

    public virtual PRONAT_InstrumentoMaiz iIdIntrumentoMaizNavigation { get; set; } = null!;

    public virtual PRONAT_CatTipoSiniestro iIdTipoSiniestroNavigation { get; set; } = null!;
}
