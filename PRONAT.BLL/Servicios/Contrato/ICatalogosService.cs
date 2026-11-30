using Microsoft.AspNetCore.Mvc;
using PRONAT.DTO;
using PRONAT.Model;

namespace PRONAT.BLL.Servicios.Contrato
{
    public interface ICatalogosService
    {
        Task<List<PRONAT_CatActividadExtraDTO>> Leer_Lista_PRONAT_CatActividadExtra();
        Task<List<PRONAT_CatAsociacionDTO>> Leer_Lista_PRONAT_CatAsociacion();
        Task<List<PRONAT_CatBioinsumosDTO>> Leer_Lista_PRONAT_CatBioinsumos();
        Task<List<PRONAT_CatCausaDesechoDTO>> Leer_Lista_PRONAT_CatCausaDesecho();
        Task<List<PRONAT_CatDiagnosticoMastitisDTO>> Leer_Lista_PRONAT_CatDiagnosticoMastitis();
        Task<List<PRONAT_CatEnfermedadTrastornoDTO>> Leer_Lista_PRONAT_CatEnfermedadTrastorno();
        Task<List<PRONAT_CatFuenteAguaAgrDTO>> Leer_Lista_PRONAT_CatFuenteAguaAgr();
        Task<List<PRONAT_CatFuenteAguaGanDTO>> Leer_Lista_PRONAT_CatFuenteAguaGan();
        Task<List<PRONAT_CatGeneroDTO>> Leer_Lista_PRONAT_CatGenero();
        Task<List<PRONAT_CatIdentificacionAnimalesDTO>> Leer_Lista_PRONAT_CatIdentificacionAnimales();
        Task<List<PRONAT_CatInfraestructuraDTO>> Leer_Lista_PRONAT_CatInfraestructura();
        Task<List<PRONAT_CatPracticaOrdenaDTO>> Leer_Lista_PRONAT_CatPracticaOrdena();
        Task<List<PRONAT_CatProductoDTO>> Leer_Lista_PRONAT_CatProducto();
        Task<List<PRONAT_CatQuienInseminaDTO>> Leer_Lista_PRONAT_CatQuienInsemina();
        Task<List<PRONAT_CatRealizaEmpadreDTO>> Leer_Lista_PRONAT_CatRealizaEmpadre();
        Task<List<PRONAT_CatSistemaPastoreoDTO>> Leer_Lista_PRONAT_CatSistemaPastoreo();
        Task<List<PRONAT_CatTenenciaTanqueDTO>> Leer_Lista_PRONAT_CatTenenciaTanque();
        Task<List<PRONAT_CatTipoOrdenadoraDTO>> Leer_Lista_PRONAT_CatTipoOrdenadora();
        Task<List<PRONAT_CatTipoRegistroDTO>> Leer_Lista_PRONAT_CatTipoRegistro();
        Task<List<PRONAT_CatTipoSuplementacionDTO>> Leer_Lista_PRONAT_CatTipoSuplementacion();
        Task<List<PRONAT_CatOtrosIngresosDTO>> Leer_Lista_PRONAT_CatOtrosIngresos();


        Task<List<PRONAT_CatTipoOrdenaDTO>> Leer_Lista_PRONAT_CatTipoOrdena();
        Task<List<PRONAT_CatCargoTecnicoDTO>> Leer_Lista_PRONAT_CatCargoTecnico();

        Task<List<PRONAT_CatCategoriaCultivoDTO>> Leer_Lista_PRONAT_CatCategoriaCultivo();

        Task<List<PRONAT_CatCicloAsignacionDTO>> Leer_Lista_PRONAT_CatCicloAsignacion();

        Task<List<PRONAT_CatCicloProductivoDTO>> Leer_Lista_PRONAT_CatCicloProductivo();

        Task<List<PRONAT_CatCultivoSistemaDTO>> Leer_Lista_PRONAT_CatCultivoSistema([FromRoute] int iCveCategoriaCultivo);

