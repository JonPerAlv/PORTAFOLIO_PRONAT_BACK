using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_INST_MIEL_CatProductos
{
    public int iIdProducto { get; set; }

    public int iIdSistema { get; set; }

    public string cDescProducto { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoMielProductos> PRONAT_InstrumentoMielProductos { get; set; } = new List<PRONAT_InstrumentoMielProductos>();

    public virtual PRONAT_INST_MIEL_CatTipoSistema iIdSistemaNavigation { get; set; } = null!;
}
