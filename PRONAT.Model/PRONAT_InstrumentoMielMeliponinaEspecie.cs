using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_InstrumentoMielMeliponinaEspecie
{
    public long iIdMielMeliponinaEspecie { get; set; }

    public long iIdMielMeliponina { get; set; }

    public int iIdEspecie { get; set; }

    public string cNombreEspecie { get; set; } = null!;

    public int iIdCaja { get; set; }

    public string? cTipoCaja { get; set; }

    public int iColoniasEspecie { get; set; }

    public int iIdPrimerColonia { get; set; }

    public virtual PRONAT_INST_MIEL_CatTipoCaja iIdCajaNavigation { get; set; } = null!;

    public virtual PRONAT_INST_MIEL_CatEspeciesMeliponinos iIdEspecieNavigation { get; set; } = null!;

    public virtual PRONAT_InstrumentoMiel_Meliponina iIdMielMeliponinaNavigation { get; set; } = null!;

    public virtual PRONAT_INST_MIEL_CatPrimerColonia iIdPrimerColoniaNavigation { get; set; } = null!;
}