        Task<List<PRONAT_CatCultivoSistemaDTO>?> Leer_Lista_PRONAT_CatCultivoSistemaCompleto();

        Task<List<PRONAT_CatEstatusOperacionDTO>> Leer_Lista_PRONAT_CatEstatusOperacion([FromRoute] string cTipoEstatusOperacion);

        Task<List<PRONAT_CatEstatusOperacionDTO>?> Leer_Lista_PRONAT_CatEstatusOperacionCompleto();

        Task<List<PRONAT_CatGrupoIndigenaDTO>?> Leer_Lista_PRONAT_CatGrupoIndigena();

        Task<List<PRONAT_CatLenguaIndigenaDTO>?> Leer_Lista_PRONAT_CatLenguaIndigena();

        Task<List<PRONAT_CatProgramaPertenenciaDTO>> Leer_Lista_PRONAT_CatProgramaPertenencia();

        Task<List<PRONAT_CatRegimenAgrarioDTO>?> Leer_Lista_PRONAT_CatRegimenAgrario();

        Task<List<PRONAT_CatRegimenHidricoDTO>> Leer_Lista_PRONAT_CatRegimenHidrico();

        Task<List<PRONAT_CatRegionDTO>> Leer_Lista_PRONAT_CatRegion();

        Task<List<PRONAT_CatRegionEntidadDTO>> Leer_Lista_PRONAT_CatRegionEntidad(int iCveEntidadFederativa);
        Task<List<PRONAT_CatSemillaDTO>> Leer_Lista_PRONAT_CatSemilla();

        Task<bool> PRONAT_Editar_CatCargoTecnico(PRONAT_CatCargoTecnicoDTO item);

        Task<bool> PRONAT_Editar_CatCategoriaCultivo(PRONAT_CatCategoriaCultivoDTO item);

        Task<bool> PRONAT_Editar_CatCicloAsignacion(PRONAT_CatCicloAsignacionDTO item);

        Task<bool> PRONAT_Editar_CatCicloProductivo(PRONAT_CatCicloProductivoDTO item);

        Task<bool> PRONAT_Editar_CatCultivoSistema(PRONAT_CatCultivoSistemaDTO item);

        Task<bool> PRONAT_Editar_CatEstatusOperacion(PRONAT_CatEstatusOperacionDTO item);

        Task<bool> PRONAT_Editar_CatGrupoIndigena(PRONAT_CatGrupoIndigenaDTO item);

        Task<bool> PRONAT_Editar_CatLenguaIndigena(PRONAT_CatLenguaIndigenaDTO item);

        Task<bool> PRONAT_Editar_CatProgramaPertenencia(PRONAT_CatProgramaPertenenciaDTO item);

        Task<bool> PRONAT_Editar_CatRegimenAgrario(PRONAT_CatRegimenAgrarioDTO item);

        Task<bool> PRONAT_Editar_CatRegimenHidrico(PRONAT_CatRegimenHidricoDTO item);

        Task<bool> PRONAT_Editar_CatRegion(PRONAT_CatRegionDTO item);

        Task<bool> PRONAT_Editar_CatRegionEntidad(PRONAT_CatRegionEntidadDTO item);

        Task<bool> PRONAT_Registro_CatCargoTecnico(PRONAT_CatCargoTecnicoDTO item);

        Task<bool> PRONAT_Registro_CatCategoriaCultivo(PRONAT_CatCategoriaCultivoDTO item);

        Task<bool> PRONAT_Registro_CatCicloAsignacion(PRONAT_CatCicloAsignacionDTO item);

        Task<bool> PRONAT_Registro_CatCicloProductivo(PRONAT_CatCicloProductivoDTO item);

        Task<bool> PRONAT_Registro_CatCultivoSistema(PRONAT_CatCultivoSistemaDTO item);

        Task<bool> PRONAT_Registro_CatEstatusOperacion(PRONAT_CatEstatusOperacionDTO item);

        Task<bool> PRONAT_Registro_CatGrupoIndigena(PRONAT_CatGrupoIndigenaDTO item);

