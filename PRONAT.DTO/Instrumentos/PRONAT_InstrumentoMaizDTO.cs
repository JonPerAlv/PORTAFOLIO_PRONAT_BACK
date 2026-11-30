using System;
using System.Collections.Generic;

namespace PRONAT.DTO.Instrumentos;

public partial class PRONAT_InstrumentoMaizDTO : PRONAT_InstrumentoMaizBaseDTO
{
    /*
    public long iIdIntrumentoMaiz { get; set; }

    public int? iIdCicloAgricola { get; set; }

    public int? iAvanceTranAgro { get; set; }

    public int? iIdTextura { get; set; }

    public double? fPendiente { get; set; }

    public double? fPh { get; set; }

    public double? fCe { get; set; }

    public int? iOrp { get; set; }

    public double? fMateriaOrganica { get; set; }

    public DateTime? dFechaSiembra { get; set; }

    public DateTime? dFechaCosecha { get; set; }

    public int? iIdSemilla { get; set; }

    public int? iIdColorSemilla { get; set; }

    public string? cNombreComercial { get; set; }

    public string? cVariedad { get; set; }

    public int? iIdRazaCultivo { get; set; }

    public int? iIdRegimenHidricoInst { get; set; }

    public int? iIntegrantes { get; set; }

    public int? iIdPorcentajeSiniestro { get; set; }

    public double? fSuperficieTransicion { get; set; }

    public double? fRendimientoTransicion { get; set; }

    public double? fCostoTransicion { get; set; }

    public double? fSuperficieConvencional { get; set; }

    public double? fRendimientoConvencional { get; set; }

    public double? fCostoConvencional { get; set; }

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
    public List<int> iIdTipoSiniestro { get; set; } = new List<int>();
    public double? fPorcentajeSuperficieAgroecologico { get; set; }
    */
    public List<PRONAT_GastosEtapaMaizDTO> PRONAT_GastosEtapaMaiz { get; set; } = new List<PRONAT_GastosEtapaMaizDTO>();
    public List<PRONAT_InstrumentoMaizTiposSiniestroDTO> PRONAT_InstrumentoMaizTiposSiniestro { get; set; } = new List<PRONAT_InstrumentoMaizTiposSiniestroDTO>();
    public List<PRONAT_EtapaPracticaDTO> PRONAT_EtapaPractica { get; set; } = new List<PRONAT_EtapaPracticaDTO>();

    public PRONAT_CatTexturaDTO? iIdTexturaNavigation { get; set; } = new PRONAT_CatTexturaDTO();
    public PRONAT_CatCicloAgricolaDTO? iIdCicloAgricolaNavigation { get; set; }

    public PRONAT_CatColorSemillaDTO? iIdColorSemillaNavigation { get; set; }

    public PRONAT_CatDestinoProduccionDTO? iIdDestinoProduccion1Navigation { get; set; }

    public PRONAT_CatDestinoProduccionDTO? iIdDestinoProduccion2Navigation { get; set; }

    public PRONAT_CatDestinoProduccionDTO? iIdDestinoProduccion3Navigation { get; set; }

    public PRONAT_CatPorcentajeSiniestroDTO? iIdPorcentajeSiniestroNavigation { get; set; }

    public PRONAT_CatRazaCultivoDTO? iIdRazaCultivoNavigation { get; set; }

    public PRONAT_CatRegimenHidricoInstDTO? iIdRegimenHidricoInstNavigation { get; set; }

    public PRONAT_CatSemillaDTO? iIdSemillaNavigation { get; set; }

}
