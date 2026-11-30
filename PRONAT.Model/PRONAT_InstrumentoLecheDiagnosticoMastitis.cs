using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_InstrumentoLecheDiagnosticoMastitis
{
    public long iIdInstrumentoLecheDiagnosticoMastitis { get; set; }

    public long iIdInstrumentoLeche { get; set; }

    public int iIdDiagnosticoMastitis { get; set; }

    public virtual PRONAT_CatDiagnosticoMastitis iIdDiagnosticoMastitisNavigation { get; set; } = null!;

    public virtual PRONAT_InstrumentoLeche iIdInstrumentoLecheNavigation { get; set; } = null!;
}
