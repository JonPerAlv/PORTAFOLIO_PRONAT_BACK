using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatProducto
{
    public int iIdProducto { get; set; }

    public string cDescProducto { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoLecheProducto> PRONAT_InstrumentoLecheProducto { get; set; } = new List<PRONAT_InstrumentoLecheProducto>();
}
