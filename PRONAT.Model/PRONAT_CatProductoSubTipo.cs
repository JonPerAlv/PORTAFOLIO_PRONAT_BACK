using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatProductoSubTipo
{
    public int iIdProductoSubTipo { get; set; }

    public int iCveCultivoSistema { get; set; }

    public string cDescSubTipo { get; set; } = null!;

    public bool? bActivo { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }
}
