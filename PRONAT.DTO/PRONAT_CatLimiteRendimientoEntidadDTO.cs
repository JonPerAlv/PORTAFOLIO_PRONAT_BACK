using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatLimiteRendimientoEntidadDTO
{
    public int iIdLimite { get; set; }

    public int iIdCveEntidad { get; set; }

    public double fRendimientoTransicion { get; set; }

    public double fRendimientoConvencional { get; set; }

    public double fCostoProduccionConvencional { get; set; }

    public virtual CatEntidadFederativaDTO iIdCveEntidadNavigation { get; set; } = null!;
}
