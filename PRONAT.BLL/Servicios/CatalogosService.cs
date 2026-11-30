using AutoMapper;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DAL.Repositorios;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using PRONAT.Model;
using System.Data;

namespace PRONAT.BLL.Servicios
{
    public class CatalogosService : ICatalogosService
    {
        private readonly IMapper _mapper;
        private readonly IPRONAT_Repository _iPRONAT_Repository;

        private readonly IGenericRepository<PRONAT_CatCargoTecnico> _cargoTecnicoRepo;
        private readonly IGenericRepository<PRONAT_CatCategoriaCultivo> _categoriaCultivoRepo;
        private readonly IGenericRepository<PRONAT_CatCicloAsignacion> _cicloAsignacionRepo;
        private readonly IGenericRepository<PRONAT_CatCicloProductivo> _cicloProductivoRepo;
        private readonly IGenericRepository<PRONAT_CatCultivoSistema> _cultivoSistemaRepo;
        private readonly IGenericRepository<PRONAT_CatEstatusOperacion> _estatusOperacionRepo;
        private readonly IGenericRepository<PRONAT_CatGrupoIndigena> _iPRONAT_CatGrupoIndigena;
        private readonly IGenericRepository<PRONAT_CatLenguaIndigena> _iPRONAT_CatLenguaIndigena;
        private readonly IGenericRepository<PRONAT_CatRegimenAgrario> _iPRONAT_CatRegimenAgrario;
        private readonly IGenericRepository<PRONAT_CatTextura> _texturaRepo;
        private readonly IGenericRepository<PRONAT_CatPendiente> _pendienteRepo;
        private readonly IGenericRepository<PRONAT_CatPh> _phRepo;
        private readonly IGenericRepository<PRONAT_CatCe> _ceRepo;
        private readonly IGenericRepository<PRONAT_CatOrp> _orpRepo;
        private readonly IGenericRepository<PRONAT_CatMateriaOrganica> _materiaOrganicaRepo;
        private readonly IGenericRepository<PRONAT_CatSuelo> _sueloRepo;
        private readonly IGenericRepository<PRONAT_CatSubSuelo> _subSueloRepo;
        private readonly IGenericRepository<PRONAT_CatJornal> _jornalRepo;
        private readonly IGenericRepository<PRONAT_CatProgramaPertenencia> _programaPertenenciaRepo;
        private readonly IGenericRepository<PRONAT_CatRegimenHidrico> _regimenHidricoRepo;
        private readonly IGenericRepository<PRONAT_CatRegionEntidad> _regionEntidadRepo;
        private readonly IGenericRepository<PRONAT_CatRegion> _regionRepo;
        private readonly IGenericRepository<PRONAT_CatClima> _climaRepo;
        private readonly IGenericRepository<PRONAT_CatSemilla> _semillaRepo;
        private readonly IGenericRepository<PRONAT_CatSistemaProductivo> _sistemaProductivoRepo;
        private readonly IGenericRepository<PRONAT_CatTipoComercializacion> _tipoComercializacionRepo;

        private readonly IGenericRepository<PRONAT_LaboresMaiz> _laboresMaizRepo;
        private readonly IGenericRepository<PRONAT_CatEtapa> _etapaRepo;
        private readonly IGenericRepository<PRONAT_CatPractica> _practicaRepo;
        private readonly IGenericRepository<PRONAT_CatTipoManejo> _tipoManejoRepo;
        private readonly IGenericRepository<PRONAT_CatInsumo> _insumoRepo;
        private readonly IGenericRepository<PRONAT_CatCicloAgricola> _cicloAgricolaRepo;
        private readonly IGenericRepository<PRONAT_CatRegimenHidricoInst> _regimenHidricoInstRepo;
        private readonly IGenericRepository<PRONAT_CatColorSemilla> _colorSemillaRepo;
        private readonly IGenericRepository<PRONAT_CatRazaCultivo> _razaCultivoRepo;
        private readonly IGenericRepository<PRONAT_CatTipoSiniestro> _tipoSiniestroRepo;
        private readonly IGenericRepository<PRONAT_CatPorcentajeSiniestro> _porcentajeSiniestroRepo;
        private readonly IGenericRepository<PRONAT_CatDestinoProduccion> _destinoProduccionRepo;
        private readonly IGenericRepository<PRONAT_CatUnidad> _unidadRepo;
        private readonly IGenericRepository<PRONAT_CatMeses> _mesesRepo;
        private readonly IGenericRepository<PRONAT_CatLimiteRendimientoEntidad> _limiteRendimientoEntidadRepo;


        private readonly IGenericRepository<PRONAT_CatCampanasZoosanitarias> _campanasZoosanitariasRepo;
        private readonly IGenericRepository<PRONAT_CatCanalComercializacion> _canalComercializacionRepo;
        private readonly IGenericRepository<PRONAT_CatMetodoReproduccion> _metodoReproduccionRepo;
        private readonly IGenericRepository<PRONAT_CatPracticasLeche> _practicasLecheRepo;
        private readonly IGenericRepository<PRONAT_CatRazasHato> _razasHatoRepo;
        private readonly IGenericRepository<PRONAT_CatRegimenAgrarioLeche> _regimenAgrarioLecheRepo;
        private readonly IGenericRepository<PRONAT_CatRegimenPropiedad> _regimenPropiedadRepo;
        private readonly IGenericRepository<PRONAT_CatSistemaAlimentacion> _sistemaAlimentacionRepo;
        private readonly IGenericRepository<PRONAT_CatTipoLeche> _tipoLecheRepo;
        private readonly IGenericRepository<PRONAT_CatTipoOrdena> _tipoOrdenaRepo;
        //private readonly IGenericRepository<PRONAT_InstrumentoLeche> _unidadRepo;
        private readonly IGenericRepository<PRONAT_InstrumentoLechePracticas> _instrumentoLechePracticasRepo;
        private readonly IGenericRepository<PRONAT_INSTLECHE_CatAccesoCentroAcopio> _accesoCentroAcopioRepo;
        private readonly IGenericRepository<PRONAT_INSTLECHE_CatCapacitacionArea> _capacitacionAreaRepo;
        private readonly IGenericRepository<PRONAT_INSTLECHE_CatCicloProduccion> _cicloProduccionRepo;
        private readonly IGenericRepository<PRONAT_INSTLECHE_CatContenedorLeche> _contenedorLecheRepo;
        private readonly IGenericRepository<PRONAT_INSTLECHE_CatDanioEventosClimaticos> _danioEventosClimaticosRepo;
        private readonly IGenericRepository<PRONAT_INSTLECHE_CatInfraestructuraExistente> _infraestructuraExistenteRepo;
        private readonly IGenericRepository<PRONAT_INSTLECHE_CatInstitucionFinanciamiento> _institucionFinanciamientoRepo;
        private readonly IGenericRepository<PRONAT_INSTLECHE_CatMaquinariaEquipoPecuario> _maquinariaEquipoPecuarioRepo;
        private readonly IGenericRepository<PRONAT_INSTLECHE_CatMedioTransporteLeche> _medioTransporteLecheRepo;
        private readonly IGenericRepository<PRONAT_INSTLECHE_CatNecesidadEquipo> _necesidadEquipoRepo;
        private readonly IGenericRepository<PRONAT_INSTLECHE_CatNecesidadInfraestructura> _necesidadInfraestructuraRepo;
        private readonly IGenericRepository<PRONAT_INSTLECHE_CatPeriodoPlagas> _periodoPlagasRepo;
        private readonly IGenericRepository<PRONAT_INSTLECHE_CatServicioCrediticio> _servicioCrediticioRepo;
        private readonly IGenericRepository<PRONAT_INSTLECHE_CatServicioUPP> _servicioUPPRepo;
        private readonly IGenericRepository<PRONAT_INSTLECHE_CatSistemaRiego> _sistemaRiegoRepo;
        private readonly IGenericRepository<PRONAT_INSTLECHE_CatTipoApoyo> _tipoApoyoRepo;
        private readonly IGenericRepository<PRONAT_CatActividadExtra> _actividadExtraRepo;
        private readonly IGenericRepository<PRONAT_CatAsociacion> _asociacionRepo;
        private readonly IGenericRepository<PRONAT_CatBioinsumos> _bioinsumosRepo;
        private readonly IGenericRepository<PRONAT_CatCausaDesecho> _causaDesechoRepo;
        private readonly IGenericRepository<PRONAT_CatDiagnosticoMastitis> _diagnosticoMastitisRepo;
        private readonly IGenericRepository<PRONAT_CatEnfermedadTrastorno> _enfermedadTrastornoRepo;
        private readonly IGenericRepository<PRONAT_CatFuenteAguaAgr> _fuenteAguaAgrRepo;
        private readonly IGenericRepository<PRONAT_CatFuenteAguaGan> _fuenteAguaGanRepo;
        private readonly IGenericRepository<PRONAT_CatGenero> _generoRepo;
        private readonly IGenericRepository<PRONAT_CatIdentificacionAnimales> _identificacionAnimalesRepo;
        private readonly IGenericRepository<PRONAT_CatInfraestructura> _infraestructuraRepo;
        private readonly IGenericRepository<PRONAT_CatPracticaOrdena> _practicaOrdenaRepo;
        private readonly IGenericRepository<PRONAT_CatProducto> _productoRepo;
        private readonly IGenericRepository<PRONAT_CatQuienInsemina> _quienInseminaRepo;
        private readonly IGenericRepository<PRONAT_CatRealizaEmpadre> _realizaEmpadreRepo;
        private readonly IGenericRepository<PRONAT_CatSistemaPastoreo> _sistemaPastoreoRepo;
        private readonly IGenericRepository<PRONAT_CatTenenciaTanque> _tenenciaTanqueRepo;
        private readonly IGenericRepository<PRONAT_CatTipoOrdenadora> _tipoOrdenadoraRepo;
        private readonly IGenericRepository<PRONAT_CatTipoRegistro> _tipoRegistroRepo;
        private readonly IGenericRepository<PRONAT_CatTipoSuplementacion> _tipoSuplementacionRepo;
        private readonly IGenericRepository<PRONAT_CatOtrosIngresos> _otrosIngresosRepo;

        private readonly IGenericRepository<PRONAT_CatArregloSiembra> _arregloSiembraRepo;
        private readonly IGenericRepository<PRONAT_CatCategoriaSemilla> _categoriaSemillaRepo;
        private readonly IGenericRepository<PRONAT_CatColorSemillaFrijol> _colorSemillaFrijolRepo;
        private readonly IGenericRepository<PRONAT_CatColorVariedadSemilla> _colorVariedadSemillaRepo;
        private readonly IGenericRepository<PRONAT_CatEspecie> _especieRepo;
        private readonly IGenericRepository<PRONAT_CatEtapaFrijol> _etapaFrijolRepo;
        private readonly IGenericRepository<PRONAT_CatHabitoCrecimiento> _habitoCrecimientoRepo;
        private readonly IGenericRepository<PRONAT_CatInsumoFrijol> _insumoFrijolRepo;
        private readonly IGenericRepository<PRONAT_CatManejo> _manejoRepo;
        private readonly IGenericRepository<PRONAT_CatPracticaFrijol> _practicaFrijolRepo;
        private readonly IGenericRepository<PRONAT_CatRegimenHidricoFrijol> _regimenHidricoFrijolRepo;
        private readonly IGenericRepository<PRONAT_EtapaPracticaFrijol> _etapaPracticaFrijolRepo;
        private readonly IGenericRepository<PRONAT_LaboresFrijol> _laboresFrijolRepo;

