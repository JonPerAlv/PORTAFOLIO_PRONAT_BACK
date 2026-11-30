using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_INST_MIEL_CatTipoSistemaDTO
{
    public int iIdTipoSistema { get; set; }

    public string? cDescTipoSistema { get; set; }

    public bool? bActivo { get; set; }
    /*

    public virtual ICollection<PRONAT_INST_MIEL_CatLimitesDTO> PRONAT_INST_MIEL_CatLimites { get; set; } = new List<PRONAT_INST_MIEL_CatLimitesDTO>();

    public virtual ICollection<PRONAT_INST_MIEL_CatProductosDTO> PRONAT_INST_MIEL_CatProductos { get; set; } = new List<PRONAT_INST_MIEL_CatProductosDTO>();

    public virtual ICollection<PRONAT_INST_MIEL_CatServiciosDTO> PRONAT_INST_MIEL_CatServicios { get; set; } = new List<PRONAT_INST_MIEL_CatServiciosDTO>();
    */
}
