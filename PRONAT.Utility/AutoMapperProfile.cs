using AutoMapper;
using PRONAT.DTO;
using PRONAT.DTO.Instrumentos;
using PRONAT.Model;

namespace PRONAT.Utility
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {

            
                CreateMap<PRONAT_Productor_Programas, PRONAT_Productor_ProgramasDTO>().ReverseMap();
            CreateMap<CatEntidadFederativa, CatEntidadFederativaDTO>().ReverseMap();
            CreateMap<CatMunicipio, CatMunicipioDTO>().ReverseMap();
            CreateMap<MIG_CatEstatusPage, MIG_CatEstatusPageDTO>().ReverseMap();
            CreateMap<MIG_CatEstatusRol, MIG_CatEstatusRolDTO>().ReverseMap();
            CreateMap<MIG_CatEstatusUsuarios, MIG_CatEstatusUsuariosDTO>().ReverseMap();
            CreateMap<MIG_CatHerramienta, MIG_CatHerramientaDTO>().ReverseMap();
            CreateMap<MIG_CatPagina, MIG_CatPaginaDTO>().ReverseMap();
            CreateMap<MIG_CatRol, MIG_CatRolDTO>().ReverseMap();
            CreateMap<MIG_EstatusPage, MIG_EstatusPageDTO>().ReverseMap();
            CreateMap<MIG_RolOperacion, MIG_RolOperacionDTO>().ReverseMap();
            CreateMap<MIG_Usuarios, MIG_UsuariosDTO>().ReverseMap();
            CreateMap<MIG_UsuariosAcceso, MIG_UsuariosAccesoDTO>().ReverseMap();

            CreateMap<MIG_UsuariosAccesoDTO, MIG_UsuariosLoginDTO>().ReverseMap();
            CreateMap<MIG_UsuariosAccesoDTO, V_UsuarioRolDetalle>().ReverseMap();
            CreateMap<MIG_UsuariosAcceso, MIG_UsuariosAccesoDTO>().ReverseMap();
            CreateMap<MIG_Usuarios, MIG_UsuariosLoginDTO>().ReverseMap();
            CreateMap<V_UsuarioRolDetalle, MIG_UsuariosAccesoDTO>().ReverseMap();
            CreateMap<V_UsuarioRolDetalle, V_UsuarioRolDetalleDTO>().ReverseMap();
            CreateMap<V_UsuarioRolDetalle, MIG_UsuariosLoginDTO>().ReverseMap();
            CreateMap<V_MIG_RolPaginaPermisos, V_MIG_RolPaginaPermisosDTO>().ReverseMap();



            CreateMap<PRONAT_CatCargoTecnico, PRONAT_CatCargoTecnicoDTO>().ReverseMap();
            CreateMap<PRONAT_CatCategoriaCultivo, PRONAT_CatCategoriaCultivoDTO>().ReverseMap();
            CreateMap<PRONAT_CatCicloAsignacion, PRONAT_CatCicloAsignacionDTO>().ReverseMap();
            CreateMap<PRONAT_CatCicloProductivo, PRONAT_CatCicloProductivoDTO>().ReverseMap();
            CreateMap<PRONAT_CatCultivoSistema, PRONAT_CatCultivoSistemaDTO>().ReverseMap();
            CreateMap<PRONAT_CatEstatusOperacion, PRONAT_CatEstatusOperacionDTO>().ReverseMap();
            CreateMap<PRONAT_CatProgramaPertenencia, PRONAT_CatProgramaPertenenciaDTO>().ReverseMap();
            CreateMap<PRONAT_CatRegimenHidrico, PRONAT_CatRegimenHidricoDTO>().ReverseMap();
            CreateMap<PRONAT_CatRegion, PRONAT_CatRegionDTO>().ReverseMap();
            CreateMap<PRONAT_CatRegionEntidad, PRONAT_CatRegionEntidadDTO>().ReverseMap();

            CreateMap<PRONAT_CatTipoComercializacion, PRONAT_CatTipoComercializacionDTO>().ReverseMap();
            
            CreateMap<PRONAT_ECA, PRONAT_ECADTO>().ReverseMap();
            CreateMap<PRONAT_ECA_PRODUCTOR, PRONAT_ECA_PRODUCTORDTO>().ReverseMap();
            CreateMap<PRONAT_Predio, PRONAT_PredioDTO>().ReverseMap();
            CreateMap<PRONAT_Productor, PRONAT_ProductorDTO>().ReverseMap();
            CreateMap<PRONAT_Productor_Predio, PRONAT_Productor_PredioDTO>().ReverseMap();
            CreateMap<PRONAT_Productor_Transicion, PRONAT_Productor_TransicionDTO>().ReverseMap();
            CreateMap<PRONAT_ProductorAsignacion, PRONAT_ProductorAsignacionDTO>().ReverseMap();
            CreateMap<PRONAT_Tecnico, PRONAT_TecnicoDTO>().ReverseMap();
            CreateMap<PRONAT_Tecnico_ECA, PRONAT_Tecnico_ECADTO>().ReverseMap();
            CreateMap<PRONAT_Tecnico_Productor, PRONAT_Tecnico_ProductorDTO>().ReverseMap();

            CreateMap<V_DatosTecnico, V_DatosTecnicoDTO>().ReverseMap();
            CreateMap<V_DatosProductor, V_DatosProductorDTO>().ReverseMap();
            CreateMap<Cat_PerfilAcademico, Cat_PerfilAcademicoDTO>().ReverseMap();

            CreateMap<PRONAT_Productor_Verificacion, PRONAT_Productor_VerificacionDTO>().ReverseMap();

            CreateMap<object, PRONAT_Tecnico_DASH_OverviewDTO>(); // Mapeo genérico

            CreateMap<PRONAT_CatLenguaIndigena, PRONAT_CatLenguaIndigenaDTO>().ReverseMap();
            CreateMap<PRONAT_CatGrupoIndigena, PRONAT_CatGrupoIndigenaDTO>().ReverseMap();

            CreateMap<PRONAT_CatRegimenAgrario, PRONAT_CatRegimenAgrarioDTO>().ReverseMap();
            CreateMap<V_DatosECA, V_DatosECADTO>().ReverseMap();
            CreateMap<MIG_Usuarios, CambioPasswordDTO>().ReverseMap();


            CreateMap<PRONAT_GastosEtapaMaiz, PRONAT_GastosEtapaMaizDTO>().ReverseMap();
            CreateMap<PRONAT_LaboresMaiz, PRONAT_LaboresMaizDTO>().ReverseMap();
            CreateMap<PRONAT_CatTextura, PRONAT_CatTexturaDTO>().ReverseMap();
            CreateMap<PRONAT_CatSuelo, PRONAT_CatSueloDTO>().ReverseMap();
            CreateMap<PRONAT_CatSubSuelo, PRONAT_CatSubSueloDTO>().ReverseMap();
            CreateMap<PRONAT_CatPh, PRONAT_CatPhDTO>().ReverseMap();
            CreateMap<PRONAT_CatPendiente, PRONAT_CatPendienteDTO>().ReverseMap();
            CreateMap<PRONAT_CatOrp, PRONAT_CatOrpDTO>().ReverseMap();
            CreateMap<PRONAT_CatMateriaOrganica, PRONAT_CatMateriaOrganicaDTO>().ReverseMap();
            CreateMap<PRONAT_CatJornal, PRONAT_CatJornalDTO>().ReverseMap();
            CreateMap<PRONAT_CatCe, PRONAT_CatCeDTO>().ReverseMap();
            CreateMap<PRONAT_CatClima, PRONAT_CatClimaDTO>().ReverseMap();
            CreateMap<PRONAT_CatSistemaProductivo, PRONAT_CatSistemaProductivoDTO>().ReverseMap();
            CreateMap<PRONAT_CatSemilla, PRONAT_CatSemillaDTO>().ReverseMap();
            CreateMap<PRONAT_CatEtapa, PRONAT_CatEtapaDTO>().ReverseMap();
            CreateMap<PRONAT_CatPractica, PRONAT_CatPracticaDTO>().ReverseMap();
            CreateMap<PRONAT_CatTipoManejo, PRONAT_CatTipoManejoDTO>().ReverseMap();
            CreateMap<PRONAT_CatInsumo, PRONAT_CatInsumoDTO>().ReverseMap();
            CreateMap<PRONAT_CatCicloAgricola, PRONAT_CatCicloAgricolaDTO>().ReverseMap();
            CreateMap<PRONAT_CatColorSemilla, PRONAT_CatColorSemillaDTO>().ReverseMap();
            CreateMap<PRONAT_CatRegimenHidricoInst, PRONAT_CatRegimenHidricoInstDTO>().ReverseMap();
            CreateMap<PRONAT_CatRazaCultivo, PRONAT_CatRazaCultivoDTO>().ReverseMap();
            CreateMap<PRONAT_CatTipoSiniestro, PRONAT_CatTipoSiniestroDTO>().ReverseMap();
            CreateMap<PRONAT_CatPorcentajeSiniestro, PRONAT_CatPorcentajeSiniestroDTO>().ReverseMap();
            CreateMap<PRONAT_CatDestinoProduccion, PRONAT_CatDestinoProduccionDTO>().ReverseMap();
            CreateMap<PRONAT_CatUnidad, PRONAT_CatUnidadDTO>().ReverseMap();
            CreateMap<PRONAT_CatMeses, PRONAT_CatMesesDTO>().ReverseMap();
            CreateMap<PRONAT_EtapaPractica, PRONAT_EtapaPracticaDTO>().ReverseMap();
            CreateMap<PRONAT_EtapaPractica, PRONAT_EtapaPracticaDTO>().
                ForMember(dest => dest.Etapa, opt => opt.MapFrom(src => src.iIdEtapaNavigation)).
                ForMember(dest => dest.Insumo, opt => opt.MapFrom(src => src.iIdInsumoNavigation)).
                ForMember(dest => dest.Mes, opt => opt.MapFrom(src => src.iIdMesNavigation)).
                ForMember(dest => dest.Practica, opt => opt.MapFrom(src => src.iIdPracticaNavigation)).
                ForMember(dest => dest.TipoManejo, opt => opt.MapFrom(src => src.iIdTipoManejoNavigation)).
                ForMember(dest => dest.Unidad, opt => opt.MapFrom(src => src.iIdUnidadNavigation));
            CreateMap<PRONAT_InstrumentoMaiz, PRONAT_InstrumentoMaizDTO>().ReverseMap();
            CreateMap<PRONAT_InstrumentoMaizTiposSiniestro, PRONAT_InstrumentoMaizTiposSiniestroDTO>().ReverseMap();
            CreateMap<PRONAT_CatLimiteRendimientoEntidad, PRONAT_CatLimiteRendimientoEntidadDTO>().ReverseMap();
            CreateMap<PRONAT_InstrumentoMaizDTO, PRONAT_InstrumentoMaizBaseDTO>().ReverseMap();

            CreateMap<PRONAT_CatCampanasZoosanitarias, PRONAT_CatCampanasZoosanitariasDTO>().ReverseMap();
            CreateMap<PRONAT_CatCanalComercializacion, PRONAT_CatCanalComercializacionDTO>().ReverseMap();
            CreateMap<PRONAT_CatMetodoReproduccion, PRONAT_CatMetodoReproduccionDTO>().ReverseMap();
            CreateMap<PRONAT_CatPracticasLeche, PRONAT_CatPracticasLecheDTO>().ReverseMap();
            CreateMap<PRONAT_CatRazasHato, PRONAT_CatRazasHatoDTO>().ReverseMap();
            CreateMap<PRONAT_CatRegimenAgrarioLeche, PRONAT_CatRegimenAgrarioLecheDTO>().ReverseMap();
            CreateMap<PRONAT_CatRegimenPropiedad, PRONAT_CatRegimenPropiedadDTO>().ReverseMap();
            CreateMap<PRONAT_CatSistemaAlimentacion, PRONAT_CatSistemaAlimentacionDTO>().ReverseMap();
            CreateMap<PRONAT_CatTipoLeche, PRONAT_CatTipoLecheDTO>().ReverseMap();
            CreateMap<PRONAT_CatTipoOrdena, PRONAT_CatTipoOrdenaDTO>().ReverseMap();
            CreateMap<PRONAT_InstrumentoLeche, PRONAT_InstrumentoLecheDTO>().ReverseMap();            
            CreateMap<PRONAT_InstrumentoLechePracticas, PRONAT_InstrumentoLechePracticasDTO>().ReverseMap();

            CreateMap<PRONAT_INSTLECHE_CatAccesoCentroAcopio, PRONAT_INSTLECHE_CatAccesoCentroAcopioDTO>().ReverseMap();
            CreateMap<PRONAT_INSTLECHE_CatCapacitacionArea, PRONAT_INSTLECHE_CatCapacitacionAreaDTO>().ReverseMap();
            CreateMap<PRONAT_INSTLECHE_CatCicloProduccion, PRONAT_INSTLECHE_CatCicloProduccionDTO>().ReverseMap();
            CreateMap<PRONAT_INSTLECHE_CatContenedorLeche, PRONAT_INSTLECHE_CatContenedorLecheDTO>().ReverseMap();
            CreateMap<PRONAT_INSTLECHE_CatDanioEventosClimaticos, PRONAT_INSTLECHE_CatDanioEventosClimaticosDTO>().ReverseMap();
            CreateMap<PRONAT_INSTLECHE_CatInfraestructuraExistente, PRONAT_INSTLECHE_CatInfraestructuraExistenteDTO>().ReverseMap();
            CreateMap<PRONAT_INSTLECHE_CatInstitucionFinanciamiento, PRONAT_INSTLECHE_CatInstitucionFinanciamientoDTO>().ReverseMap();
            CreateMap<PRONAT_INSTLECHE_CatMaquinariaEquipoPecuario, PRONAT_INSTLECHE_CatMaquinariaEquipoPecuarioDTO>().ReverseMap();
            CreateMap<PRONAT_INSTLECHE_CatMedioTransporteLeche, PRONAT_INSTLECHE_CatMedioTransporteLecheDTO>().ReverseMap();
            CreateMap<PRONAT_INSTLECHE_CatNecesidadEquipo, PRONAT_INSTLECHE_CatNecesidadEquipoDTO>().ReverseMap();
            CreateMap<PRONAT_INSTLECHE_CatNecesidadInfraestructura, PRONAT_INSTLECHE_CatNecesidadInfraestructuraDTO>().ReverseMap();
            CreateMap<PRONAT_INSTLECHE_CatPeriodoPlagas, PRONAT_INSTLECHE_CatPeriodoPlagasDTO>().ReverseMap();
            CreateMap<PRONAT_INSTLECHE_CatServicioCrediticio, PRONAT_INSTLECHE_CatServicioCrediticioDTO>().ReverseMap();
            CreateMap<PRONAT_INSTLECHE_CatServicioUPP, PRONAT_INSTLECHE_CatServicioUPPDTO>().ReverseMap();
            CreateMap<PRONAT_INSTLECHE_CatSistemaRiego, PRONAT_INSTLECHE_CatSistemaRiegoDTO>().ReverseMap();
            CreateMap<PRONAT_INSTLECHE_CatTipoApoyo, PRONAT_INSTLECHE_CatTipoApoyoDTO>().ReverseMap();

            CreateMap<PRONAT_CatActividadExtra, PRONAT_CatActividadExtraDTO>().ReverseMap();
            CreateMap<PRONAT_CatAsociacion, PRONAT_CatAsociacionDTO>().ReverseMap();
            CreateMap<PRONAT_CatBioinsumos, PRONAT_CatBioinsumosDTO>().ReverseMap();
            CreateMap<PRONAT_CatCausaDesecho, PRONAT_CatCausaDesechoDTO>().ReverseMap();
            CreateMap<PRONAT_CatDiagnosticoMastitis, PRONAT_CatDiagnosticoMastitisDTO>().ReverseMap();
            CreateMap<PRONAT_CatEnfermedadTrastorno, PRONAT_CatEnfermedadTrastornoDTO>().ReverseMap();
            CreateMap<PRONAT_CatFuenteAguaAgr, PRONAT_CatFuenteAguaAgrDTO>().ReverseMap();
            CreateMap<PRONAT_CatFuenteAguaGan, PRONAT_CatFuenteAguaGanDTO>().ReverseMap();
            CreateMap<PRONAT_CatGenero, PRONAT_CatGeneroDTO>().ReverseMap();
            CreateMap<PRONAT_CatIdentificacionAnimales, PRONAT_CatIdentificacionAnimalesDTO>().ReverseMap();
            CreateMap<PRONAT_CatInfraestructura, PRONAT_CatInfraestructuraDTO>().ReverseMap();
            CreateMap<PRONAT_CatPracticaOrdena, PRONAT_CatPracticaOrdenaDTO>().ReverseMap();
            CreateMap<PRONAT_CatProducto, PRONAT_CatProductoDTO>().ReverseMap();
            CreateMap<PRONAT_CatQuienInsemina, PRONAT_CatQuienInseminaDTO>().ReverseMap();
            CreateMap<PRONAT_CatRealizaEmpadre, PRONAT_CatRealizaEmpadreDTO>().ReverseMap();
            CreateMap<PRONAT_CatSistemaPastoreo, PRONAT_CatSistemaPastoreoDTO>().ReverseMap();
            CreateMap<PRONAT_CatTenenciaTanque, PRONAT_CatTenenciaTanqueDTO>().ReverseMap();
            CreateMap<PRONAT_CatTipoOrdenadora, PRONAT_CatTipoOrdenadoraDTO>().ReverseMap();
            CreateMap<PRONAT_CatTipoRegistro, PRONAT_CatTipoRegistroDTO>().ReverseMap();
            CreateMap<PRONAT_CatTipoSuplementacion, PRONAT_CatTipoSuplementacionDTO>().ReverseMap();
            CreateMap<PRONAT_CatOtrosIngresos, PRONAT_CatOtrosIngresosDTO>().ReverseMap();

            CreateMap<PRONAT_InstrumentoLecheCausaDesecho, PRONAT_InstrumentoLecheCausaDesechoDTO>().ReverseMap();
            CreateMap<PRONAT_InstrumentoLecheDiagnosticoMastitis, PRONAT_InstrumentoLecheDiagnosticoMastitisDTO>().ReverseMap();
            CreateMap<PRONAT_InstrumentoLecheEnfermedadTrastorno, PRONAT_InstrumentoLecheEnfermedadTrastornoDTO>().ReverseMap();
            CreateMap<PRONAT_InstrumentoLecheInfraestructura, PRONAT_InstrumentoLecheInfraestructuraDTO>().ReverseMap();
            CreateMap<PRONAT_InstrumentoLecheProducto, PRONAT_InstrumentoLecheProductoDTO>().ReverseMap();
            CreateMap<PRONAT_InstrumentoLecheTipoRegistro, PRONAT_InstrumentoLecheTipoRegistroDTO>().ReverseMap();
            CreateMap<PRONAT_InstrumentoLecheTipoSuplementacion, PRONAT_InstrumentoLecheTipoSuplementacionDTO>().ReverseMap();
            CreateMap<PRONAT_InstrumentoLechePracticaOrdena, PRONAT_InstrumentoLechePracticaOrdenaDTO>().ReverseMap();


            CreateMap<PRONAT_CatArregloSiembra, PRONAT_CatArregloSiembraDTO>().ReverseMap();
            CreateMap<PRONAT_CatCategoriaSemilla, PRONAT_CatCategoriaSemillaDTO>().ReverseMap();
            CreateMap<PRONAT_CatColorSemillaFrijol, PRONAT_CatColorSemillaFrijolDTO>().ReverseMap();
            CreateMap<PRONAT_CatColorVariedadSemilla, PRONAT_CatColorVariedadSemillaDTO>().ReverseMap();
            CreateMap<PRONAT_CatEspecie, PRONAT_CatEspecieDTO>().ReverseMap();
            CreateMap<PRONAT_CatEtapaFrijol, PRONAT_CatEtapaFrijolDTO>().ReverseMap();
            CreateMap<PRONAT_CatHabitoCrecimiento, PRONAT_CatHabitoCrecimientoDTO>().ReverseMap();
            CreateMap<PRONAT_CatInsumoFrijol, PRONAT_CatInsumoFrijolDTO>().ReverseMap();
            CreateMap<PRONAT_CatManejo, PRONAT_CatManejoDTO>().ReverseMap();
            CreateMap<PRONAT_CatPracticaFrijol, PRONAT_CatPracticaFrijolDTO>().ReverseMap();
            CreateMap<PRONAT_CatRegimenHidricoFrijol, PRONAT_CatRegimenHidricoFrijolDTO>().ReverseMap();
            CreateMap<PRONAT_EtapaPracticaFrijol, PRONAT_EtapaPracticaFrijolDTO>().ReverseMap();
            CreateMap<PRONAT_EtapaPracticaFrijol, PRONAT_EtapaPracticaFrijolDTO>().
                ForMember(dest => dest.Etapa, opt => opt.MapFrom(src => src.iIdEtapaNavigation)).
                ForMember(dest => dest.Insumo, opt => opt.MapFrom(src => src.iIdInsumoNavigation)).
                ForMember(dest => dest.Mes, opt => opt.MapFrom(src => src.iIdMesNavigation)).
                ForMember(dest => dest.Practica, opt => opt.MapFrom(src => src.iIdPracticaNavigation)).
                ForMember(dest => dest.TipoManejo, opt => opt.MapFrom(src => src.iIdTipoManejoNavigation)).
                ForMember(dest => dest.Unidad, opt => opt.MapFrom(src => src.iIdUnidadNavigation));
            CreateMap<PRONAT_InstrumentoFrijol, PRONAT_InstrumentoFrijolDTO>().ReverseMap();
            CreateMap<PRONAT_InstrumentoFrijolTiposSiniestro, PRONAT_InstrumentoFrijolTiposSiniestroDTO>().ReverseMap();
            CreateMap<PRONAT_LaboresFrijol, PRONAT_LaboresFrijolDTO>().ReverseMap();
            CreateMap<PRONAT_GastosEtapaFrijol, PRONAT_GastosEtapaFrijolDTO>().ReverseMap();
            CreateMap<PRONAT_INST_MIEL_CatPlaga, PRONAT_INST_MIEL_CatPlagaDTO>().ReverseMap();
            CreateMap<PRONAT_INST_MIEL_CatTratamientosDentroCaja, PRONAT_INST_MIEL_CatTratamientosDentroCajaDTO>().ReverseMap();
            CreateMap<PRONAT_INST_MIEL_CatTratamientosFueraCaja, PRONAT_INST_MIEL_CatTratamientosFueraCajaDTO>().ReverseMap();
            




            CreateMap<PRONAT_INST_MIEL_CatUbicacionMeliponario, PRONAT_INST_MIEL_CatUbicacionMeliponarioDTO>().ReverseMap();
            CreateMap<PRONAT_INST_MIEL_CatTratamientosFuera, PRONAT_INST_MIEL_CatTratamientosFueraDTO>().ReverseMap();
            CreateMap<PRONAT_INST_MIEL_CatTratamientosDentro, PRONAT_INST_MIEL_CatTratamientosDentroDTO>().ReverseMap();
            CreateMap<PRONAT_INST_MIEL_CatTipoSistema, PRONAT_INST_MIEL_CatTipoSistemaDTO>().ReverseMap();
            CreateMap<PRONAT_INST_MIEL_CatTipoMeliponario, PRONAT_INST_MIEL_CatTipoMeliponarioDTO>().ReverseMap();
            CreateMap<PRONAT_INST_MIEL_CatTipoLimite, PRONAT_INST_MIEL_CatTipoLimiteDTO>().ReverseMap();
            CreateMap<PRONAT_INST_MIEL_CatTipoCaja, PRONAT_INST_MIEL_CatTipoCajaDTO>().ReverseMap();
            CreateMap<PRONAT_INST_MIEL_CatServicios, PRONAT_INST_MIEL_CatServiciosDTO>().ReverseMap();
            CreateMap<PRONAT_INST_MIEL_CatRazaApis, PRONAT_INST_MIEL_CatRazaApisDTO>().ReverseMap();
            CreateMap<PRONAT_INST_MIEL_CatProductos, PRONAT_INST_MIEL_CatProductosDTO>().ReverseMap();
            CreateMap<PRONAT_INST_MIEL_CatPrimerColonia, PRONAT_INST_MIEL_CatPrimerColoniaDTO>().ReverseMap();
            CreateMap<PRONAT_INST_MIEL_CatPresenciaAgroquimicos, PRONAT_INST_MIEL_CatPresenciaAgroquimicosDTO>().ReverseMap();
            CreateMap<PRONAT_INST_MIEL_CatMaterialAhumador, PRONAT_INST_MIEL_CatMaterialAhumadorDTO>().ReverseMap();
            CreateMap<PRONAT_INST_MIEL_CatLimites, PRONAT_INST_MIEL_CatLimitesDTO>().ReverseMap();
            CreateMap<PRONAT_INST_MIEL_CatIncrementoColonia, PRONAT_INST_MIEL_CatIncrementoColoniaDTO>().ReverseMap();
            CreateMap<PRONAT_INST_MIEL_CatIncrementoColoniaMeliponina, PRONAT_INST_MIEL_CatIncrementoColoniaMeliponinaDTO>().ReverseMap();
            CreateMap<PRONAT_INST_MIEL_CatEspeciesMeliponinos, PRONAT_INST_MIEL_CatEspeciesMeliponinosDTO>().ReverseMap();
            CreateMap<PRONAT_InstrumentoMiel, PRONAT_InstrumentoMielDTO>().ReverseMap();
            CreateMap<PRONAT_InstrumentoMiel_Apis, PRONAT_InstrumentoMiel_ApisDTO>().ReverseMap();
            CreateMap<PRONAT_InstrumentoMiel_Meliponina, PRONAT_InstrumentoMiel_MeliponinaDTO>().ReverseMap();
            CreateMap<PRONAT_INST_MIEL_CatPracticasAgroecologicas, PRONAT_INST_MIEL_CatPracticasAgroecologicasDTO>().ReverseMap();
            CreateMap<PRONAT_InstrumentoMielServicios, PRONAT_InstrumentoMielServiciosDTO>().ReverseMap();
            CreateMap<PRONAT_InstrumentoMielProductos, PRONAT_InstrumentoMielProductosDTO>().ReverseMap();
            CreateMap<PRONAT_InstrumentoMielApisMaterialAhumador, PRONAT_InstrumentoMielApisMaterialAhumadorDTO>().ReverseMap();
            CreateMap<PRONAT_InstrumentoMielApisPracticasAgroecologicas, PRONAT_InstrumentoMielApisPracticasAgroecologicasDTO>().ReverseMap();
            CreateMap<PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas, PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicasDTO>().ReverseMap();            
            CreateMap<PRONAT_InstrumentoMielMeliponinaEspecie, PRONAT_InstrumentoMielMeliponinaEspecieDTO>().ReverseMap();
            CreateMap<PRONAT_InstrumentoMielMeliponinaEspecie, PRONAT_InstrumentoMielMeliponinaEspecieDTO>().
                ForMember(dest => dest.TipoCaja, opt => opt.MapFrom(src => src.iIdCajaNavigation)).
                ForMember(dest => dest.PrimerColonia, opt => opt.MapFrom(src => src.iIdPrimerColoniaNavigation));

            CreateMap<PRONAT_InstrMielMeliTratDentro, PRONAT_InstrMielMeliTratDentroDTO>().ReverseMap();
            CreateMap<PRONAT_InstrMielMeliTratFuera, PRONAT_InstrMielMeliTratFueraDTO>().ReverseMap();
            CreateMap<PRONAT_InstrMielApisTratFuera, PRONAT_InstrMielApisTratFueraDTO>().ReverseMap();
            CreateMap<PRONAT_InstrMielApisTratDentro, PRONAT_InstrMielApisTratDentroDTO>().ReverseMap();



        }
    }
}