        private readonly IGenericRepository<PRONAT_INST_MIEL_CatEspeciesMeliponinos> _especiesMeliponinosRepo;
        private readonly IGenericRepository<PRONAT_INST_MIEL_CatIncrementoColonia> _incrementoColoniaRepo;
        private readonly IGenericRepository<PRONAT_INST_MIEL_CatIncrementoColoniaMeliponina> _incrementoColoniaMeliponinaRepo;
        private readonly IGenericRepository<PRONAT_INST_MIEL_CatLimites> _limitesRepo;
        private readonly IGenericRepository<PRONAT_INST_MIEL_CatMaterialAhumador> _materialAhumadorRepo;
        private readonly IGenericRepository<PRONAT_INST_MIEL_CatPresenciaAgroquimicos> _presenciaAgroquimicosRepo;
        private readonly IGenericRepository<PRONAT_INST_MIEL_CatPrimerColonia> _primerColoniaRepo;
        private readonly IGenericRepository<PRONAT_INST_MIEL_CatProductos> _productosRepo;
        private readonly IGenericRepository<PRONAT_INST_MIEL_CatRazaApis> _razaApisRepo;
        private readonly IGenericRepository<PRONAT_INST_MIEL_CatServicios> _serviciosRepo;
        private readonly IGenericRepository<PRONAT_INST_MIEL_CatTipoCaja> _tipoCajaRepo;
        private readonly IGenericRepository<PRONAT_INST_MIEL_CatTipoLimite> _tipoLimiteRepo;
        private readonly IGenericRepository<PRONAT_INST_MIEL_CatTipoMeliponario> _tipoMeliponarioRepo;
        private readonly IGenericRepository<PRONAT_INST_MIEL_CatTipoSistema> _tipoSistemaRepo;
        private readonly IGenericRepository<PRONAT_INST_MIEL_CatTratamientosDentro> _tratamientosDentroRepo;
        private readonly IGenericRepository<PRONAT_INST_MIEL_CatTratamientosFuera> _tratamientosFueraRepo;
        private readonly IGenericRepository<PRONAT_INST_MIEL_CatUbicacionMeliponario> _ubicacionMeliponarioRepo;
        private readonly IGenericRepository<PRONAT_INST_MIEL_CatPracticasAgroecologicas> _practicasAgroecologicasRepo;
        private readonly IGenericRepository<PRONAT_INST_MIEL_CatPlaga> _plagaRepo;
        private readonly IGenericRepository<PRONAT_INST_MIEL_CatTratamientosDentroCaja> _tratamientosDentroCajaRepo;
        private readonly IGenericRepository<PRONAT_INST_MIEL_CatTratamientosFueraCaja> _tratamientosFueraCajaRepo;