        Task<bool> PRONAT_Registro_CatLenguaIndigena(PRONAT_CatLenguaIndigenaDTO item);

        Task<bool> PRONAT_Registro_CatProgramaPertenencia(PRONAT_CatProgramaPertenenciaDTO item);

        Task<bool> PRONAT_Registro_CatRegimenAgrario(PRONAT_CatRegimenAgrarioDTO item);

        Task<bool> PRONAT_Registro_CatRegimenHidrico(PRONAT_CatRegimenHidricoDTO item);

        Task<bool> PRONAT_Registro_CatRegion(PRONAT_CatRegionDTO item);

        Task<bool> PRONAT_Registro_CatRegionEntidad(PRONAT_CatRegionEntidadDTO item);


        Task<List<PRONAT_LaboresMaizDTO>> Leer_Lista_PRONAT_LaboresMaiz();
        Task<List<PRONAT_CatTexturaDTO>> Leer_Lista_PRONAT_CatTextura();
        Task<List<PRONAT_CatPendienteDTO>> Leer_Lista_PRONAT_CatPendiente();
        Task<List<PRONAT_CatPhDTO>> Leer_Lista_PRONAT_CatPh();
        Task<List<PRONAT_CatCeDTO>> Leer_Lista_PRONAT_CatCe();
        Task<List<PRONAT_CatOrpDTO>> Leer_Lista_PRONAT_CatOrp();
        Task<List<PRONAT_CatMateriaOrganicaDTO>> Leer_Lista_PRONAT_CatMateriaOrganica();
        Task<List<PRONAT_CatSueloDTO>> Leer_Lista_PRONAT_CatSuelo();
        Task<List<PRONAT_CatSubSueloDTO>> Leer_Lista_PRONAT_CatSubSuelo();
        Task<List<PRONAT_CatJornalDTO>> Leer_Lista_PRONAT_CatJornal();
        Task<List<PRONAT_CatClimaDTO>> Leer_Lista_PRONAT_CatClima();
        Task<List<PRONAT_CatSistemaProductivoDTO>> Leer_Lista_PRONAT_CatSistemaProductivo();

        Task<bool> PRONAT_Editar_CatTextura(PRONAT_CatTexturaDTO item);
        Task<bool> PRONAT_Editar_CatPendiente(PRONAT_CatPendienteDTO item);
        Task<bool> PRONAT_Editar_CatPh(PRONAT_CatPhDTO item);
        Task<bool> PRONAT_Editar_CatCe(PRONAT_CatCeDTO item);
        Task<bool> PRONAT_Editar_CatOrp(PRONAT_CatOrpDTO item);
        Task<bool> PRONAT_Editar_CatMateriaOrganica(PRONAT_CatMateriaOrganicaDTO item);
        Task<bool> PRONAT_Editar_CatSuelo(PRONAT_CatSueloDTO item);
        Task<bool> PRONAT_Editar_CatSubSuelo(PRONAT_CatSubSueloDTO item);
        Task<bool> PRONAT_Editar_CatJornal(PRONAT_CatJornalDTO item);
        Task<bool> PRONAT_Editar_CatClima(PRONAT_CatClimaDTO item);
        Task<bool> PRONAT_Editar_CatSistemaProductivo(PRONAT_CatSistemaProductivoDTO item);

