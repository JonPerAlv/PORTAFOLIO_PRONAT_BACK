using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatEnfermedadTrastorno
{
    public int iIdEnfermedadTrastorno { get; set; }

    public string cDescEnfermedadTrastorno { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoLecheEnfermedadTrastorno> PRONAT_InstrumentoLecheEnfermedadTrastorno { get; set; } = new List<PRONAT_InstrumentoLecheEnfermedadTrastorno>();
}