        public CatalogosService(
            IMapper mapper,
            IPRONAT_Repository pronatRepository,
            IGenericRepository<PRONAT_CatCargoTecnico> cargoTecnicoRepo,
            IGenericRepository<PRONAT_CatCategoriaCultivo> categoriaCultivoRepo,
            IGenericRepository<PRONAT_CatCicloAsignacion> cicloAsignacionRepo,
            IGenericRepository<PRONAT_CatCicloProductivo> cicloProductivoRepo,
            IGenericRepository<PRONAT_CatCultivoSistema> cultivoSistemaRepo,
            IGenericRepository<PRONAT_CatEstatusOperacion> estatusOperacionRepo,
            IGenericRepository<PRONAT_CatProgramaPertenencia> programaPertenenciaRepo,
            IGenericRepository<PRONAT_CatRegimenHidrico> regimenHidricoRepo,
            IGenericRepository<PRONAT_CatRegion> regionRepo,
            IGenericRepository<PRONAT_CatRegionEntidad> regionEntidadRepo,
            IGenericRepository<PRONAT_CatGrupoIndigena> iPRONAT_CatGrupoIndigena,
            IGenericRepository<PRONAT_CatLenguaIndigena> iPRONAT_CatLenguaIndigena,
            IGenericRepository<PRONAT_CatRegimenAgrario> iPRONAT_CatRegimenAgrario,
            IGenericRepository<PRONAT_CatTextura> texturaRepo,
            IGenericRepository<PRONAT_CatSemilla> semillaRepo,
            IGenericRepository<PRONAT_CatPendiente> pendienteRepo,
            IGenericRepository<PRONAT_CatPh> phRepo,
            IGenericRepository<PRONAT_CatCe> ceRepo,
            IGenericRepository<PRONAT_CatOrp> orpRepo,
            IGenericRepository<PRONAT_CatMateriaOrganica> materiaOrganicaRepo,
            IGenericRepository<PRONAT_CatSuelo> sueloRepo,
            IGenericRepository<PRONAT_CatSubSuelo> subSueloRepo,
            IGenericRepository<PRONAT_CatJornal> jornalRepo,
            IGenericRepository<PRONAT_ECA> iPRONAT_ECA,
            IGenericRepository<PRONAT_CatClima> climaRepo,
            IGenericRepository<PRONAT_CatSistemaProductivo> sistemaProductivoRepo,
            IGenericRepository<PRONAT_CatTipoComercializacion> tipoComercializacionRepo,
            IGenericRepository<PRONAT_CatEtapa> etapaRepo,
            IGenericRepository<PRONAT_CatPractica> practicaRepo,
            IGenericRepository<PRONAT_CatTipoManejo> tipoManejoRepo,
            IGenericRepository<PRONAT_CatInsumo> insumoRepo,
            IGenericRepository<PRONAT_CatCicloAgricola> icloAgricolaRepo,
            IGenericRepository<PRONAT_CatRegimenHidricoInst> regimenHidricoInstRepo,
            IGenericRepository<PRONAT_CatColorSemilla> colorSemillaRepo,
            IGenericRepository<PRONAT_CatRazaCultivo> razaCultivoRepo,
            IGenericRepository<PRONAT_CatTipoSiniestro> tipoSiniestroRepo,
            IGenericRepository<PRONAT_CatPorcentajeSiniestro> porcentajeSiniestroRepo,
            IGenericRepository<PRONAT_CatDestinoProduccion> destinoProduccionRepo,
            IGenericRepository<PRONAT_CatUnidad> unidadRepo,
            IGenericRepository<PRONAT_CatMeses> mesesRepo,
            IGenericRepository<PRONAT_CatLimiteRendimientoEntidad> limiteRendimientoEntidadRepo,
                    IGenericRepository<PRONAT_CatCampanasZoosanitarias> campanasZoosanitariasRepo,
        IGenericRepository<PRONAT_CatCanalComercializacion> canalComercializacionRepo,
        IGenericRepository<PRONAT_CatMetodoReproduccion> metodoReproduccionRepo,
        IGenericRepository<PRONAT_CatPracticasLeche> practicasLecheRepo,
        IGenericRepository<PRONAT_CatRazasHato> razasHatoRepo,
        IGenericRepository<PRONAT_CatRegimenAgrarioLeche> regimenAgrarioLecheRepo,
        IGenericRepository<PRONAT_CatRegimenPropiedad> regimenPropiedadRepo,
        IGenericRepository<PRONAT_CatSistemaAlimentacion> sistemaAlimentacionRepo,
        IGenericRepository<PRONAT_CatTipoLeche> tipoLecheRepo,
        //private readonly IGenericRepository<PRONAT_InstrumentoLeche> unidadRepo,
        IGenericRepository<PRONAT_InstrumentoLechePracticas> instrumentoLechePracticasRepo,
        IGenericRepository<PRONAT_INSTLECHE_CatAccesoCentroAcopio> accesoCentroAcopioRepo,
        IGenericRepository<PRONAT_INSTLECHE_CatCapacitacionArea> capacitacionAreaRepo,
        IGenericRepository<PRONAT_INSTLECHE_CatCicloProduccion> cicloProduccionRepo,
        IGenericRepository<PRONAT_INSTLECHE_CatContenedorLeche> contenedorLecheRepo,
        IGenericRepository<PRONAT_INSTLECHE_CatDanioEventosClimaticos> danioEventosClimaticosRepo,
        IGenericRepository<PRONAT_INSTLECHE_CatInfraestructuraExistente> infraestructuraExistenteRepo,
        IGenericRepository<PRONAT_INSTLECHE_CatInstitucionFinanciamiento> institucionFinanciamientoRepo,
        IGenericRepository<PRONAT_INSTLECHE_CatMaquinariaEquipoPecuario> maquinariaEquipoPecuarioRepo,
        IGenericRepository<PRONAT_INSTLECHE_CatMedioTransporteLeche> medioTransporteLecheRepo,
        IGenericRepository<PRONAT_INSTLECHE_CatNecesidadEquipo> necesidadEquipoRepo,
        IGenericRepository<PRONAT_INSTLECHE_CatNecesidadInfraestructura> necesidadInfraestructuraRepo,
        IGenericRepository<PRONAT_INSTLECHE_CatPeriodoPlagas> periodoPlagasRepo,
        IGenericRepository<PRONAT_INSTLECHE_CatServicioCrediticio> servicioCrediticioRepo,
        IGenericRepository<PRONAT_INSTLECHE_CatServicioUPP> servicioUPPRepo,
        IGenericRepository<PRONAT_INSTLECHE_CatSistemaRiego> sistemaRiegoRepo,
        IGenericRepository<PRONAT_INSTLECHE_CatTipoApoyo> tipoApoyoRepo,
        IGenericRepository<PRONAT_CatTipoOrdena> tipoOrdenaRepo,

        IGenericRepository<PRONAT_CatActividadExtra> actividadExtraRepo,
        IGenericRepository<PRONAT_CatAsociacion> asociacionRepo,
        IGenericRepository<PRONAT_CatBioinsumos> bioinsumosRepo,
        IGenericRepository<PRONAT_CatCausaDesecho> causaDesechoRepo,
        IGenericRepository<PRONAT_CatDiagnosticoMastitis> diagnosticoMastitisRepo,
        IGenericRepository<PRONAT_CatEnfermedadTrastorno> enfermedadTrastornoRepo,
        IGenericRepository<PRONAT_CatFuenteAguaAgr> fuenteAguaAgrRepo,
        IGenericRepository<PRONAT_CatFuenteAguaGan> fuenteAguaGanRepo,
        IGenericRepository<PRONAT_CatGenero> generoRepo,
        IGenericRepository<PRONAT_CatIdentificacionAnimales> identificacionAnimalesRepo,
        IGenericRepository<PRONAT_CatInfraestructura> infraestructuraRepo,
        IGenericRepository<PRONAT_CatPracticaOrdena> practicaOrdenaRepo,
        IGenericRepository<PRONAT_CatProducto> productoRepo,
        IGenericRepository<PRONAT_CatQuienInsemina> quienInseminaRepo,
        IGenericRepository<PRONAT_CatRealizaEmpadre> realizaEmpadreRepo,
        IGenericRepository<PRONAT_CatSistemaPastoreo> sistemaPastoreoRepo,
        IGenericRepository<PRONAT_CatTenenciaTanque> tenenciaTanqueRepo,
        IGenericRepository<PRONAT_CatTipoOrdenadora> tipoOrdenadoraRepo,
        IGenericRepository<PRONAT_CatTipoRegistro> tipoRegistroRepo,
        IGenericRepository<PRONAT_CatTipoSuplementacion> tipoSuplementacionRepo,
        IGenericRepository<PRONAT_CatArregloSiembra> arregloSiembraRepo,
        IGenericRepository<PRONAT_CatCategoriaSemilla> categoriaSemillaRepo,
        IGenericRepository<PRONAT_CatColorSemillaFrijol> colorSemillaFrijolRepo,
        IGenericRepository<PRONAT_CatColorVariedadSemilla> colorVariedadSemillaRepo,
        IGenericRepository<PRONAT_CatEspecie> especieRepo,
        IGenericRepository<PRONAT_CatEtapaFrijol> etapaFrijolRepo,
        IGenericRepository<PRONAT_CatHabitoCrecimiento> habitoCrecimientoRepo,
        IGenericRepository<PRONAT_CatInsumoFrijol> insumoFrijolRepo,
        IGenericRepository<PRONAT_CatManejo> manejoRepo,
        IGenericRepository<PRONAT_CatPracticaFrijol> practicaFrijolRepo,
        IGenericRepository<PRONAT_LaboresFrijol> laboresFrijolRepo,
        IGenericRepository<PRONAT_CatRegimenHidricoFrijol> regimenHidricoFrijolRepo,
        IGenericRepository<PRONAT_LaboresMaiz> laboresMaizRepo,
        IGenericRepository<PRONAT_INST_MIEL_CatEspeciesMeliponinos> especiesMeliponinosRepo,
        IGenericRepository<PRONAT_INST_MIEL_CatIncrementoColonia> incrementoColoniaRepo,
        IGenericRepository<PRONAT_INST_MIEL_CatIncrementoColoniaMeliponina> incrementoColoniaMeliponinaRepo,
        IGenericRepository<PRONAT_INST_MIEL_CatLimites> limitesRepo,
        IGenericRepository<PRONAT_INST_MIEL_CatMaterialAhumador> materialAhumadorRepo,
        IGenericRepository<PRONAT_INST_MIEL_CatPresenciaAgroquimicos> presenciaAgroquimicosRepo,
        IGenericRepository<PRONAT_INST_MIEL_CatPrimerColonia> primerColoniaRepo,
        IGenericRepository<PRONAT_INST_MIEL_CatProductos> productosRepo,
        IGenericRepository<PRONAT_INST_MIEL_CatRazaApis> razaApisRepo,
        IGenericRepository<PRONAT_INST_MIEL_CatServicios> serviciosRepo,
        IGenericRepository<PRONAT_INST_MIEL_CatTipoCaja> tipoCajaRepo,
        IGenericRepository<PRONAT_INST_MIEL_CatTipoLimite> tipoLimiteRepo,
        IGenericRepository<PRONAT_INST_MIEL_CatTipoMeliponario> tipoMeliponarioRepo,
        IGenericRepository<PRONAT_INST_MIEL_CatTipoSistema> tipoSistemaRepo,
        IGenericRepository<PRONAT_INST_MIEL_CatTratamientosDentro> tratamientosDentroRepo,
        IGenericRepository<PRONAT_INST_MIEL_CatTratamientosFuera> tratamientosFueraRepo,
        IGenericRepository<PRONAT_INST_MIEL_CatUbicacionMeliponario> ubicacionMeliponarioRepo,
        IGenericRepository<PRONAT_INST_MIEL_CatPracticasAgroecologicas> practicasAgroecologicasRepo,
        IGenericRepository<PRONAT_CatOtrosIngresos> otrosIngresosRepo,
        IGenericRepository<PRONAT_INST_MIEL_CatPlaga> plagaRepo,
        IGenericRepository<PRONAT_INST_MIEL_CatTratamientosDentroCaja> tratamientosDentroCajaRepo,
        IGenericRepository<PRONAT_INST_MIEL_CatTratamientosFueraCaja> tratamientosFueraCajaRepo



            )
        {
            _mapper = mapper;
            _iPRONAT_Repository = pronatRepository;
            _cargoTecnicoRepo = cargoTecnicoRepo;
            _categoriaCultivoRepo = categoriaCultivoRepo;
            _cicloAsignacionRepo = cicloAsignacionRepo;
            _cicloProductivoRepo = cicloProductivoRepo;
            _cultivoSistemaRepo = cultivoSistemaRepo;
            _estatusOperacionRepo = estatusOperacionRepo;
            _programaPertenenciaRepo = programaPertenenciaRepo;
            _regimenHidricoRepo = regimenHidricoRepo;
            _regionRepo = regionRepo;
            _regionEntidadRepo = regionEntidadRepo;


            _iPRONAT_CatGrupoIndigena = iPRONAT_CatGrupoIndigena;
            _iPRONAT_CatLenguaIndigena = iPRONAT_CatLenguaIndigena;
            _iPRONAT_CatRegimenAgrario = iPRONAT_CatRegimenAgrario;

            _texturaRepo = texturaRepo;
            _pendienteRepo = pendienteRepo;
            _phRepo = phRepo;
            _ceRepo = ceRepo;
            _orpRepo = orpRepo;
            _materiaOrganicaRepo = materiaOrganicaRepo;
            _sueloRepo = sueloRepo;
            _subSueloRepo = subSueloRepo;
            _jornalRepo = jornalRepo;
            _climaRepo = climaRepo;
            _sistemaProductivoRepo = sistemaProductivoRepo;
            _tipoComercializacionRepo = tipoComercializacionRepo;
            _semillaRepo = semillaRepo;

            _etapaRepo = etapaRepo;
            _practicaRepo = practicaRepo;
            _tipoManejoRepo = tipoManejoRepo;
            _insumoRepo = insumoRepo;
            _cicloAgricolaRepo = icloAgricolaRepo;
            _regimenHidricoInstRepo = regimenHidricoInstRepo;
            _colorSemillaRepo = colorSemillaRepo;
            _razaCultivoRepo = razaCultivoRepo;
            _tipoSiniestroRepo = tipoSiniestroRepo;
            _porcentajeSiniestroRepo = porcentajeSiniestroRepo;
            _destinoProduccionRepo = destinoProduccionRepo;
            _unidadRepo = unidadRepo;
            _mesesRepo = mesesRepo;
            _limiteRendimientoEntidadRepo = limiteRendimientoEntidadRepo;

            _campanasZoosanitariasRepo = campanasZoosanitariasRepo;
            _canalComercializacionRepo = canalComercializacionRepo;
            _metodoReproduccionRepo = metodoReproduccionRepo;
            _practicasLecheRepo = practicasLecheRepo;
            _razasHatoRepo = razasHatoRepo;
            _regimenAgrarioLecheRepo = regimenAgrarioLecheRepo;
            _regimenPropiedadRepo = regimenPropiedadRepo;
            _sistemaAlimentacionRepo = sistemaAlimentacionRepo;
            _tipoLecheRepo = tipoLecheRepo;

            _instrumentoLechePracticasRepo = instrumentoLechePracticasRepo;
            _accesoCentroAcopioRepo = accesoCentroAcopioRepo;
            _capacitacionAreaRepo = capacitacionAreaRepo;
            _cicloProduccionRepo = cicloProduccionRepo;
            _contenedorLecheRepo = contenedorLecheRepo;
            _danioEventosClimaticosRepo = danioEventosClimaticosRepo;
            _infraestructuraExistenteRepo = infraestructuraExistenteRepo;
            _institucionFinanciamientoRepo = institucionFinanciamientoRepo;
            _maquinariaEquipoPecuarioRepo = maquinariaEquipoPecuarioRepo;
            _medioTransporteLecheRepo = medioTransporteLecheRepo;
            _necesidadEquipoRepo = necesidadEquipoRepo;
            _necesidadInfraestructuraRepo = necesidadInfraestructuraRepo;
            _periodoPlagasRepo = periodoPlagasRepo;
            _servicioCrediticioRepo = servicioCrediticioRepo;
            _servicioUPPRepo = servicioUPPRepo;
            _sistemaRiegoRepo = sistemaRiegoRepo;
            _tipoApoyoRepo = tipoApoyoRepo;
            _tipoOrdenaRepo = tipoOrdenaRepo;

            _actividadExtraRepo = actividadExtraRepo;
            _asociacionRepo = asociacionRepo;
            _bioinsumosRepo = bioinsumosRepo;
            _causaDesechoRepo = causaDesechoRepo;
            _diagnosticoMastitisRepo = diagnosticoMastitisRepo;
            _enfermedadTrastornoRepo = enfermedadTrastornoRepo;
            _fuenteAguaAgrRepo = fuenteAguaAgrRepo;
            _fuenteAguaGanRepo = fuenteAguaGanRepo;
            _generoRepo = generoRepo;
            _identificacionAnimalesRepo = identificacionAnimalesRepo;
            _infraestructuraRepo = infraestructuraRepo;
            _practicaOrdenaRepo = practicaOrdenaRepo;
            _productoRepo = productoRepo;
            _quienInseminaRepo = quienInseminaRepo;
            _realizaEmpadreRepo = realizaEmpadreRepo;
            _sistemaPastoreoRepo = sistemaPastoreoRepo;
            _tenenciaTanqueRepo = tenenciaTanqueRepo;
            _tipoOrdenadoraRepo = tipoOrdenadoraRepo;
            _tipoRegistroRepo = tipoRegistroRepo;
            _tipoSuplementacionRepo = tipoSuplementacionRepo;
            _otrosIngresosRepo = otrosIngresosRepo;

            _arregloSiembraRepo = arregloSiembraRepo;
            _categoriaSemillaRepo = categoriaSemillaRepo;
            _colorSemillaFrijolRepo = colorSemillaFrijolRepo;
            _colorVariedadSemillaRepo = colorVariedadSemillaRepo;
            _especieRepo = especieRepo;
            _etapaFrijolRepo = etapaFrijolRepo;
            _habitoCrecimientoRepo = habitoCrecimientoRepo;
            _insumoFrijolRepo = insumoFrijolRepo;
            _manejoRepo = manejoRepo;
            _practicaFrijolRepo = practicaFrijolRepo;
            _regimenHidricoFrijolRepo = regimenHidricoFrijolRepo;
            _laboresMaizRepo = laboresMaizRepo;
            _laboresFrijolRepo = laboresFrijolRepo;

            _especiesMeliponinosRepo = especiesMeliponinosRepo;
            _incrementoColoniaRepo = incrementoColoniaRepo;
            _incrementoColoniaMeliponinaRepo = incrementoColoniaMeliponinaRepo;
            _limitesRepo = limitesRepo;
            _materialAhumadorRepo = materialAhumadorRepo;
            _presenciaAgroquimicosRepo = presenciaAgroquimicosRepo;
            _primerColoniaRepo = primerColoniaRepo;
            _productosRepo = productosRepo;
            _razaApisRepo = razaApisRepo;
            _serviciosRepo = serviciosRepo;
            _tipoCajaRepo = tipoCajaRepo;
            _tipoLimiteRepo = tipoLimiteRepo;
            _tipoMeliponarioRepo = tipoMeliponarioRepo;
            _tipoSistemaRepo = tipoSistemaRepo;
            _tratamientosDentroRepo = tratamientosDentroRepo;
            _tratamientosFueraRepo = tratamientosFueraRepo;
            _ubicacionMeliponarioRepo = ubicacionMeliponarioRepo;
            _practicasAgroecologicasRepo = practicasAgroecologicasRepo;
            _plagaRepo = plagaRepo;
            _tratamientosDentroCajaRepo = tratamientosDentroCajaRepo;
            _tratamientosFueraCajaRepo = tratamientosFueraCajaRepo;


        }

