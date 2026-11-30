using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class CatMunicipioDTO
{
    public int? iCveEntidadFederativa { get; set; }

    public int? iCveMunicipio { get; set; }

    public string? cDescMunicipio { get; set; }

    public bool? bEstatus { get; set; }

    //public virtual ICollection<PRONAT_Predio> PRONAT_Predio { get; set; } = new List<PRONAT_Predio>();

    //public virtual ICollection<PRONAT_Productor> PRONAT_Productor { get; set; } = new List<PRONAT_Productor>();
}