        Task<bool> PRONAT_Registro_CatTextura(PRONAT_CatTexturaDTO item);
        Task<bool> PRONAT_Registro_CatPendiente(PRONAT_CatPendienteDTO item);
        Task<bool> PRONAT_Registro_CatPh(PRONAT_CatPhDTO item);
        Task<bool> PRONAT_Registro_CatCe(PRONAT_CatCeDTO item);
        Task<bool> PRONAT_Registro_CatOrp(PRONAT_CatOrpDTO item);
        Task<bool> PRONAT_Registro_CatMateriaOrganica(PRONAT_CatMateriaOrganicaDTO item);
        Task<bool> PRONAT_Registro_CatSuelo(PRONAT_CatSueloDTO item);
        Task<bool> PRONAT_Registro_CatSubSuelo(PRONAT_CatSubSueloDTO item);
        Task<bool> PRONAT_Registro_CatJornal(PRONAT_CatJornalDTO item);
        Task<bool> PRONAT_Registro_CatClima(PRONAT_CatClimaDTO item);
        Task<bool> PRONAT_Registro_CatSistemaProductivo(PRONAT_CatSistemaProductivoDTO item);
        Task<List<PRONAT_CatTipoComercializacionDTO>?> Leer_Lista_PRONAT_CatTipoComercializacion();
        Task<List<PRONAT_CatEtapaDTO>> Leer_Lista_PRONAT_CatEtapa();
        Task<List<PRONAT_CatPracticaDTO>> Leer_Lista_PRONAT_CatPractica();
        Task<List<PRONAT_CatTipoManejoDTO>> Leer_Lista_PRONAT_CatTipoManejo();
        Task<List<PRONAT_CatInsumoDTO>> Leer_Lista_PRONAT_CatInsumo();
        Task<List<PRONAT_CatCicloAgricolaDTO>> Leer_Lista_PRONAT_CatCicloAgricola();
        Task<List<PRONAT_CatRegimenHidricoInstDTO>> Leer_Lista_PRONAT_CatRegimenHidricoInst();
        Task<List<PRONAT_CatColorSemillaDTO>> Leer_Lista_PRONAT_CatColorSemilla();
        Task<List<PRONAT_CatRazaCultivoDTO>> Leer_Lista_PRONAT_CatRazaCultivo();
        Task<List<PRONAT_CatPorcentajeSiniestroDTO>> Leer_Lista_PRONAT_CatPorcentajeSiniestro();
        Task<List<PRONAT_CatTipoSiniestroDTO>> Leer_Lista_PRONAT_CatTipoSiniestro();
        Task<List<PRONAT_CatDestinoProduccionDTO>> Leer_Lista_PRONAT_CatDestinoProduccion();

        Task<List<PRONAT_CatUnidadDTO>> Leer_Lista_PRONAT_CatPRONAT_CatUnidad();
        Task<List<PRONAT_CatMesesDTO>> Leer_Lista_PRONAT_CatPRONAT_CatMeses();
        Task<List<PRONAT_CatLimiteRendimientoEntidadDTO>> Leer_Lista_PRONAT_CatLimiteRendimientoEntidad();

