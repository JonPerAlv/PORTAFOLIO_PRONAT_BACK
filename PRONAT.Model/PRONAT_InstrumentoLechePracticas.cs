using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_InstrumentoLechePracticas
{
    public long iIdIntrumentoLechePractica { get; set; }

    public long iIdInstrumentoLeche { get; set; }

    public int iIdPractica { get; set; }

    public int iIdMes { get; set; }

    public virtual PRONAT_InstrumentoLeche iIdInstrumentoLecheNavigation { get; set; } = null!;

    public virtual PRONAT_CatMeses iIdMesNavigation { get; set; } = null!;

    public virtual PRONAT_CatPracticasLeche iIdPracticaNavigation { get; set; } = null!;
}
