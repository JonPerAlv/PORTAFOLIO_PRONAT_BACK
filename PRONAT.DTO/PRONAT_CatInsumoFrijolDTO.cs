using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatInsumoFrijolDTO
{
    public int iIdInsumo { get; set; }

    public int iIdPracticaFrijol { get; set; }

    public string cDescInsumo { get; set; } = null!;

    public bool bActivo { get; set; }

    /*
    public virtual ICollection<PRONAT_EtapaPracticaFrijolDTO> PRONAT_EtapaPracticaFrijol { get; set; } = new List<PRONAT_EtapaPracticaFrijolDTO>();

    public virtual PRONAT_CatPracticaFrijolDTO iIdPracticaFrijolNavigation { get; set; } = null!;
    */
}