        Task<List<PRONAT_InstrumentoLechePracticasDTO>> Leer_Lista_PRONAT_InstrumentoLechePracticas();
        Task<List<PRONAT_INSTLECHE_CatAccesoCentroAcopioDTO>> Leer_Lista_PRONAT_INSTLECHE_CatAccesoCentroAcopio();
        Task<List<PRONAT_INSTLECHE_CatCapacitacionAreaDTO>> Leer_Lista_PRONAT_INSTLECHE_CatCapacitacionArea();
        Task<List<PRONAT_INSTLECHE_CatCicloProduccionDTO>> Leer_Lista_PRONAT_INSTLECHE_CatCicloProduccion();
        Task<List<PRONAT_INSTLECHE_CatContenedorLecheDTO>> Leer_Lista_PRONAT_INSTLECHE_CatContenedorLeche();
        Task<List<PRONAT_INSTLECHE_CatDanioEventosClimaticosDTO>> Leer_Lista_PRONAT_INSTLECHE_CatDanioEventosClimaticos();
        Task<List<PRONAT_INSTLECHE_CatInfraestructuraExistenteDTO>> Leer_Lista_PRONAT_INSTLECHE_CatInfraestructuraExistente();
        Task<List<PRONAT_INSTLECHE_CatInstitucionFinanciamientoDTO>> Leer_Lista_PRONAT_INSTLECHE_CatInstitucionFinanciamiento();
        Task<List<PRONAT_INSTLECHE_CatMaquinariaEquipoPecuarioDTO>> Leer_Lista_PRONAT_INSTLECHE_CatMaquinariaEquipoPecuario();
        Task<List<PRONAT_INSTLECHE_CatMedioTransporteLecheDTO>> Leer_Lista_PRONAT_INSTLECHE_CatMedioTransporteLeche();
        Task<List<PRONAT_INSTLECHE_CatNecesidadEquipoDTO>> Leer_Lista_PRONAT_INSTLECHE_CatNecesidadEquipo();
        Task<List<PRONAT_INSTLECHE_CatNecesidadInfraestructuraDTO>> Leer_Lista_PRONAT_INSTLECHE_CatNecesidadInfraestructura();
        Task<List<PRONAT_INSTLECHE_CatPeriodoPlagasDTO>> Leer_Lista_PRONAT_INSTLECHE_CatPeriodoPlagas();
        Task<List<PRONAT_INSTLECHE_CatServicioCrediticioDTO>> Leer_Lista_PRONAT_INSTLECHE_CatServicioCrediticio();
        Task<List<PRONAT_INSTLECHE_CatServicioUPPDTO>> Leer_Lista_PRONAT_INSTLECHE_CatServicioUPP();
        Task<List<PRONAT_INSTLECHE_CatTipoApoyoDTO>> Leer_Lista_PRONAT_INSTLECHE_CatTipoApoyo();
        Task<List<PRONAT_INSTLECHE_CatSistemaRiegoDTO>> Leer_Lista_PRONAT_INSTLECHE_CatSistemaRiego();
        Task<List<PRONAT_CatCampanasZoosanitariasDTO>> Leer_Lista_PRONAT_CatCampanasZoosanitarias();
        Task<List<PRONAT_CatCanalComercializacionDTO>> Leer_Lista_PRONAT_CatCanalComercializacion();
        Task<List<PRONAT_CatMetodoReproduccionDTO>> Leer_Lista_PRONAT_CatMetodoReproduccion();
        Task<List<PRONAT_CatPracticasLecheDTO>> Leer_Lista_PRONAT_CatPracticasLeche();
        Task<List<PRONAT_CatRazasHatoDTO>> Leer_Lista_PRONAT_CatRazasHato();
        Task<List<PRONAT_CatRegimenAgrarioLecheDTO>> Leer_Lista_PRONAT_CatRegimenAgrarioLeche();
        Task<List<PRONAT_CatRegimenPropiedadDTO>> Leer_Lista_PRONAT_CatRegimenPropiedad();
        Task<List<PRONAT_CatSistemaAlimentacionDTO>> Leer_Lista_PRONAT_CatSistemaAlimentacion();
        Task<List<PRONAT_CatTipoLecheDTO>> Leer_Lista_PRONAT_CatTipoLeche();

        Task<List<PRONAT_CatArregloSiembraDTO>> Leer_Lista_PRONAT_CatArregloSiembra();
        Task<List<PRONAT_CatCategoriaSemillaDTO>> Leer_Lista_PRONAT_CatCategoriaSemilla();
        Task<List<PRONAT_CatColorSemillaFrijolDTO>> Leer_Lista_PRONAT_CatColorSemillaFrijol();
        Task<List<PRONAT_CatColorVariedadSemillaDTO>> Leer_Lista_PRONAT_CatColorVariedadSemilla();
        Task<List<PRONAT_CatEspecieDTO>> Leer_Lista_PRONAT_CatEspecie();
        Task<List<PRONAT_CatEtapaFrijolDTO>> Leer_Lista_PRONAT_CatEtapaFrijol();
        Task<List<PRONAT_CatHabitoCrecimientoDTO>> Leer_Lista_PRONAT_CatHabitoCrecimiento();
        Task<List<PRONAT_CatInsumoFrijolDTO>> Leer_Lista_PRONAT_CatInsumoFrijol();
        Task<List<PRONAT_CatManejoDTO>> Leer_Lista_PRONAT_CatManejo();
        Task<List<PRONAT_CatPracticaFrijolDTO>> Leer_Lista_PRONAT_CatPracticaFrijol();
        Task<List<PRONAT_CatRegimenHidricoFrijolDTO>> Leer_Lista_PRONAT_CatRegimenHidricoFrijol();
        Task<List<PRONAT_LaboresFrijolDTO>> Leer_Lista_PRONAT_LaboresFrijol();

