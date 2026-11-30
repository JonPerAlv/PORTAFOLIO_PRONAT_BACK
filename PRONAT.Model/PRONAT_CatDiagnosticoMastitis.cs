using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatDiagnosticoMastitis
{
    public int iIdDiagnosticoMastitis { get; set; }

    public string cDescDiagnosticoMastitis { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoLecheDiagnosticoMastitis> PRONAT_InstrumentoLecheDiagnosticoMastitis { get; set; } = new List<PRONAT_InstrumentoLecheDiagnosticoMastitis>();
}
