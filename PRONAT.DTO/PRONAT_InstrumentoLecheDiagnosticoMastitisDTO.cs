using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_InstrumentoLecheDiagnosticoMastitisDTO
{
    public long iIdInstrumentoLecheDiagnosticoMastitis { get; set; }

    public long iIdInstrumentoLeche { get; set; }

    public int iIdDiagnosticoMastitis { get; set; }

    /*
    public virtual PRONAT_CatDiagnosticoMastitisDTO iIdDiagnosticoMastitisNavigation { get; set; } = null!;

    public virtual PRONAT_InstrumentoLecheDTO iIdInstrumentoLecheNavigation { get; set; } = null!;
    */
}
