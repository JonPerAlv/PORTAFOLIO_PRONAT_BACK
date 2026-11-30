using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_InstrumentoLecheProductoDTO
{
    public long iIdInstrumentoLecheProducto { get; set; }

    public long iIdInstrumentoLeche { get; set; }

    public int iIdProducto { get; set; }

    /*
    public virtual PRONAT_InstrumentoLecheDTO iIdInstrumentoLecheNavigation { get; set; } = null!;

    public virtual PRONAT_CatProductoDTO iIdProductoNavigation { get; set; } = null!;
    */
}
