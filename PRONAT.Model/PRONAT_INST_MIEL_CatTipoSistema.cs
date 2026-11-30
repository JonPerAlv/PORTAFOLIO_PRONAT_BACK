using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_INST_MIEL_CatTipoSistema
{
    public int iIdTipoSistema { get; set; }

    public string? cDescTipoSistema { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<PRONAT_INST_MIEL_CatLimites> PRONAT_INST_MIEL_CatLimites { get; set; } = new List<PRONAT_INST_MIEL_CatLimites>();

    public virtual ICollection<PRONAT_INST_MIEL_CatPracticasAgroecologicas> PRONAT_INST_MIEL_CatPracticasAgroecologicas { get; set; } = new List<PRONAT_INST_MIEL_CatPracticasAgroecologicas>();

    public virtual ICollection<PRONAT_INST_MIEL_CatProductos> PRONAT_INST_MIEL_CatProductos { get; set; } = new List<PRONAT_INST_MIEL_CatProductos>();

    public virtual ICollection<PRONAT_INST_MIEL_CatServicios> PRONAT_INST_MIEL_CatServicios { get; set; } = new List<PRONAT_INST_MIEL_CatServicios>();
}
