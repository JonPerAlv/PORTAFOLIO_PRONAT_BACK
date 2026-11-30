using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_InstrumentoFrijol
{
    public long iIdIntrumentoFrijol { get; set; }

    public int? iIdCicloAgricola { get; set; }

    public int? iIdManejo { get; set; }

    public int? iIdTextura { get; set; }

    public double? iPendiente { get; set; }

    public double? iPh { get; set; }

    public double? fCe { get; set; }

    public double? fOrp { get; set; }

    public double? iMateriaOrganica { get; set; }

    public DateTime? dFechaSiembra { get; set; }

    public DateTime? dFechaCosecha { get; set; }

    public int? iIdEspecie { get; set; }

    public int? iIdSemilla { get; set; }

    public int? iIdCategoriaSemilla { get; set; }

    public int? iIdColorSemilla { get; set; }

    public int? iIdVariedadSemilla { get; set; }

    public string? cNombreComercial { get; set; }

    public int? iIdHabitoCrecimiento { get; set; }

    public int? iIdRegimenHidrico { get; set; }

    public int? iIdArregloSiembra { get; set; }

    public int? iIdPorcentajeSiniestro { get; set; }

    public double? fSuperficieTransicion { get; set; }

    public double? fRendimientoTransicion { get; set; }

    public double? fCostoTransicion { get; set; }

    public double? fSuperficieConvencional { get; set; }

    public double? fRendimientoConvencional { get; set; }

    public double? fCostoConvencional { get; set; }

    public double? fPorcentajeSuperficieAgroecologico { get; set; }

    public double? fInversionBioninsumos { get; set; }

    public double? fInversionAgroquimicos { get; set; }

    public int? iIdDestinoProduccion1 { get; set; }

    public double? fPorcentajeDestinoProduccion1 { get; set; }

    public int? iIdDestinoProduccion2 { get; set; }

    public double? fPorcentajeDestinoProduccion2 { get; set; }

    public int? iIdDestinoProduccion3 { get; set; }

    public double? fPorcentajeDestinoProduccion3 { get; set; }

    public double? fPrecioVenta { get; set; }

    public double? fIngresosCultivo { get; set; }

    public double? fPrecioVentaDestino1 { get; set; }

    public double? fPrecioVentaDestino2 { get; set; }

    public double? fPrecioVentaDestino3 { get; set; }

    public virtual ICollection<PRONAT_EtapaPracticaFrijol> PRONAT_EtapaPracticaFrijol { get; set; } = new List<PRONAT_EtapaPracticaFrijol>();

    public virtual ICollection<PRONAT_GastosEtapaFrijol> PRONAT_GastosEtapaFrijol { get; set; } = new List<PRONAT_GastosEtapaFrijol>();

    public virtual ICollection<PRONAT_InstrumentoFrijolTiposSiniestro> PRONAT_InstrumentoFrijolTiposSiniestro { get; set; } = new List<PRONAT_InstrumentoFrijolTiposSiniestro>();

    public virtual PRONAT_CatArregloSiembra? iIdArregloSiembraNavigation { get; set; }

    public virtual PRONAT_CatCategoriaSemilla? iIdCategoriaSemillaNavigation { get; set; }

    public virtual PRONAT_CatCicloAgricola? iIdCicloAgricolaNavigation { get; set; }

    public virtual PRONAT_CatColorSemillaFrijol? iIdColorSemillaNavigation { get; set; }

    public virtual PRONAT_CatDestinoProduccion? iIdDestinoProduccion1Navigation { get; set; }

    public virtual PRONAT_CatDestinoProduccion? iIdDestinoProduccion2Navigation { get; set; }

    public virtual PRONAT_CatDestinoProduccion? iIdDestinoProduccion3Navigation { get; set; }

    public virtual PRONAT_CatEspecie? iIdEspecieNavigation { get; set; }

    public virtual PRONAT_CatHabitoCrecimiento? iIdHabitoCrecimientoNavigation { get; set; }

    public virtual PRONAT_CatManejo? iIdManejoNavigation { get; set; }

    public virtual PRONAT_CatPorcentajeSiniestro? iIdPorcentajeSiniestroNavigation { get; set; }

    public virtual PRONAT_CatRegimenHidricoFrijol? iIdRegimenHidricoNavigation { get; set; }

    public virtual PRONAT_CatSemilla? iIdSemillaNavigation { get; set; }

    public virtual PRONAT_CatTextura? iIdTexturaNavigation { get; set; }

    public virtual PRONAT_CatColorVariedadSemilla? iIdVariedadSemillaNavigation { get; set; }
}
