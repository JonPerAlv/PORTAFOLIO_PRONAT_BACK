using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas
{
    public long iIdIntMielMeliponinaPractica { get; set; }

    public long iIdIntMielMeliponina { get; set; }

    public int iIdPractica { get; set; }

    public virtual PRONAT_InstrumentoMiel_Meliponina iIdIntMielMeliponinaNavigation { get; set; } = null!;

    public virtual PRONAT_INST_MIEL_CatPracticasAgroecologicas iIdPracticaNavigation { get; set; } = null!;
}
