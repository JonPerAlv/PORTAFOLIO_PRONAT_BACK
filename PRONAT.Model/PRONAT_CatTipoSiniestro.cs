using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatTipoSiniestro
{
    public int iIdTipoSiniestro { get; set; }

    public string cDescTipoSiniestro { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoFrijolTiposSiniestro> PRONAT_InstrumentoFrijolTiposSiniestro { get; set; } = new List<PRONAT_InstrumentoFrijolTiposSiniestro>();

    public virtual ICollection<PRONAT_InstrumentoMaizTiposSiniestro> PRONAT_InstrumentoMaizTiposSiniestro { get; set; } = new List<PRONAT_InstrumentoMaizTiposSiniestro>();
}
