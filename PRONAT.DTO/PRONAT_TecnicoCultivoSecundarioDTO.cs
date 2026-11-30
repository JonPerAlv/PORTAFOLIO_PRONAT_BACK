using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_TecnicoCultivoSecundarioDTO
{
    public int iCveRegistro { get; set; }
    public int iCveTecnico { get; set; }
    public int iCveCategoriaCultivo { get; set; }
    public int iCveCultivoSistema { get; set; }
    public bool bActivo { get; set; }
    public int? iCveUsuarioRegistro { get; set; }
    public DateTime? dFechaRegistro { get; set; }
    public int? iCveUsuarioUltimaActualizacion { get; set; }
    public DateTime? dFechaUltimaActualizacion { get; set; }

public string? cDescCategoriaCultivo { get; set; }
    public string? cDescCultivoSistema { get; set; }




    //public virtual ICollection<PRONAT_Predio> PRONAT_Predio { get; set; } = new List<PRONAT_Predio>();

    //public virtual ICollection<PRONAT_Productor> PRONAT_Productor { get; set; } = new List<PRONAT_Productor>();
}
