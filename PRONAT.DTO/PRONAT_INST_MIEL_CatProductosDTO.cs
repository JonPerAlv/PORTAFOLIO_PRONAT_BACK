using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_INST_MIEL_CatProductosDTO
{
    public int iIdProducto { get; set; }

    public int iIdSistema { get; set; }

    public string cDescProducto { get; set; } = null!;

    public bool bActivo { get; set; }

    //public virtual PRONAT_INST_MIEL_CatTipoSistema iIdSistemaNavigation { get; set; } = null!;
}
