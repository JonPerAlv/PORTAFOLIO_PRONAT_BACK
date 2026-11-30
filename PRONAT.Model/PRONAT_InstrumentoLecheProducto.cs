using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_InstrumentoLecheProducto
{
    public long iIdInstrumentoLecheProducto { get; set; }

    public long iIdInstrumentoLeche { get; set; }

    public int iIdProducto { get; set; }

    public virtual PRONAT_InstrumentoLeche iIdInstrumentoLecheNavigation { get; set; } = null!;

    public virtual PRONAT_CatProducto iIdProductoNavigation { get; set; } = null!;
}
