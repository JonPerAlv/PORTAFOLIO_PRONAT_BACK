using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_InstrumentoFrijolTiposSiniestroDTO
{
    public int iIdIntrumentoFrijolTipoSiniestro { get; set; }

    public long iIdIntrumentoFrijol { get; set; }

    public int iIdTipoSiniestro { get; set; }

    /*
    public virtual PRONAT_InstrumentoFrijolDTO iIdIntrumentoFrijolNavigation { get; set; } = null!;

    public virtual PRONAT_CatTipoSiniestroDTO iIdTipoSiniestroNavigation { get; set; } = null!;
    */
}
