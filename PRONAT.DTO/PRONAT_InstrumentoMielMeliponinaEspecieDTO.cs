using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_InstrumentoMielMeliponinaEspecieDTO
{
    public long iIdMielMeliponinaEspecie { get; set; }

    public long iIdMielMeliponina { get; set; }

    public int iIdEspecie { get; set; }

    public string cNombreEspecie { get; set; } = null!;

    public int iIdCaja { get; set; }

    public string? cTipoCaja { get; set; }

    public int iColoniasEspecie { get; set; }

    public int iIdPrimerColonia { get; set; }
    
    public virtual PRONAT_INST_MIEL_CatTipoCajaDTO TipoCaja { get; set; } = null!;
    public virtual PRONAT_INST_MIEL_CatPrimerColoniaDTO PrimerColonia { get; set; } = null!;
    /*
    public virtual PRONAT_INST_MIEL_CatEspeciesMeliponinosDTO iIdEspecieNavigation { get; set; } = null!;

    public virtual PRONAT_InstrumentoMiel_MeliponinaDTO iIdMielMeliponinaNavigation { get; set; } = null!;

    
    */
}
