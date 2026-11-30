using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_INST_MIEL_CatServicios
{
    public int iIdServicio { get; set; }

    public int iIdSistema { get; set; }

    public string cDescServicio { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoMielServicios> PRONAT_InstrumentoMielServicios { get; set; } = new List<PRONAT_InstrumentoMielServicios>();

    public virtual PRONAT_INST_MIEL_CatTipoSistema iIdSistemaNavigation { get; set; } = null!;
}
