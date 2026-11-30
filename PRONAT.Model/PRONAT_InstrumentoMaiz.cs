using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_InstrumentoMaiz
{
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

    public double? fPorcentajeSuperficieAgroecologico { get; set; }

    public double? fPrecioVentaDestino1 { get; set; }

    public double? fPrecioVentaDestino2 { get; set; }

    public double? fPrecioVentaDestino3 { get; set; }

    public virtual ICollection<PRONAT_EtapaPractica> PRONAT_EtapaPractica { get; set; } = new List<PRONAT_EtapaPractica>();

    public virtual ICollection<PRONAT_GastosEtapaMaiz> PRONAT_GastosEtapaMaiz { get; set; } = new List<PRONAT_GastosEtapaMaiz>();

    public virtual ICollection<PRONAT_InstrumentoMaizTiposSiniestro> PRONAT_InstrumentoMaizTiposSiniestro { get; set; } = new List<PRONAT_InstrumentoMaizTiposSiniestro>();

    public virtual PRONAT_CatCicloAgricola? iIdCicloAgricolaNavigation { get; set; }

    public virtual PRONAT_CatColorSemilla? iIdColorSemillaNavigation { get; set; }

    public virtual PRONAT_CatDestinoProduccion? iIdDestinoProduccion1Navigation { get; set; }

    public virtual PRONAT_CatDestinoProduccion? iIdDestinoProduccion2Navigation { get; set; }

    public virtual PRONAT_CatDestinoProduccion? iIdDestinoProduccion3Navigation { get; set; }

    public virtual PRONAT_CatPorcentajeSiniestro? iIdPorcentajeSiniestroNavigation { get; set; }

    public virtual PRONAT_CatRazaCultivo? iIdRazaCultivoNavigation { get; set; }

    public virtual PRONAT_CatRegimenHidricoInst? iIdRegimenHidricoInstNavigation { get; set; }

    public virtual PRONAT_CatSemilla? iIdSemillaNavigation { get; set; }

    public virtual PRONAT_CatTextura? iIdTexturaNavigation { get; set; }
}
