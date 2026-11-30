using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatPracticaFrijolDTO
{
    public int iIdPractica { get; set; }

    public int iIdEtapaFrijol { get; set; }

    public string cDescPractica { get; set; } = null!;

    public bool bActivo { get; set; }

    /*
    public virtual ICollection<PRONAT_CatInsumoFrijolDTO> PRONAT_CatInsumoFrijol { get; set; } = new List<PRONAT_CatInsumoFrijolDTO>();

    public virtual ICollection<PRONAT_EtapaPracticaFrijolDTO> PRONAT_EtapaPracticaFrijol { get; set; } = new List<PRONAT_EtapaPracticaFrijolDTO>();

    public virtual PRONAT_CatEtapaFrijolDTO iIdEtapaFrijolNavigation { get; set; } = null!;
    */
}
