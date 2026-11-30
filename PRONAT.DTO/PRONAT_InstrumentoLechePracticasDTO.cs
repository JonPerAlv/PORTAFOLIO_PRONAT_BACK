using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_InstrumentoLechePracticasDTO
{
    public long iIdIntrumentoLechePractica { get; set; }

    public long iIdInstrumentoLeche { get; set; }

    public int iIdPractica { get; set; }
    public int iIdMes { get; set; }

    /*
    public virtual PRONAT_InstrumentoLecheD iIdInstrumentoLecheNavigation { get; set; } = null!;
    */
    public virtual PRONAT_CatMesesDTO iIdMesNavigation { get; set; } = null!;

    public virtual PRONAT_CatPracticasLecheDTO iIdPracticaNavigation { get; set; } = null!;
    
}
