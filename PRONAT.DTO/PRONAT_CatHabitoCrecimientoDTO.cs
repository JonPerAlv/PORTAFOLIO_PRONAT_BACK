using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatHabitoCrecimientoDTO
{
    public int iIdHabitoCrecimiento { get; set; }

    public string cDescHabitoCrecimiento { get; set; } = null!;

    public bool bActivo { get; set; }

    //public virtual ICollection<PRONAT_InstrumentoFrijoDTOl> PRONAT_InstrumentoFrijol { get; set; } = new List<PRONAT_InstrumentoFrijolDTO>();
}
