using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_INST_MIEL_CatPracticasAgroecologicas
{
    public int iIdPractica { get; set; }

    public int iIdSistema { get; set; }

    public string cDescPractica { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoMielApisPracticasAgroecologicas> PRONAT_InstrumentoMielApisPracticasAgroecologicas { get; set; } = new List<PRONAT_InstrumentoMielApisPracticasAgroecologicas>();

    public virtual ICollection<PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas> PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas { get; set; } = new List<PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas>();

    public virtual PRONAT_INST_MIEL_CatTipoSistema iIdSistemaNavigation { get; set; } = null!;
}