        public async Task<List<PRONAT_INST_MIEL_CatTratamientosFueraCajaDTO>> Leer_Lista_PRONAT_CatTratamientosFueraCaja()
        {
            var result = await _tratamientosFueraCajaRepo.Consultar();
            return _mapper.Map<List<PRONAT_INST_MIEL_CatTratamientosFueraCajaDTO>>(result);
        }

        public async Task<List<PRONAT_INST_MIEL_CatTratamientosDentroCajaDTO>> Leer_Lista_PRONAT_CatTratamientosDentroCaja()
        {
            var result = await _tratamientosDentroCajaRepo.Consultar();
            return _mapper.Map<List<PRONAT_INST_MIEL_CatTratamientosDentroCajaDTO>>(result);
        }

        public async Task<List<PRONAT_INST_MIEL_CatPlagaDTO>> Leer_Lista_PRONAT_CatPlagas()
        {
            var result = await _plagaRepo.Consultar();
            return _mapper.Map<List<PRONAT_INST_MIEL_CatPlagaDTO>>(result);
        }

        public async Task<List<PRONAT_INST_MIEL_CatPracticasAgroecologicasDTO>> Leer_Lista_PRONAT_CatPracticasAgroecologicas()
        {
            var result = await _practicasAgroecologicasRepo.Consultar();
            return _mapper.Map<List<PRONAT_INST_MIEL_CatPracticasAgroecologicasDTO>>(result);
        }

        public async Task<List<PRONAT_INST_MIEL_CatUbicacionMeliponarioDTO>> Leer_Lista_PRONAT_CatUbicacionMeliponario()
        {
            var result = await _ubicacionMeliponarioRepo.Consultar();
            return _mapper.Map<List<PRONAT_INST_MIEL_CatUbicacionMeliponarioDTO>>(result);
        }

        public async Task<List<PRONAT_INST_MIEL_CatTipoSistemaDTO>> Leer_Lista_PRONAT_CatTipoSistema()
        {
            var result = await _tipoSistemaRepo.Consultar();
            return _mapper.Map<List<PRONAT_INST_MIEL_CatTipoSistemaDTO>>(result);
        }

        public async Task<List<PRONAT_INST_MIEL_CatTipoMeliponarioDTO>> Leer_Lista_PRONAT_CatTipoMeliponario()
        {
            var result = await _tipoMeliponarioRepo.Consultar();
            return _mapper.Map<List<PRONAT_INST_MIEL_CatTipoMeliponarioDTO>>(result);
        }

        public async Task<List<PRONAT_INST_MIEL_CatTipoLimiteDTO>> Leer_Lista_PRONAT_CatTipoLimite()
        {
            var result = await _tipoLimiteRepo.Consultar();
            return _mapper.Map<List<PRONAT_INST_MIEL_CatTipoLimiteDTO>>(result);
        }

        public async Task<List<PRONAT_INST_MIEL_CatTipoCajaDTO>> Leer_Lista_PRONAT_CatTipoCaja()
        {
            var result = await _tipoCajaRepo.Consultar();
            return _mapper.Map<List<PRONAT_INST_MIEL_CatTipoCajaDTO>>(result);
        }

        public async Task<List<PRONAT_INST_MIEL_CatRazaApisDTO>> Leer_Lista_PRONAT_CatRazaApis()
        {
            var result = await _razaApisRepo.Consultar();
            return _mapper.Map<List<PRONAT_INST_MIEL_CatRazaApisDTO>>(result);
        }

        public async Task<List<PRONAT_INST_MIEL_CatProductosDTO>> Leer_Lista_PRONAT_CatProductos()
        {
            var result = await _productosRepo.Consultar();
            return _mapper.Map<List<PRONAT_INST_MIEL_CatProductosDTO>>(result);
        }

        public async Task<List<PRONAT_INST_MIEL_CatPresenciaAgroquimicosDTO>> Leer_Lista_PRONAT_CatPresenciaAgroquimicos()
        {
            var result = await _presenciaAgroquimicosRepo.Consultar();
            return _mapper.Map<List<PRONAT_INST_MIEL_CatPresenciaAgroquimicosDTO>>(result);
        }

        public async Task<List<PRONAT_INST_MIEL_CatMaterialAhumadorDTO>> Leer_Lista_PRONAT_CatMaterialAhumador()
        {
            var result = await _materialAhumadorRepo.Consultar();
            return _mapper.Map<List<PRONAT_INST_MIEL_CatMaterialAhumadorDTO>>(result);
        }

        public async Task<List<PRONAT_INST_MIEL_CatLimitesDTO>> Leer_Lista_PRONAT_CatLimites()
        {
            var result = await _limitesRepo.Consultar();
            return _mapper.Map<List<PRONAT_INST_MIEL_CatLimitesDTO>>(result);
        }

        public async Task<List<PRONAT_INST_MIEL_CatIncrementoColoniaDTO>> Leer_Lista_PRONAT_CatIncrementoColonia()
        {
            var result = await _incrementoColoniaRepo.Consultar();
            return _mapper.Map<List<PRONAT_INST_MIEL_CatIncrementoColoniaDTO>>(result);
        }

        public async Task<List<PRONAT_INST_MIEL_CatIncrementoColoniaMeliponinaDTO>> Leer_Lista_PRONAT_CatIncrementoColoniaMeliponina()
        {
            var result = await _incrementoColoniaMeliponinaRepo.Consultar();
            return _mapper.Map<List<PRONAT_INST_MIEL_CatIncrementoColoniaMeliponinaDTO>>(result);
        }

        public async Task<List<PRONAT_INST_MIEL_CatEspeciesMeliponinosDTO>> Leer_Lista_PRONAT_CatEspeciesMeliponinos()
        {
            var result = await _especiesMeliponinosRepo.Consultar();
            return _mapper.Map<List<PRONAT_INST_MIEL_CatEspeciesMeliponinosDTO>>(result);
        }

        public async Task<List<PRONAT_INST_MIEL_CatServiciosDTO>> Leer_Lista_PRONAT_CatServicios()
        {
            var result = await _serviciosRepo.Consultar();
            return _mapper.Map<List<PRONAT_INST_MIEL_CatServiciosDTO>>(result);
        }

        public async Task<List<PRONAT_INST_MIEL_CatTratamientosFueraDTO>> Leer_Lista_PRONAT_CatTratamientosFuera()
        {
            var result = await _tratamientosFueraRepo.Consultar();
            return _mapper.Map<List<PRONAT_INST_MIEL_CatTratamientosFueraDTO>>(result);
        }

        public async Task<List<PRONAT_INST_MIEL_CatTratamientosDentroDTO>> Leer_Lista_PRONAT_CatTratamientosDentro()
        {
            var result = await _tratamientosDentroRepo.Consultar();
            return _mapper.Map<List<PRONAT_INST_MIEL_CatTratamientosDentroDTO>>(result);
        }

        public async Task<List<PRONAT_INST_MIEL_CatPrimerColoniaDTO>> Leer_Lista_PRONAT_CatPrimerColonia()
        {
            var result = await _primerColoniaRepo.Consultar();
            return _mapper.Map<List<PRONAT_INST_MIEL_CatPrimerColoniaDTO>>(result);
        }

        





        public async Task<List<PRONAT_CatArregloSiembraDTO>> Leer_Lista_PRONAT_CatArregloSiembra()
        {
            var result = await _arregloSiembraRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatArregloSiembraDTO>>(result);
        }

        public async Task<List<PRONAT_CatCategoriaSemillaDTO>> Leer_Lista_PRONAT_CatCategoriaSemilla()
        {
            var result = await _categoriaSemillaRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatCategoriaSemillaDTO>>(result);
        }
        public async Task<List<PRONAT_CatColorSemillaFrijolDTO>> Leer_Lista_PRONAT_CatColorSemillaFrijol()
        {
            var result = await _colorSemillaFrijolRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatColorSemillaFrijolDTO>>(result);
        }
        public async Task<List<PRONAT_CatColorVariedadSemillaDTO>> Leer_Lista_PRONAT_CatColorVariedadSemilla()
        {
            var result = await _colorVariedadSemillaRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatColorVariedadSemillaDTO>>(result);
        }
        public async Task<List<PRONAT_CatEspecieDTO>> Leer_Lista_PRONAT_CatEspecie()
        {
            var result = await _especieRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatEspecieDTO>>(result);
        }
        public async Task<List<PRONAT_CatEtapaFrijolDTO>> Leer_Lista_PRONAT_CatEtapaFrijol()
        {
            var result = (await _etapaFrijolRepo.Consultar()).OrderBy(e => e.iOrdenMostrar);
            return _mapper.Map<List<PRONAT_CatEtapaFrijolDTO>>(result);
        }
        public async Task<List<PRONAT_CatHabitoCrecimientoDTO>> Leer_Lista_PRONAT_CatHabitoCrecimiento()
        {
            var result = await _habitoCrecimientoRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatHabitoCrecimientoDTO>>(result);
        }
        public async Task<List<PRONAT_CatInsumoFrijolDTO>> Leer_Lista_PRONAT_CatInsumoFrijol()
        {
            var result = await _insumoFrijolRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatInsumoFrijolDTO>>(result);
        }
        public async Task<List<PRONAT_CatManejoDTO>> Leer_Lista_PRONAT_CatManejo()
        {
            var result = await _manejoRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatManejoDTO>>(result);
        }
        public async Task<List<PRONAT_CatPracticaFrijolDTO>> Leer_Lista_PRONAT_CatPracticaFrijol()
        {
            var result = await _practicaFrijolRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatPracticaFrijolDTO>>(result);
        }
        public async Task<List<PRONAT_CatRegimenHidricoFrijolDTO>> Leer_Lista_PRONAT_CatRegimenHidricoFrijol()
        {
            var result = await _regimenHidricoFrijolRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatRegimenHidricoFrijolDTO>>(result);
        }

        public async Task<List<PRONAT_LaboresFrijolDTO>> Leer_Lista_PRONAT_LaboresFrijol()
        {
            var result = await _laboresFrijolRepo.Consultar();
            return _mapper.Map<List<PRONAT_LaboresFrijolDTO>>(result.ToList().Where(f => f.bActivo == true));
        }

        public async Task<List<PRONAT_CatActividadExtraDTO>> Leer_Lista_PRONAT_CatActividadExtra()
        {
            var result = await _actividadExtraRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatActividadExtraDTO>>(result);
        }

        public async Task<List<PRONAT_CatAsociacionDTO>> Leer_Lista_PRONAT_CatAsociacion()
        {
            var result = await _asociacionRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatAsociacionDTO>>(result);
        }


