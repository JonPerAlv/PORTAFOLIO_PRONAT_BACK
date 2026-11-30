using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatMateriaOrganicaDTO
{
    public int iIdMateriaOrganica { get; set; }

    public string cDescMateriaOrganica { get; set; } = null!;

    public bool bActivo { get; set; }
}
