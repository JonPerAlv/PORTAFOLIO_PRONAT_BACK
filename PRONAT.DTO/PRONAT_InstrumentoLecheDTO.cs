using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_InstrumentoLecheDTO
{
    public long iIdInstrumentoLeche { get; set; }

    public DateTime? dFechaCaptura { get; set; }

    public int? iIdClima { get; set; }

    public int? iIdSistemaProductivo { get; set; }

    public int? iIdRegimenPropiedad { get; set; }

    public int? iIdRegimenAgrario { get; set; }

    public int? iIdSistemaAlimentacion { get; set; }

    public int? iIdCampanasZoosanitarias { get; set; }

    public int? iTotalCabezas { get; set; }

    public int? iVacasOrdena { get; set; }

    public int? iVaquillas { get; set; }

    public int? iBecerrosMenos1Ano { get; set; }

    public int? iIdMetodoReproduccion { get; set; }

    public int? iIdRazasHato { get; set; }    

    public int? iIdCanalComercializacion { get; set; }

    public int? iIdTipoLeche { get; set; }

    public int? iLitrosEntregados { get; set; }

    public int? iPl { get; set; }

    public int? iProdLecheHato { get; set; }

    public bool? bRecibePagoCalidad { get; set; }

    public int? iGrasas { get; set; }

    public int? iProteinas { get; set; }

    public int? iSolidosTotales { get; set; }

    public int? iCelulasSomaticas { get; set; }

    public int? iReductasa { get; set; }

    public bool? bEntregaLecheQuesero { get; set; }    

    public int? iPorcentajeVacasMastitis { get; set; }    

    public int? iPorcentajePariciones { get; set; }

    public int? iDiasAbiertos { get; set; }

    public int? iInterrvaloPartos { get; set; }

    public int? iEdadDestete { get; set; }

    public double? fPesoDestete { get; set; }

    public int? iServiciosConcepcionFam { get; set; }

    public int? iPorcentajeGestacionFam { get; set; }

    public int? iPorcentajeParicionesFam { get; set; }

    public int? iDiasAbiertosFam { get; set; }

    public int? iInterrvaloPartosFam { get; set; }

    public double? fIngresoTotal { get; set; }

    public double? fCostosTotales { get; set; }

    public double? fIngresoNetoUPP { get; set; }    

    public double? fCostoLitroLeche { get; set; }

    public double? fIngresoLitroLeche { get; set; }

    public double? fIngresoNetoLitroLeche { get; set; }

    public int? iIndiceCASI { get; set; }

    public int? iIdTipoOrdena { get; set; }

    public bool? bDobleProposito { get; set; }

    public bool? bLecheriaFamiliar { get; set; }

    public int? iIdGenero { get; set; }

    public int? iEdad { get; set; }

    public int? iEscolaridad { get; set; }

    public int? iIdAsociacion { get; set; }

    public string? cNombreAsociacion { get; set; }

    public int? iIdActividadExtra { get; set; }

    public string? cOtraActividad { get; set; }

    public int? iSuperficieTotalForraje { get; set; }

    public int? iSuperficiePastoreo { get; set; }

    public int? iSuperficieForrajeCorte { get; set; }

    public int? iIdSistemaPastoreo { get; set; }

    public int? iIdTipoOrdenadora { get; set; }

    public string? cOtraOrdenadora { get; set; }

    public int? iIdFuenteAguaAgr { get; set; }

    public int? iIdFuenteAguaGan { get; set; }

    public bool? bTanqueEnfriamiento { get; set; }

    public double? fCapacidadTanque { get; set; }

    public int? iIdTenenciaTanque { get; set; }

    public int? iIdIdentificacionAnimales { get; set; }

    public int? iIdQuienInsemina { get; set; }

    public bool? bRealizaEmpadre { get; set; }

    public int? iIdRealizaEmpadre { get; set; }

    public bool? bDeteccionEstros { get; set; }

    public bool? bSincronizacionEstros { get; set; }

    public bool? bDiagnosticoGestacion { get; set; }

    public bool? bSuministraSuplementacion { get; set; }

    public bool? bProporcionaAlimentacion { get; set; }

    public bool? bAplicaCalendario { get; set; }

    public int? iIdBioinsumos { get; set; }

    public double? fSuperficieForraje { get; set; }

    public double? fSuperficiePastoreo { get; set; }

    public double? fSuperficieCultivos { get; set; }

    public int? iToreres { get; set; }

    public int? iSementales { get; set; }

    public string? cEspecificarCanalComer { get; set; }

    public double? fPrecioVentaCanalComer { get; set; }

    public double? fLitrosCanalComer { get; set; }

    public int? iIdOtrosIngresos { get; set; }
    public int? iBecerrasMenos1Ano { get; set; }
    public double? fCantidadLecheVendidaUPP { get; set; }

    //multi selects
    public List<int> iIdProducto { get; set; } = new List<int>();
    public List<int> iIdCausaDesecho { get; set; } = new List<int>();
    public List<int> iIdDiagnosticoMastitis { get; set; } = new List<int>();
    public List<int> iIdEnfermedadTrastorno { get; set; } = new List<int>();
    public List<int> iIdInfraestructura { get; set; } = new List<int>();
    public List<int> iIdPracticaOrdena { get; set; } = new List<int>();
    public List<int> iIdTipoRegistro { get; set; } = new List<int>();
    public List<int> iIdTipoSuplementacion { get; set; } = new List<int>();

    public List<PRONAT_InstrumentoLechePracticasDTO> PRONAT_InstrumentoLechePracticas { get; set; } = new List<PRONAT_InstrumentoLechePracticasDTO>();
    public List<PRONAT_InstrumentoLecheCausaDesechoDTO> PRONAT_InstrumentoLecheCausaDesecho { get; set; } = new List<PRONAT_InstrumentoLecheCausaDesechoDTO>();

    public List<PRONAT_InstrumentoLecheDiagnosticoMastitisDTO> PRONAT_InstrumentoLecheDiagnosticoMastitis { get; set; } = new List<PRONAT_InstrumentoLecheDiagnosticoMastitisDTO>();

    public List<PRONAT_InstrumentoLecheEnfermedadTrastornoDTO> PRONAT_InstrumentoLecheEnfermedadTrastorno { get; set; } = new List<PRONAT_InstrumentoLecheEnfermedadTrastornoDTO>();

    public List<PRONAT_InstrumentoLecheInfraestructuraDTO> PRONAT_InstrumentoLecheInfraestructura { get; set; } = new List<PRONAT_InstrumentoLecheInfraestructuraDTO>();

    public List<PRONAT_InstrumentoLechePracticaOrdenaDTO> PRONAT_InstrumentoLechePracticaOrdena { get; set; } = new List<PRONAT_InstrumentoLechePracticaOrdenaDTO>();

    public List<PRONAT_InstrumentoLecheProductoDTO> PRONAT_InstrumentoLecheProducto { get; set; } = new List<PRONAT_InstrumentoLecheProductoDTO>();

    public List<PRONAT_InstrumentoLecheTipoRegistroDTO> PRONAT_InstrumentoLecheTipoRegistro { get; set; } = new List<PRONAT_InstrumentoLecheTipoRegistroDTO>();

    public List<PRONAT_InstrumentoLecheTipoSuplementacionDTO> PRONAT_InstrumentoLecheTipoSuplementacion { get; set; } = new List<PRONAT_InstrumentoLecheTipoSuplementacionDTO>();

    /*

    public virtual PRONAT_CatCampanasZoosanitarias? iIdCampanasZoosanitariasNavigation { get; set; }

    public virtual PRONAT_CatCanalComercializacion? iIdCanalComercializacionNavigation { get; set; }

    public virtual PRONAT_CatClima? iIdClimaNavigation { get; set; }

    public virtual PRONAT_CatMetodoReproduccion? iIdMetodoReproduccionNavigation { get; set; }

    public virtual PRONAT_CatRazasHato? iIdRazasHatoNavigation { get; set; }

    public virtual PRONAT_CatRegimenAgrarioLeche? iIdRegimenAgrarioNavigation { get; set; }

    public virtual PRONAT_CatRegimenPropiedad? iIdRegimenPropiedadNavigation { get; set; }

    public virtual PRONAT_CatSistemaAlimentacion? iIdSistemaAlimentacionNavigation { get; set; }

    public virtual PRONAT_CatSistemaProductivo? iIdSistemaProductivoNavigation { get; set; }

    public virtual PRONAT_CatTipoLeche? iIdTipoLecheNavigation { get; set; }
    public virtual PRONAT_CatTipoOrdena? iIdTipoOrdenaNavigation { get; set; }
    public virtual PRONAT_CatOtrosIngresos? iIdOtrosIngresosNavigation { get; set; }

    */
}
