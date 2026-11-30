using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_InstrumentoMiel
{
    public long iIdInstrumentoMiel { get; set; }

    public int? iColoniasProduccion { get; set; }

    public int? iColoniasCrecimiento { get; set; }

    public double? fRendimientoColonia { get; set; }

    public double? fCostoProduccion { get; set; }

    public int? iProductosValorAgregado { get; set; }

    public double? fUtilidadGenerada { get; set; }

    public double? fRelacionBenefiicoCosto { get; set; }

    public int? iEmpleosPagados { get; set; }

    public int? iPersonasNoRemuneradas { get; set; }

    public int? iHombresParticipan { get; set; }

    public int? iMujeresParticipan { get; set; }

    public int? iHombresPoblacionIndigena { get; set; }

    public int? iMujeresPoblacionIndigena { get; set; }

    public int? iHombresJovenes { get; set; }

    public int? iMujeresJovenes { get; set; }

    public int? iIdProductoSubTipo { get; set; }

    public string? cJustificacionRendimiento { get; set; }

    public virtual ICollection<PRONAT_InstrumentoMielProductos> PRONAT_InstrumentoMielProductos { get; set; } = new List<PRONAT_InstrumentoMielProductos>();

    public virtual ICollection<PRONAT_InstrumentoMielServicios> PRONAT_InstrumentoMielServicios { get; set; } = new List<PRONAT_InstrumentoMielServicios>();

    public virtual ICollection<PRONAT_InstrumentoMiel_Apis> PRONAT_InstrumentoMiel_Apis { get; set; } = new List<PRONAT_InstrumentoMiel_Apis>();

    public virtual ICollection<PRONAT_InstrumentoMiel_Meliponina> PRONAT_InstrumentoMiel_Meliponina { get; set; } = new List<PRONAT_InstrumentoMiel_Meliponina>();
}
