using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_InstrumentoFrijolDTO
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
    public List<int> iIdTipoSiniestro { get; set; } = new List<int>();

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


    public virtual List<PRONAT_EtapaPracticaFrijolDTO> PRONAT_EtapaPracticaFrijol { get; set; } = new List<PRONAT_EtapaPracticaFrijolDTO>();

    public virtual List<PRONAT_InstrumentoFrijolTiposSiniestroDTO> PRONAT_InstrumentoFrijolTiposSiniestro { get; set; } = new List<PRONAT_InstrumentoFrijolTiposSiniestroDTO>();
    public List<PRONAT_GastosEtapaFrijolDTO> PRONAT_GastosEtapaFrijol { get; set; } = new List<PRONAT_GastosEtapaFrijolDTO>();
    /*
    public virtual PRONAT_CatArregloSiembraDTO? iIdArregloSiembraNavigation { get; set; }

    public virtual PRONAT_CatCategoriaSemillaDTO? iIdCategoriaSemillaNavigation { get; set; }

    public virtual PRONAT_CatCicloAgricolaDTO? iIdCicloAgricolaNavigation { get; set; }

    public virtual PRONAT_CatColorSemillaFrijol? iIdColorSemillaNavigation { get; set; }

    public virtual PRONAT_CatDestinoProduccionDTO? iIdDestinoProduccion1Navigation { get; set; }

    public virtual PRONAT_CatDestinoProduccionDTO? iIdDestinoProduccion2Navigation { get; set; }

    public virtual PRONAT_CatDestinoProduccionDTO? iIdDestinoProduccion3Navigation { get; set; }

    public virtual PRONAT_CatEspecieDTO? iIdEspecieNavigation { get; set; }

    public virtual PRONAT_CatHabitoCrecimientoDTO? iIdHabitoCrecimientoNavigation { get; set; }

    public virtual PRONAT_CatManejoDTO? iIdManejoNavigation { get; set; }

    public virtual PRONAT_CatPorcentajeSiniestroDTO? iIdPorcentajeSiniestroNavigation { get; set; }

    public virtual PRONAT_CatRegimenHidricoFrijolDTO? iIdRegimenHidricoNavigation { get; set; }

    public virtual PRONAT_CatSemillaDTO? iIdSemillaNavigation { get; set; }

    public virtual PRONAT_CatTexturaDTO? iIdTexturaNavigation { get; set; }

    public virtual PRONAT_CatColorVariedadSemillaDTO? iIdVariedadSemillaNavigation { get; set; }
    */
}
