using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_CatLimiteRendimientoEntidad
{
    public int iIdLimite { get; set; }

    public int iIdCveEntidad { get; set; }

    public double fRendimientoTransicion { get; set; }

    public double fRendimientoConvencional { get; set; }

    public double fCostoProduccionConvencional { get; set; }

    public virtual CatEntidadFederativa iIdCveEntidadNavigation { get; set; } = null!;
}