        public async Task<List<PRONAT_CatBioinsumosDTO>> Leer_Lista_PRONAT_CatBioinsumos()
        {
            var result = await _bioinsumosRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatBioinsumosDTO>>(result);
        }
        public async Task<List<PRONAT_CatCausaDesechoDTO>> Leer_Lista_PRONAT_CatCausaDesecho()
        {
            var result = await _causaDesechoRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatCausaDesechoDTO>>(result);
        }
        public async Task<List<PRONAT_CatDiagnosticoMastitisDTO>> Leer_Lista_PRONAT_CatDiagnosticoMastitis()
        {
            var result = await _diagnosticoMastitisRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatDiagnosticoMastitisDTO>>(result);
        }
        public async Task<List<PRONAT_CatEnfermedadTrastornoDTO>> Leer_Lista_PRONAT_CatEnfermedadTrastorno()
        {
            var result = await _enfermedadTrastornoRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatEnfermedadTrastornoDTO>>(result);
        }
        public async Task<List<PRONAT_CatFuenteAguaAgrDTO>> Leer_Lista_PRONAT_CatFuenteAguaAgr()
        {
            var result = await _fuenteAguaAgrRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatFuenteAguaAgrDTO>>(result);
        }
        public async Task<List<PRONAT_CatFuenteAguaGanDTO>> Leer_Lista_PRONAT_CatFuenteAguaGan()
        {
            var result = await _fuenteAguaGanRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatFuenteAguaGanDTO>>(result);
        }
        public async Task<List<PRONAT_CatGeneroDTO>> Leer_Lista_PRONAT_CatGenero()
        {
            var result = await _generoRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatGeneroDTO>>(result);
        }
        public async Task<List<PRONAT_CatIdentificacionAnimalesDTO>> Leer_Lista_PRONAT_CatIdentificacionAnimales()
        {
            var result = await _identificacionAnimalesRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatIdentificacionAnimalesDTO>>(result);
        }
        public async Task<List<PRONAT_CatInfraestructuraDTO>> Leer_Lista_PRONAT_CatInfraestructura()
        {
            var result = await _infraestructuraRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatInfraestructuraDTO>>(result);
        }

        public async Task<List<PRONAT_CatPracticaOrdenaDTO>> Leer_Lista_PRONAT_CatPracticaOrdena()
        {
            var result = await _practicaOrdenaRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatPracticaOrdenaDTO>>(result);
        }
        public async Task<List<PRONAT_CatProductoDTO>> Leer_Lista_PRONAT_CatProducto()
        {
            var result = await _productoRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatProductoDTO>>(result);
        }

        public async Task<List<PRONAT_CatQuienInseminaDTO>> Leer_Lista_PRONAT_CatQuienInsemina()
        {
            var result = await _quienInseminaRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatQuienInseminaDTO>>(result);
        }
        public async Task<List<PRONAT_CatRealizaEmpadreDTO>> Leer_Lista_PRONAT_CatRealizaEmpadre()
        {
            var result = await _realizaEmpadreRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatRealizaEmpadreDTO>>(result);
        }
        public async Task<List<PRONAT_CatSistemaPastoreoDTO>> Leer_Lista_PRONAT_CatSistemaPastoreo()
        {
            var result = await _sistemaPastoreoRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatSistemaPastoreoDTO>>(result);
        }
        public async Task<List<PRONAT_CatTenenciaTanqueDTO>> Leer_Lista_PRONAT_CatTenenciaTanque()
        {
            var result = await _tenenciaTanqueRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatTenenciaTanqueDTO>>(result);
        }

        public async Task<List<PRONAT_CatTipoOrdenadoraDTO>> Leer_Lista_PRONAT_CatTipoOrdenadora()
        {
            var result = await _tipoOrdenadoraRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatTipoOrdenadoraDTO>>(result);
        }
        public async Task<List<PRONAT_CatTipoRegistroDTO>> Leer_Lista_PRONAT_CatTipoRegistro()
        {
            var result = await _tipoRegistroRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatTipoRegistroDTO>>(result);
        }
        public async Task<List<PRONAT_CatTipoSuplementacionDTO>> Leer_Lista_PRONAT_CatTipoSuplementacion()
        {
            var result = await _tipoSuplementacionRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatTipoSuplementacionDTO>>(result);
        }

        public async Task<List<PRONAT_CatOtrosIngresosDTO>> Leer_Lista_PRONAT_CatOtrosIngresos()
        {
            var result = await _otrosIngresosRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatOtrosIngresosDTO>>(result);
        }




        public async Task<List<PRONAT_CatTipoOrdenaDTO>> Leer_Lista_PRONAT_CatTipoOrdena()
        {
            var result = await _tipoOrdenaRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatTipoOrdenaDTO>>(result);
        }

        public async Task<List<PRONAT_InstrumentoLechePracticasDTO>> Leer_Lista_PRONAT_InstrumentoLechePracticas()
        {
            var result = await _instrumentoLechePracticasRepo.Consultar();
            return _mapper.Map<List<PRONAT_InstrumentoLechePracticasDTO>>(result);
        }

        public async Task<List<PRONAT_INSTLECHE_CatAccesoCentroAcopioDTO>> Leer_Lista_PRONAT_INSTLECHE_CatAccesoCentroAcopio()
        {
            var result = await _accesoCentroAcopioRepo.Consultar();
            return _mapper.Map<List<PRONAT_INSTLECHE_CatAccesoCentroAcopioDTO>>(result);
        }

        public async Task<List<PRONAT_INSTLECHE_CatCapacitacionAreaDTO>> Leer_Lista_PRONAT_INSTLECHE_CatCapacitacionArea()
        {
            var result = await _capacitacionAreaRepo.Consultar();
            return _mapper.Map<List<PRONAT_INSTLECHE_CatCapacitacionAreaDTO>>(result);
        }

        public async Task<List<PRONAT_INSTLECHE_CatCicloProduccionDTO>> Leer_Lista_PRONAT_INSTLECHE_CatCicloProduccion()
        {
            var result = await _cicloProduccionRepo.Consultar();
            return _mapper.Map<List<PRONAT_INSTLECHE_CatCicloProduccionDTO>>(result);
        }

        public async Task<List<PRONAT_INSTLECHE_CatContenedorLecheDTO>> Leer_Lista_PRONAT_INSTLECHE_CatContenedorLeche()
        {
            var result = await _contenedorLecheRepo.Consultar();
            return _mapper.Map<List<PRONAT_INSTLECHE_CatContenedorLecheDTO>>(result);
        }

        public async Task<List<PRONAT_INSTLECHE_CatDanioEventosClimaticosDTO>> Leer_Lista_PRONAT_INSTLECHE_CatDanioEventosClimaticos()
        {
            var result = await _danioEventosClimaticosRepo.Consultar();
            return _mapper.Map<List<PRONAT_INSTLECHE_CatDanioEventosClimaticosDTO>>(result);
        }

        public async Task<List<PRONAT_INSTLECHE_CatInfraestructuraExistenteDTO>> Leer_Lista_PRONAT_INSTLECHE_CatInfraestructuraExistente()
        {
            var result = await _infraestructuraExistenteRepo.Consultar();
            return _mapper.Map<List<PRONAT_INSTLECHE_CatInfraestructuraExistenteDTO>>(result);
        }

        public async Task<List<PRONAT_INSTLECHE_CatInstitucionFinanciamientoDTO>> Leer_Lista_PRONAT_INSTLECHE_CatInstitucionFinanciamiento()
        {
            var result = await _institucionFinanciamientoRepo.Consultar();
            return _mapper.Map<List<PRONAT_INSTLECHE_CatInstitucionFinanciamientoDTO>>(result);
        }

        public async Task<List<PRONAT_INSTLECHE_CatMaquinariaEquipoPecuarioDTO>> Leer_Lista_PRONAT_INSTLECHE_CatMaquinariaEquipoPecuario()
        {
            var result = await _maquinariaEquipoPecuarioRepo.Consultar();
            return _mapper.Map<List<PRONAT_INSTLECHE_CatMaquinariaEquipoPecuarioDTO>>(result);
        }

        public async Task<List<PRONAT_INSTLECHE_CatMedioTransporteLecheDTO>> Leer_Lista_PRONAT_INSTLECHE_CatMedioTransporteLeche()
        {
            var result = await _medioTransporteLecheRepo.Consultar();
            return _mapper.Map<List<PRONAT_INSTLECHE_CatMedioTransporteLecheDTO>>(result);
        }

        public async Task<List<PRONAT_INSTLECHE_CatNecesidadEquipoDTO>> Leer_Lista_PRONAT_INSTLECHE_CatNecesidadEquipo()
        {
            var result = await _necesidadEquipoRepo.Consultar();
            return _mapper.Map<List<PRONAT_INSTLECHE_CatNecesidadEquipoDTO>>(result);
        }

        public async Task<List<PRONAT_INSTLECHE_CatNecesidadInfraestructuraDTO>> Leer_Lista_PRONAT_INSTLECHE_CatNecesidadInfraestructura()
        {
            var result = await _necesidadInfraestructuraRepo.Consultar();
            return _mapper.Map<List<PRONAT_INSTLECHE_CatNecesidadInfraestructuraDTO>>(result);
        }

        public async Task<List<PRONAT_INSTLECHE_CatPeriodoPlagasDTO>> Leer_Lista_PRONAT_INSTLECHE_CatPeriodoPlagas()
        {
            var result = await _periodoPlagasRepo.Consultar();
            return _mapper.Map<List<PRONAT_INSTLECHE_CatPeriodoPlagasDTO>>(result);
        }

        public async Task<List<PRONAT_INSTLECHE_CatServicioCrediticioDTO>> Leer_Lista_PRONAT_INSTLECHE_CatServicioCrediticio()
        {
            var result = await _servicioCrediticioRepo.Consultar();
            return _mapper.Map<List<PRONAT_INSTLECHE_CatServicioCrediticioDTO>>(result);
        }

        public async Task<List<PRONAT_INSTLECHE_CatServicioUPPDTO>> Leer_Lista_PRONAT_INSTLECHE_CatServicioUPP()
        {
            var result = await _servicioUPPRepo.Consultar();
            return _mapper.Map<List<PRONAT_INSTLECHE_CatServicioUPPDTO>>(result);
        }

        public async Task<List<PRONAT_INSTLECHE_CatTipoApoyoDTO>> Leer_Lista_PRONAT_INSTLECHE_CatTipoApoyo()
        {
            var result = await _tipoApoyoRepo.Consultar();
            return _mapper.Map<List<PRONAT_INSTLECHE_CatTipoApoyoDTO>>(result);
        }

        public async Task<List<PRONAT_INSTLECHE_CatSistemaRiegoDTO>> Leer_Lista_PRONAT_INSTLECHE_CatSistemaRiego()
        {
            var result = await _sistemaRiegoRepo.Consultar();
            return _mapper.Map<List<PRONAT_INSTLECHE_CatSistemaRiegoDTO>>(result);
        }

        public async Task<List<PRONAT_CatCampanasZoosanitariasDTO>> Leer_Lista_PRONAT_CatCampanasZoosanitarias()
        {
            var result = await _campanasZoosanitariasRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatCampanasZoosanitariasDTO>>(result);
        }

        public async Task<List<PRONAT_CatCanalComercializacionDTO>> Leer_Lista_PRONAT_CatCanalComercializacion()
        {
            var result = await _canalComercializacionRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatCanalComercializacionDTO>>(result);
        }