        // Métodos DELETE para los nuevos catálogos
        Task<bool> PRONAT_Eliminar_CatRegimenAgrario(int id);
        Task<bool> PRONAT_Eliminar_CatGrupoIndigena(int id);
        Task<bool> PRONAT_Eliminar_CatLenguaIndigena(int id);
        Task<bool> PRONAT_Eliminar_CatTipoComercializacion(int id);

        Task<List<PRONAT_INST_MIEL_CatUbicacionMeliponarioDTO>> Leer_Lista_PRONAT_CatUbicacionMeliponario();
        Task<List<PRONAT_INST_MIEL_CatTipoSistemaDTO>> Leer_Lista_PRONAT_CatTipoSistema();
        Task<List<PRONAT_INST_MIEL_CatServiciosDTO>> Leer_Lista_PRONAT_CatServicios();
        Task<List<PRONAT_INST_MIEL_CatTipoLimiteDTO>> Leer_Lista_PRONAT_CatTipoLimite();
        Task<List<PRONAT_INST_MIEL_CatTratamientosFueraDTO>> Leer_Lista_PRONAT_CatTratamientosFuera();
        Task<List<PRONAT_INST_MIEL_CatTratamientosDentroDTO>> Leer_Lista_PRONAT_CatTratamientosDentro();
        Task<List<PRONAT_INST_MIEL_CatProductosDTO>> Leer_Lista_PRONAT_CatProductos();
        Task<List<PRONAT_INST_MIEL_CatLimitesDTO>> Leer_Lista_PRONAT_CatLimites();
        Task<List<PRONAT_INST_MIEL_CatTipoMeliponarioDTO>> Leer_Lista_PRONAT_CatTipoMeliponario();
        Task<List<PRONAT_INST_MIEL_CatTipoCajaDTO>> Leer_Lista_PRONAT_CatTipoCaja();
        Task<List<PRONAT_INST_MIEL_CatRazaApisDTO>> Leer_Lista_PRONAT_CatRazaApis();
        Task<List<PRONAT_INST_MIEL_CatPrimerColoniaDTO>> Leer_Lista_PRONAT_CatPrimerColonia();
        Task<List<PRONAT_INST_MIEL_CatPresenciaAgroquimicosDTO>> Leer_Lista_PRONAT_CatPresenciaAgroquimicos();
        Task<List<PRONAT_INST_MIEL_CatMaterialAhumadorDTO>> Leer_Lista_PRONAT_CatMaterialAhumador();
        Task<List<PRONAT_INST_MIEL_CatIncrementoColoniaDTO>> Leer_Lista_PRONAT_CatIncrementoColonia();
        Task<List<PRONAT_INST_MIEL_CatIncrementoColoniaMeliponinaDTO>> Leer_Lista_PRONAT_CatIncrementoColoniaMeliponina();
        Task<List<PRONAT_INST_MIEL_CatEspeciesMeliponinosDTO>> Leer_Lista_PRONAT_CatEspeciesMeliponinos();
        Task<List<PRONAT_INST_MIEL_CatPracticasAgroecologicasDTO>> Leer_Lista_PRONAT_CatPracticasAgroecologicas();
        Task<List<PRONAT_INST_MIEL_CatPlagaDTO>> Leer_Lista_PRONAT_CatPlagas();
        Task<List<PRONAT_INST_MIEL_CatTratamientosFueraCajaDTO>> Leer_Lista_PRONAT_CatTratamientosFueraCaja();
        Task<List<PRONAT_INST_MIEL_CatTratamientosDentroCajaDTO>> Leer_Lista_PRONAT_CatTratamientosDentroCaja();



    }
}