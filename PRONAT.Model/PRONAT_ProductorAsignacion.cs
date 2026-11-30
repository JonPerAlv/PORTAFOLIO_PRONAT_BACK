using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_ProductorAsignacion
{
    public int iCveRegistro { get; set; }

    public int iCveProductor { get; set; }

    public int iCveCicloAsignacion { get; set; }

    public int iCveCategoriaCultivo { get; set; }

    public int iCveCultivoSistema { get; set; }

    public bool bActivo { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public virtual PRONAT_CatCategoriaCultivo iCveCategoriaCultivoNavigation { get; set; } = null!;

    public virtual PRONAT_CatCicloAsignacion iCveCicloAsignacionNavigation { get; set; } = null!;

    public virtual PRONAT_CatCultivoSistema iCveCultivoSistemaNavigation { get; set; } = null!;

    public virtual MIG_Usuarios? iCveUsuarioRegistroNavigation { get; set; }

    public virtual MIG_Usuarios? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
