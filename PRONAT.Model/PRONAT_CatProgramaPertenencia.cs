using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatProgramaPertenencia
{
    public int iCveProgramaPertenencia { get; set; }

    public string? cDescProgramaPertenencia { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<PRONAT_Productor_Programas> PRONAT_Productor_Programas { get; set; } = new List<PRONAT_Productor_Programas>();
}
