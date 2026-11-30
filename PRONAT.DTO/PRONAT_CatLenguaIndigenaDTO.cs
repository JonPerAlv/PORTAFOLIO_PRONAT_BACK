using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatLenguaIndigenaDTO
{
    public int iCveLenguaIndigena { get; set; }

    public string? cDescLenguaIndigena { get; set; }

    public bool? bActivo { get; set; }

    //public virtual ICollection<PRONAT_Productor> PRONAT_Productor { get; set; } = new List<PRONAT_Productor>();
}
