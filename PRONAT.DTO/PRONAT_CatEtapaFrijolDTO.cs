using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatEtapaFrijolDTO
{
    public int iIdEtapa { get; set; }

    public string cDescEtapa { get; set; } = null!;

    public bool bActivo { get; set; }
    public int iOrdenMostrar { get; set; }

    /*
    public virtual ICollection<PRONAT_CatPracticaFrijolDTO> PRONAT_CatPracticaFrijol { get; set; } = new List<PRONAT_CatPracticaFrijolDTO>();

    public virtual ICollection<PRONAT_EtapaPracticaFrijolDTO> PRONAT_EtapaPracticaFrijol { get; set; } = new List<PRONAT_EtapaPracticaFrijolDTO>();
    */
}
