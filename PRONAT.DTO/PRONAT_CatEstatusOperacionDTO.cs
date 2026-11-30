using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatEstatusOperacionDTO
{
    public int? iCveEstatusOperacion { get; set; }

    public string cTipoEstatusOperacion { get; set; } = null!;

    public string? cDescEstatusOperacion { get; set; }

    public bool? bActivo { get; set; }

   // public virtual ICollection<PRONAT_PredioDTO> PRONAT_Predio { get; set; } = new List<PRONAT_PredioDTO>();

   // public virtual ICollection<PRONAT_ProductorDTO> PRONAT_Productor { get; set; } = new List<PRONAT_ProductorDTO>();

   // public virtual ICollection<PRONAT_TecnicoDTO> PRONAT_Tecnico { get; set; } = new List<PRONAT_TecnicoDTO>();
}