        public async Task<List<PRONAT_CatMetodoReproduccionDTO>> Leer_Lista_PRONAT_CatMetodoReproduccion()
        {
            var result = await _metodoReproduccionRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatMetodoReproduccionDTO>>(result);
        }

        public async Task<List<PRONAT_CatPracticasLecheDTO>> Leer_Lista_PRONAT_CatPracticasLeche()
        {
            var result = await _practicasLecheRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatPracticasLecheDTO>>(result);
        }

        public async Task<List<PRONAT_CatRazasHatoDTO>> Leer_Lista_PRONAT_CatRazasHato()
        {
            var result = await _razasHatoRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatRazasHatoDTO>>(result);
        }

        public async Task<List<PRONAT_CatRegimenAgrarioLecheDTO>> Leer_Lista_PRONAT_CatRegimenAgrarioLeche()
        {
            var result = await _regimenAgrarioLecheRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatRegimenAgrarioLecheDTO>>(result);
        }

        public async Task<List<PRONAT_CatRegimenPropiedadDTO>> Leer_Lista_PRONAT_CatRegimenPropiedad()
        {
            var result = await _regimenPropiedadRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatRegimenPropiedadDTO>>(result);
        }

        public async Task<List<PRONAT_CatSistemaAlimentacionDTO>> Leer_Lista_PRONAT_CatSistemaAlimentacion()
        {
            var result = await _sistemaAlimentacionRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatSistemaAlimentacionDTO>>(result);
        }

        public async Task<List<PRONAT_CatTipoLecheDTO>> Leer_Lista_PRONAT_CatTipoLeche()
        {
            var result = await _tipoLecheRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatTipoLecheDTO>>(result);
        }



        public async Task<List<PRONAT_CatEtapaDTO>> Leer_Lista_PRONAT_CatEtapa()
        {
            var result = (await _etapaRepo.Consultar()).OrderBy(e => e.iOrdenMostrar);
            return _mapper.Map<List<PRONAT_CatEtapaDTO>>(result);
        }

        public async Task<List<PRONAT_CatPracticaDTO>> Leer_Lista_PRONAT_CatPractica()
        {
            var result = await _practicaRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatPracticaDTO>>(result);
        }

        public async Task<List<PRONAT_CatTipoManejoDTO>> Leer_Lista_PRONAT_CatTipoManejo()
        {
            var result = await _tipoManejoRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatTipoManejoDTO>>(result);
        }

        public async Task<List<PRONAT_CatInsumoDTO>> Leer_Lista_PRONAT_CatInsumo()
        {
            var result = await _insumoRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatInsumoDTO>>(result);
        }

        public async Task<List<PRONAT_CatCicloAgricolaDTO>> Leer_Lista_PRONAT_CatCicloAgricola()
        {
            var result = await _cicloAgricolaRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatCicloAgricolaDTO>>(result);
        }

        public async Task<List<PRONAT_CatRegimenHidricoInstDTO>> Leer_Lista_PRONAT_CatRegimenHidricoInst()
        {
            var result = await _regimenHidricoInstRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatRegimenHidricoInstDTO>>(result);
        }

        public async Task<List<PRONAT_CatColorSemillaDTO>> Leer_Lista_PRONAT_CatColorSemilla()
        {
            var result = await _colorSemillaRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatColorSemillaDTO>>(result);
        }

        public async Task<List<PRONAT_CatRazaCultivoDTO>> Leer_Lista_PRONAT_CatRazaCultivo()
        {
            var result = await _razaCultivoRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatRazaCultivoDTO>>(result);
        }

        public async Task<List<PRONAT_CatPorcentajeSiniestroDTO>> Leer_Lista_PRONAT_CatPorcentajeSiniestro()
        {
            var result = await _porcentajeSiniestroRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatPorcentajeSiniestroDTO>>(result);
        }

        public async Task<List<PRONAT_CatDestinoProduccionDTO>> Leer_Lista_PRONAT_CatDestinoProduccion()
        {
            var result = await _destinoProduccionRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatDestinoProduccionDTO>>(result);
        }

        public async Task<List<PRONAT_CatUnidadDTO>> Leer_Lista_PRONAT_CatPRONAT_CatUnidad()
        {
            var result = await _unidadRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatUnidadDTO>>(result);
        }

        public async Task<List<PRONAT_CatLimiteRendimientoEntidadDTO>> Leer_Lista_PRONAT_CatLimiteRendimientoEntidad()
        {
            var result = await _limiteRendimientoEntidadRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatLimiteRendimientoEntidadDTO>>(result);
        }

        public async Task<List<PRONAT_CatMesesDTO>> Leer_Lista_PRONAT_CatPRONAT_CatMeses()
        {
            var result = await _mesesRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatMesesDTO>>(result);
        }

        public async Task<List<PRONAT_CatTipoSiniestroDTO>> Leer_Lista_PRONAT_CatTipoSiniestro()
        {
            var result = await _tipoSiniestroRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatTipoSiniestroDTO>>(result);
        }

        public async Task<List<PRONAT_CatCargoTecnicoDTO>> Leer_Lista_PRONAT_CatCargoTecnico()
        {
            var result = await _cargoTecnicoRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatCargoTecnicoDTO>>(result);
        }

        public async Task<List<PRONAT_CatCategoriaCultivoDTO>> Leer_Lista_PRONAT_CatCategoriaCultivo()
        {
            var result = await _categoriaCultivoRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatCategoriaCultivoDTO>>(result);
        }

        public async Task<List<PRONAT_CatCicloAsignacionDTO>> Leer_Lista_PRONAT_CatCicloAsignacion()
        {
            var result = await _cicloAsignacionRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatCicloAsignacionDTO>>(result);
        }

        public async Task<List<PRONAT_CatCicloProductivoDTO>> Leer_Lista_PRONAT_CatCicloProductivo()
        {
            var result = await _cicloProductivoRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatCicloProductivoDTO>>(result);
        }

        public async Task<List<PRONAT_CatCultivoSistemaDTO>> Leer_Lista_PRONAT_CatCultivoSistema(int iCveCategoriaCultivo)
        {
            var result = await _cultivoSistemaRepo.Consultar();
            var filtered = result.Where(r => r.iCveCategoriaCultivo == iCveCategoriaCultivo).ToList();
            return _mapper.Map<List<PRONAT_CatCultivoSistemaDTO>>(filtered);
        }

        public async Task<List<PRONAT_CatCultivoSistemaDTO>?> Leer_Lista_PRONAT_CatCultivoSistemaCompleto()
        {
            var result = await _cultivoSistemaRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatCultivoSistemaDTO>>(result);
        }

        public async Task<List<PRONAT_CatEstatusOperacionDTO>> Leer_Lista_PRONAT_CatEstatusOperacion(string cTipoEstatusOperacion)
        {
            var result = await _estatusOperacionRepo.Consultar();
            var filtered = result.Where(r => r.cTipoEstatusOperacion == cTipoEstatusOperacion).ToList();
            return _mapper.Map<List<PRONAT_CatEstatusOperacionDTO>>(filtered);
        }

        public async Task<List<PRONAT_CatEstatusOperacionDTO>?> Leer_Lista_PRONAT_CatEstatusOperacionCompleto()
        {
            var result = await _estatusOperacionRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatEstatusOperacionDTO>>(result);
        }

        public async Task<List<PRONAT_CatGrupoIndigenaDTO>?> Leer_Lista_PRONAT_CatGrupoIndigena()
        {
            var result = await _iPRONAT_CatGrupoIndigena.Consultar();
            return _mapper.Map<List<PRONAT_CatGrupoIndigenaDTO>>(result);
        }

        public async Task<List<PRONAT_CatLenguaIndigenaDTO>?> Leer_Lista_PRONAT_CatLenguaIndigena()
        {
            var result = await _iPRONAT_CatLenguaIndigena.Consultar();
            return _mapper.Map<List<PRONAT_CatLenguaIndigenaDTO>>(result);
        }

        public async Task<List<PRONAT_CatProgramaPertenenciaDTO>> Leer_Lista_PRONAT_CatProgramaPertenencia()
        {
            var result = await _programaPertenenciaRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatProgramaPertenenciaDTO>>(result);
        }

        public async Task<List<PRONAT_CatRegimenAgrarioDTO>?> Leer_Lista_PRONAT_CatRegimenAgrario()
        {
            var result = await _iPRONAT_CatRegimenAgrario.Consultar();
            return _mapper.Map<List<PRONAT_CatRegimenAgrarioDTO>>(result);
        }

        public async Task<List<PRONAT_CatRegimenHidricoDTO>> Leer_Lista_PRONAT_CatRegimenHidrico()
        {
            var result = await _regimenHidricoRepo.Consultar(f => f.bActivo == true);
            return _mapper.Map<List<PRONAT_CatRegimenHidricoDTO>>(result);
        }

        public async Task<List<PRONAT_CatRegionDTO>> Leer_Lista_PRONAT_CatRegion()
        {
            var result = await _regionRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatRegionDTO>>(result);
        }

        public async Task<List<PRONAT_CatRegionEntidadDTO>> Leer_Lista_PRONAT_CatRegionEntidad(int iCveEntidadFederativa)
        {
            var result = await _regionEntidadRepo.Consultar();
            var filtered = result.Where(r => r.iCveEntidadFederativa == iCveEntidadFederativa).ToList();
            return _mapper.Map<List<PRONAT_CatRegionEntidadDTO>>(filtered);
        }




