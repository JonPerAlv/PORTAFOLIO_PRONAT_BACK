using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_INST_MIEL_CatServiciosDTO
{
    public int iIdServicio { get; set; }

    public int iIdSistema { get; set; }

    public string cDescServicio { get; set; } = null!;

    public bool bActivo { get; set; }

    //public virtual PRONAT_INST_MIEL_CatTipoSistema iIdSistemaNavigation { get; set; } = null!;
}
