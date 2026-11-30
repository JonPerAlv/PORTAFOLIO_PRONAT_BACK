using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatHabitoCrecimiento
{
    public int iIdHabitoCrecimiento { get; set; }

    public string cDescHabitoCrecimiento { get; set; } = null!;

    public bool bActivo { get; set; }

    public virtual ICollection<PRONAT_InstrumentoFrijol> PRONAT_InstrumentoFrijol { get; set; } = new List<PRONAT_InstrumentoFrijol>();
}