        public async Task<bool> PRONAT_Editar_CatCargoTecnico(PRONAT_CatCargoTecnicoDTO item)
        {
            var entity = await _cargoTecnicoRepo.Obtener(c => c.iCveCargoTecnico == item.iCveCargoTecnico);
            if (entity == null) return false;

            entity.cDescCargoTecnico = item.cDescCargoTecnico;
            entity.bActivo = item.bActivo ?? true;

            await _cargoTecnicoRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatCategoriaCultivo(PRONAT_CatCategoriaCultivoDTO item)
        {
            var entity = await _categoriaCultivoRepo.Obtener(c => c.iCveCategoriaCultivo == item.iCveCategoriaCultivo);
            if (entity == null) return false;

            entity.cDescCategoriaCultivo = item.cDescCategoriaCultivo;
            entity.bActivo = item.bActivo ?? true;

            await _categoriaCultivoRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatCicloAsignacion(PRONAT_CatCicloAsignacionDTO item)
        {
            var entity = await _cicloAsignacionRepo.Obtener(c => c.iCveCicloAsignacion == item.iCveCicloAsignacion);
            if (entity == null) return false;

            entity.bActivo = item.bActivo ?? true;

            await _cicloAsignacionRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatCicloProductivo(PRONAT_CatCicloProductivoDTO item)
        {
            var entity = await _cicloProductivoRepo.Obtener(c => c.iCveCicloProductivo == item.iCveCicloProductivo);
            if (entity == null) return false;

            entity.cDescCicloProductivo = item.cDescCicloProductivo;
            entity.bActivo = item.bActivo ?? true;

            await _cicloProductivoRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatCultivoSistema(PRONAT_CatCultivoSistemaDTO item)
        {
            var entity = await _cultivoSistemaRepo.Obtener(c => c.iCveCultivoSistema == item.iCveCultivoSistema);
            if (entity == null) return false;

            entity.cDescCultivoSistema = item.cDescCultivoSistema;
            entity.iCveCategoriaCultivo = item.iCveCategoriaCultivo ?? 0;
            entity.bActivo = item.bActivo ?? true;

            await _cultivoSistemaRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatEstatusOperacion(PRONAT_CatEstatusOperacionDTO item)
        {
            var entity = await _estatusOperacionRepo.Obtener(c => c.iCveEstatusOperacion == item.iCveEstatusOperacion);
            if (entity == null) return false;

            entity.cDescEstatusOperacion = item.cDescEstatusOperacion;
            entity.cTipoEstatusOperacion = item.cTipoEstatusOperacion;
            entity.bActivo = (bool)item.bActivo;

            await _estatusOperacionRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatGrupoIndigena(PRONAT_CatGrupoIndigenaDTO item)
        {
            var entity = await _iPRONAT_CatGrupoIndigena.Obtener(g => g.iCveGrupoIndigena == item.iCveGrupoIndigena);
            if (entity == null) return false;

            entity.cDescGrupoIndigena = item.cDescGrupoIndigena;
            entity.bActivo = (bool)item.bActivo;

            await _iPRONAT_CatGrupoIndigena.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatLenguaIndigena(PRONAT_CatLenguaIndigenaDTO item)
        {
            var entity = await _iPRONAT_CatLenguaIndigena.Obtener(l => l.iCveLenguaIndigena == item.iCveLenguaIndigena);
            if (entity == null) return false;

            entity.cDescLenguaIndigena = item.cDescLenguaIndigena;
            entity.bActivo = (bool)item.bActivo;

            await _iPRONAT_CatLenguaIndigena.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatProgramaPertenencia(PRONAT_CatProgramaPertenenciaDTO item)
        {
            var entity = await _programaPertenenciaRepo.Obtener(c => c.iCveProgramaPertenencia == item.iCveProgramaPertenencia);
            if (entity == null) return false;

            entity.cDescProgramaPertenencia = item.cDescProgramaPertenencia;
            entity.bActivo = (bool)item.bActivo;

            await _programaPertenenciaRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatRegimenAgrario(PRONAT_CatRegimenAgrarioDTO item)
        {
            var entity = await _iPRONAT_CatRegimenAgrario.Obtener(l => l.iCveRegimenAgrario == item.iCveRegimenAgrario);
            if (entity == null) return false;

            entity.cDescRegimenAgrario = item.cDescRegimenAgrario;
            entity.bActivo = (bool)item.bActivo;

            await _iPRONAT_CatRegimenAgrario.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatRegimenHidrico(PRONAT_CatRegimenHidricoDTO item)
        {
            var entity = await _regimenHidricoRepo.Obtener(c => c.iCveRegimenHidrico == item.iCveRegimenHidrico);
            if (entity == null) return false;

            entity.cDescRegimenHidrico = item.cDescRegimenHidrico;
            entity.bActivo = (bool)item.bActivo;

            await _regimenHidricoRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatRegion(PRONAT_CatRegionDTO item)
        {
            var entity = await _regionRepo.Obtener(c => c.iCveRegion == item.iCveRegion);
            if (entity == null) return false;

            entity.cDescRegion = item.cDescRegion;
            entity.bActivo = (bool)item.bActivo;

            await _regionRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatRegionEntidad(PRONAT_CatRegionEntidadDTO item)
        {
            var entity = await _regionEntidadRepo.Obtener(c => c.iCveRegistro == item.iCveRegistro);
            if (entity == null) return false;

            entity.bEstatus = (bool)item.bEstatus;

            await _regionEntidadRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatCargoTecnico(PRONAT_CatCargoTecnicoDTO item)
        {
            var exists = await _cargoTecnicoRepo.Consultar(e =>
     e.cDescCargoTecnico.ToLower() == item.cDescCargoTecnico.ToLower());

            if (exists.Any())
                throw new InvalidOperationException($"El cargo técnico '{item.cDescCargoTecnico}' ya existe");

            var entity = _mapper.Map<PRONAT_CatCargoTecnico>(item);
            await _cargoTecnicoRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatCategoriaCultivo(PRONAT_CatCategoriaCultivoDTO item)
        {
            var exists = await _categoriaCultivoRepo.Consultar(e =>
                e.cDescCategoriaCultivo.Equals(item.cDescCategoriaCultivo, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"La categoría de cultivo '{item.cDescCategoriaCultivo}' ya existe");

            var entity = _mapper.Map<PRONAT_CatCategoriaCultivo>(item);
            await _categoriaCultivoRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatCicloAsignacion(PRONAT_CatCicloAsignacionDTO item)
        {
            var exists = await _cicloAsignacionRepo.Consultar(e =>
                e.iMes == item.iMes && e.iAnio == item.iAnio);

            if (exists.Any())
                throw new InvalidOperationException($"El ciclo de asignación '{item.iAnio}'-'{item.iMes}' ya existe");

            var entity = _mapper.Map<PRONAT_CatCicloAsignacion>(item);
            await _cicloAsignacionRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatCicloProductivo(PRONAT_CatCicloProductivoDTO item)
        {
            var exists = await _cicloProductivoRepo.Consultar(e =>
                e.cDescCicloProductivo.Equals(item.cDescCicloProductivo, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"El ciclo productivo '{item.cDescCicloProductivo}' ya existe");

            var entity = _mapper.Map<PRONAT_CatCicloProductivo>(item);
            await _cicloProductivoRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatCultivoSistema(PRONAT_CatCultivoSistemaDTO item)
        {
            var exists = await _cultivoSistemaRepo.Consultar(e =>
                e.cDescCultivoSistema.Equals(item.cDescCultivoSistema, StringComparison.OrdinalIgnoreCase) &&
                e.iCveCategoriaCultivo == item.iCveCategoriaCultivo);

            if (exists.Any())
                throw new InvalidOperationException($"El sistema de cultivo '{item.cDescCultivoSistema}' ya existe para esta categoría");

            var entity = _mapper.Map<PRONAT_CatCultivoSistema>(item);
            await _cultivoSistemaRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatEstatusOperacion(PRONAT_CatEstatusOperacionDTO item)
        {
            var exists = await _estatusOperacionRepo.Consultar(e =>
                e.cDescEstatusOperacion.Equals(item.cDescEstatusOperacion, StringComparison.OrdinalIgnoreCase) &&
                e.cTipoEstatusOperacion == item.cTipoEstatusOperacion);

            if (exists.Any())
                throw new InvalidOperationException($"El estatus de operación '{item.cDescEstatusOperacion}' ya existe para este tipo");

            var entity = _mapper.Map<PRONAT_CatEstatusOperacion>(item);
            await _estatusOperacionRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatGrupoIndigena(PRONAT_CatGrupoIndigenaDTO item)
        {
            var exists = await _iPRONAT_CatGrupoIndigena.Consultar(e =>
                e.cDescGrupoIndigena.Equals(item.cDescGrupoIndigena, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"El grupo indígena '{item.cDescGrupoIndigena}' ya existe");

            var entity = _mapper.Map<PRONAT_CatGrupoIndigena>(item);
            await _iPRONAT_CatGrupoIndigena.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatLenguaIndigena(PRONAT_CatLenguaIndigenaDTO item)
        {
            var exists = await _iPRONAT_CatLenguaIndigena.Consultar(e =>
                e.cDescLenguaIndigena.Equals(item.cDescLenguaIndigena, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"La lengua indígena '{item.cDescLenguaIndigena}' ya existe");

            var entity = _mapper.Map<PRONAT_CatLenguaIndigena>(item);
            await _iPRONAT_CatLenguaIndigena.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatProgramaPertenencia(PRONAT_CatProgramaPertenenciaDTO item)
        {
            var exists = await _programaPertenenciaRepo.Consultar(e =>
                e.cDescProgramaPertenencia.Equals(item.cDescProgramaPertenencia, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"El programa de pertenencia '{item.cDescProgramaPertenencia}' ya existe");

            var entity = _mapper.Map<PRONAT_CatProgramaPertenencia>(item);
            await _programaPertenenciaRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatRegimenAgrario(PRONAT_CatRegimenAgrarioDTO item)
        {
            var exists = await _iPRONAT_CatRegimenAgrario.Consultar(e =>
                e.cDescRegimenAgrario.Equals(item.cDescRegimenAgrario, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"La lengua indígena '{item.cDescRegimenAgrario}' ya existe");

            var entity = _mapper.Map<PRONAT_CatRegimenAgrario>(item);
            await _iPRONAT_CatRegimenAgrario.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatRegimenHidrico(PRONAT_CatRegimenHidricoDTO item)
        {
            var exists = await _regimenHidricoRepo.Consultar(e =>
                e.cDescRegimenHidrico.Equals(item.cDescRegimenHidrico, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"El régimen hídrico '{item.cDescRegimenHidrico}' ya existe");

            var entity = _mapper.Map<PRONAT_CatRegimenHidrico>(item);
            await _regimenHidricoRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatRegion(PRONAT_CatRegionDTO item)
        {
            var exists = await _regionRepo.Consultar(e =>
                e.cDescRegion.Equals(item.cDescRegion, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"La región '{item.cDescRegion}' ya existe");

            var entity = _mapper.Map<PRONAT_CatRegion>(item);
            await _regionRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatRegionEntidad(PRONAT_CatRegionEntidadDTO item)
        {
            var exists = await _regionEntidadRepo.Consultar(e =>
                e.iCveRegion == item.iCveRegion &&
                e.iCveEntidadFederativa == item.iCveEntidadFederativa);

            if (exists.Any())
                throw new InvalidOperationException($"Esta relación región-entidad ya existe");

            var entity = _mapper.Map<PRONAT_CatRegionEntidad>(item);
            await _regionEntidadRepo.Crear(entity);
            return true;
        }

        public async Task<List<PRONAT_LaboresMaizDTO>> Leer_Lista_PRONAT_LaboresMaiz()
        {
            var result = await _laboresMaizRepo.Consultar();
            return _mapper.Map<List<PRONAT_LaboresMaizDTO>>(result.ToList().Where(f => f.bActivo == true));
        }        
        

        public async Task<List<PRONAT_CatTexturaDTO>> Leer_Lista_PRONAT_CatTextura()
        {
            var result = await _texturaRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatTexturaDTO>>(result.ToList().Where(f => f.bActivo == true));
        }

        public async Task<List<PRONAT_CatPendienteDTO>> Leer_Lista_PRONAT_CatPendiente()
        {
            var result = await _pendienteRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatPendienteDTO>>(result.ToList().Where(f => f.bActivo == true));
        }

        public async Task<List<PRONAT_CatPhDTO>> Leer_Lista_PRONAT_CatPh()
        {
            var result = await _phRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatPhDTO>>(result.ToList().Where(f => f.bActivo == true));
        }

        public async Task<List<PRONAT_CatCeDTO>> Leer_Lista_PRONAT_CatCe()
        {
            var result = await _ceRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatCeDTO>>(result.ToList().Where(f => f.bActivo == true));
        }

        public async Task<List<PRONAT_CatOrpDTO>> Leer_Lista_PRONAT_CatOrp()
        {
            var result = await _orpRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatOrpDTO>>(result.ToList().Where(f => f.bActivo == true));
        }

        public async Task<List<PRONAT_CatMateriaOrganicaDTO>> Leer_Lista_PRONAT_CatMateriaOrganica()
        {
            var result = await _materiaOrganicaRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatMateriaOrganicaDTO>>(result.ToList().Where(f => f.bActivo == true));
        }

        public async Task<List<PRONAT_CatSueloDTO>> Leer_Lista_PRONAT_CatSuelo()
        {
            var result = await _sueloRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatSueloDTO>>(result.ToList().Where(f => f.bActivo == true));
        }

        public async Task<List<PRONAT_CatSubSueloDTO>> Leer_Lista_PRONAT_CatSubSuelo()
        {
            var result = await _subSueloRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatSubSueloDTO>>(result.ToList().Where(f => f.bActivo == true));
        }

        public async Task<List<PRONAT_CatJornalDTO>> Leer_Lista_PRONAT_CatJornal()
        {
            var result = await _jornalRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatJornalDTO>>(result.ToList().Where(f => f.bActivo == true));
        }
        public async Task<List<PRONAT_CatClimaDTO>> Leer_Lista_PRONAT_CatClima()
        {
            var result = await _climaRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatClimaDTO>>(result.ToList().Where(f => f.bActivo == true));
        }

        public async Task<List<PRONAT_CatSistemaProductivoDTO>> Leer_Lista_PRONAT_CatSistemaProductivo()
        {
            var result = await _sistemaProductivoRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatSistemaProductivoDTO>>(result.ToList().Where(f => f.bActivo == true));
        }
        public async Task<List<PRONAT_CatSemillaDTO>> Leer_Lista_PRONAT_CatSemilla()
        {
            var result = await _semillaRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatSemillaDTO>>(result.ToList().Where(f => f.bActivo == true));
        }




        public async Task<bool> PRONAT_Editar_CatTextura(PRONAT_CatTexturaDTO item)
        {
            var entity = await _texturaRepo.Obtener(c => c.iIdTextura == item.iIdTextura);
            if (entity == null) return false;

            entity.cDescTextura = item.cDescTextura;
            entity.bActivo = (bool)item.bActivo;

            await _texturaRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatPendiente(PRONAT_CatPendienteDTO item)
        {
            var entity = await _pendienteRepo.Obtener(c => c.iIdPendiente == item.iIdPendiente);
            if (entity == null) return false;

            entity.cDescPendiente = item.cDescPendiente;
            entity.bActivo = (bool)item.bActivo;

            await _pendienteRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatPh(PRONAT_CatPhDTO item)
        {
            var entity = await _phRepo.Obtener(c => c.iIdPh == item.iIdPh);
            if (entity == null) return false;

            entity.cDescPh = item.cDescPh;
            entity.bActivo = (bool)item.bActivo;

            await _phRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatCe(PRONAT_CatCeDTO item)
        {
            var entity = await _ceRepo.Obtener(c => c.iIdCe == item.iIdCe);
            if (entity == null) return false;

            entity.cDescCe = item.cDescCe;
            entity.bActivo = (bool)item.bActivo;

            await _ceRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatOrp(PRONAT_CatOrpDTO item)
        {
            var entity = await _orpRepo.Obtener(c => c.iIdOrp == item.iIdOrp);
            if (entity == null) return false;

            entity.cDescOrp = item.cDescOrp;
            entity.bActivo = (bool)item.bActivo;

            await _orpRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatMateriaOrganica(PRONAT_CatMateriaOrganicaDTO item)
        {
            var entity = await _materiaOrganicaRepo.Obtener(c => c.iIdMateriaOrganica == item.iIdMateriaOrganica);
            if (entity == null) return false;

            entity.cDescMateriaOrganica = item.cDescMateriaOrganica;
            entity.bActivo = (bool)item.bActivo;

            await _materiaOrganicaRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatSuelo(PRONAT_CatSueloDTO item)
        {
            var entity = await _sueloRepo.Obtener(c => c.iIdSuelo == item.iIdSuelo);
            if (entity == null) return false;

            entity.cDescSuelo = item.cDescSuelo;
            entity.bActivo = (bool)item.bActivo;

            await _sueloRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatSubSuelo(PRONAT_CatSubSueloDTO item)
        {
            var entity = await _subSueloRepo.Obtener(c => c.iIdSubSuelo == item.iIdSubSuelo);
            if (entity == null) return false;

            entity.cDescSubSuelo = item.cDescSubSuelo;
            entity.iIdSuelo = item.iIdSuelo;
            entity.bActivo = (bool)item.bActivo;

            await _subSueloRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatJornal(PRONAT_CatJornalDTO item)
        {
            var entity = await _jornalRepo.Obtener(c => c.iIdJornal == item.iIdJornal);
            if (entity == null) return false;

            entity.cDescJornal = item.cDescJornal;
            entity.bActivo = (bool)item.bActivo;

            await _jornalRepo.Editar(entity);
            return true;
        }
        public async Task<bool> PRONAT_Editar_CatClima(PRONAT_CatClimaDTO item)
        {
            var entity = await _climaRepo.Obtener(c => c.iIdClima == item.iIdClima);
            if (entity == null) return false;

            entity.cDescClima = item.cDescClima;
            entity.bActivo = (bool)item.bActivo;

            await _climaRepo.Editar(entity);
            return true;
        }
        public async Task<bool> PRONAT_Editar_CatSistemaProductivo(PRONAT_CatSistemaProductivoDTO item)
        {
            var entity = await _sistemaProductivoRepo.Obtener(c => c.iIdSistProd == item.iIdSistProd);
            if (entity == null) return false;

            entity.cDescSistProd = item.cDescSistProd;
            entity.bActivo = (bool)item.bActivo;

            await _sistemaProductivoRepo.Editar(entity);
            return true;
        }




        public async Task<bool> PRONAT_Registro_CatTextura(PRONAT_CatTexturaDTO item)
        {
            var exists = await _texturaRepo.Consultar(e =>
                e.cDescTextura.Equals(item.cDescTextura, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"La textura '{item.cDescTextura}' ya existe");

            var entity = _mapper.Map<PRONAT_CatTextura>(item);
            await _texturaRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatPendiente(PRONAT_CatPendienteDTO item)
        {
            var exists = await _pendienteRepo.Consultar(e =>
                e.cDescPendiente.Equals(item.cDescPendiente, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"La pendiente '{item.cDescPendiente}' ya existe");

            var entity = _mapper.Map<PRONAT_CatPendiente>(item);
            await _pendienteRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatPh(PRONAT_CatPhDTO item)
        {
            var exists = await _phRepo.Consultar(e =>
                e.cDescPh.Equals(item.cDescPh, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"El pH '{item.cDescPh}' ya existe");

            var entity = _mapper.Map<PRONAT_CatPh>(item);
            await _phRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatCe(PRONAT_CatCeDTO item)
        {
            var exists = await _ceRepo.Consultar(e =>
                e.cDescCe.Equals(item.cDescCe, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"El CE '{item.cDescCe}' ya existe");

            var entity = _mapper.Map<PRONAT_CatCe>(item);
            await _ceRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatOrp(PRONAT_CatOrpDTO item)
        {
            var exists = await _orpRepo.Consultar(e =>
                e.cDescOrp.Equals(item.cDescOrp, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"El ORP '{item.cDescOrp}' ya existe");

            var entity = _mapper.Map<PRONAT_CatOrp>(item);
            await _orpRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatMateriaOrganica(PRONAT_CatMateriaOrganicaDTO item)
        {
            var exists = await _materiaOrganicaRepo.Consultar(e =>
                e.cDescMateriaOrganica.Equals(item.cDescMateriaOrganica, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"La materia orgánica '{item.cDescMateriaOrganica}' ya existe");

            var entity = _mapper.Map<PRONAT_CatMateriaOrganica>(item);
            await _materiaOrganicaRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatSuelo(PRONAT_CatSueloDTO item)
        {
            var exists = await _sueloRepo.Consultar(e =>
                e.cDescSuelo.Equals(item.cDescSuelo, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"El suelo '{item.cDescSuelo}' ya existe");

            var entity = _mapper.Map<PRONAT_CatSuelo>(item);
            await _sueloRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatSubSuelo(PRONAT_CatSubSueloDTO item)
        {
            var exists = await _subSueloRepo.Consultar(e =>
                e.cDescSubSuelo.Equals(item.cDescSubSuelo, StringComparison.OrdinalIgnoreCase) &&
                e.iIdSuelo == item.iIdSuelo);

            if (exists.Any())
                throw new InvalidOperationException($"El subsuelo '{item.cDescSubSuelo}' ya existe para este suelo");

            var entity = _mapper.Map<PRONAT_CatSubSuelo>(item);
            await _subSueloRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatJornal(PRONAT_CatJornalDTO item)
        {
            var exists = await _jornalRepo.Consultar(e =>
                e.cDescJornal.Equals(item.cDescJornal, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"El jornal '{item.cDescJornal}' ya existe");

            var entity = _mapper.Map<PRONAT_CatJornal>(item);
            await _jornalRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatClima(PRONAT_CatClimaDTO item)
        {
            var exists = await _climaRepo.Consultar(e =>
                e.cDescClima.Equals(item.cDescClima, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"El clima '{item.cDescClima}' ya existe");

            var entity = _mapper.Map<PRONAT_CatClima>(item);
            await _climaRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatSistemaProductivo(PRONAT_CatSistemaProductivoDTO item)
        {
            var exists = await _sistemaProductivoRepo.Consultar(e =>
                e.cDescSistProd.Equals(item.cDescSistProd, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"El sistema productivo '{item.cDescSistProd}' ya existe");

            var entity = _mapper.Map<PRONAT_CatSistemaProductivo>(item);
            await _sistemaProductivoRepo.Crear(entity);
            return true;
        }



        public async Task<List<PRONAT_CatTipoComercializacionDTO>?> Leer_Lista_PRONAT_CatTipoComercializacion()
        {
            var result = await _tipoComercializacionRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatTipoComercializacionDTO>>(result);
        }

        // Métodos DELETE para los nuevos catálogos
        public async Task<bool> PRONAT_Eliminar_CatRegimenAgrario(int id)
        {
            var entity = await _iPRONAT_CatRegimenAgrario.Obtener(e => e.iCveRegimenAgrario == id);
            if (entity == null)
                throw new InvalidOperationException("El régimen agrario no existe");

            await _iPRONAT_CatRegimenAgrario.Eliminar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Eliminar_CatGrupoIndigena(int id)
        {
            var entity = await _iPRONAT_CatGrupoIndigena.Obtener(e => e.iCveGrupoIndigena == id);
            if (entity == null)
                throw new InvalidOperationException("El grupo indígena no existe");

            await _iPRONAT_CatGrupoIndigena.Eliminar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Eliminar_CatLenguaIndigena(int id)
        {
            var entity = await _iPRONAT_CatLenguaIndigena.Obtener(e => e.iCveLenguaIndigena == id);
            if (entity == null)
                throw new InvalidOperationException("La lengua indígena no existe");

            await _iPRONAT_CatLenguaIndigena.Eliminar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Eliminar_CatTipoComercializacion(int id)
        {
            var entity = await _tipoComercializacionRepo.Obtener(e => e.iCveTipoComercializacion == id);
            if (entity == null)
                throw new InvalidOperationException("El tipo de comercialización no existe");

            await _tipoComercializacionRepo.Eliminar(entity);
            return true;
        }
    }
}