using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_INST_MIEL_CatLimitesDTO
{
    public int iIdLimite { get; set; }

    public int iIdSistema { get; set; }

    public int iIdTipoLimite { get; set; }

    public double fMinimo { get; set; }

    public double fMaximo { get; set; }

    public bool bActivo { get; set; }
    /*

    public virtual PRONAT_INST_MIEL_CatTipoSistema iIdSistemaNavigation { get; set; } = null!;

    public virtual PRONAT_INST_MIEL_CatTipoLimite iIdTipoLimiteNavigation { get; set; } = null!;
    */
}
