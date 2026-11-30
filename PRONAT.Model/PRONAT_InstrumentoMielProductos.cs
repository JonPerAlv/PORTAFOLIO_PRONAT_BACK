using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_InstrumentoMielProductos
{
    public long iIdInstrumentoMielProducto { get; set; }

    public long iIdInstrumentoMiel { get; set; }

    public int iIdProducto { get; set; }

    public virtual PRONAT_InstrumentoMiel iIdInstrumentoMielNavigation { get; set; } = null!;

    public virtual PRONAT_INST_MIEL_CatProductos iIdProductoNavigation { get; set; } = null!;
}
