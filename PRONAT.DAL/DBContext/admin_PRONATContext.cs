using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

using PRONAT.Model;
namespace PRONAT.DAL.DBContext;

public partial class admin_PRONATContext : DbContext
{
    public admin_PRONATContext()
    {
    }

    public admin_PRONATContext(DbContextOptions<admin_PRONATContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BD_PSP_regiones_> BD_PSP_regiones_ { get; set; }

    public virtual DbSet<CatEntidadFederativa> CatEntidadFederativa { get; set; }

    public virtual DbSet<CatMunicipio> CatMunicipio { get; set; }

    public virtual DbSet<Cat_PerfilAcademico> Cat_PerfilAcademico { get; set; }

    public virtual DbSet<GeoEstados> GeoEstados { get; set; }

    public virtual DbSet<MIG_CatEstatusPage> MIG_CatEstatusPage { get; set; }

    public virtual DbSet<MIG_CatEstatusRol> MIG_CatEstatusRol { get; set; }

    public virtual DbSet<MIG_CatEstatusUsuarios> MIG_CatEstatusUsuarios { get; set; }

    public virtual DbSet<MIG_CatHerramienta> MIG_CatHerramienta { get; set; }

    public virtual DbSet<MIG_CatPagina> MIG_CatPagina { get; set; }

    public virtual DbSet<MIG_CatRol> MIG_CatRol { get; set; }

    public virtual DbSet<MIG_EstatusPage> MIG_EstatusPage { get; set; }

    public virtual DbSet<MIG_RolOperacion> MIG_RolOperacion { get; set; }

    public virtual DbSet<MIG_Usuarios> MIG_Usuarios { get; set; }

    public virtual DbSet<MIG_UsuariosAcceso> MIG_UsuariosAcceso { get; set; }

    public virtual DbSet<MIG_UsuariosDetalle> MIG_UsuariosDetalle { get; set; }

    public virtual DbSet<PRONAT_CatActividadExtra> PRONAT_CatActividadExtra { get; set; }

    public virtual DbSet<PRONAT_CatArregloSiembra> PRONAT_CatArregloSiembra { get; set; }

    public virtual DbSet<PRONAT_CatAsociacion> PRONAT_CatAsociacion { get; set; }

    public virtual DbSet<PRONAT_CatBioinsumos> PRONAT_CatBioinsumos { get; set; }

    public virtual DbSet<PRONAT_CatCampanasZoosanitarias> PRONAT_CatCampanasZoosanitarias { get; set; }

    public virtual DbSet<PRONAT_CatCanalComercializacion> PRONAT_CatCanalComercializacion { get; set; }

    public virtual DbSet<PRONAT_CatCargoTecnico> PRONAT_CatCargoTecnico { get; set; }

    public virtual DbSet<PRONAT_CatCategoriaCultivo> PRONAT_CatCategoriaCultivo { get; set; }

    public virtual DbSet<PRONAT_CatCategoriaSemilla> PRONAT_CatCategoriaSemilla { get; set; }

    public virtual DbSet<PRONAT_CatCausaDesecho> PRONAT_CatCausaDesecho { get; set; }

    public virtual DbSet<PRONAT_CatCe> PRONAT_CatCe { get; set; }

    public virtual DbSet<PRONAT_CatCicloAgricola> PRONAT_CatCicloAgricola { get; set; }

    public virtual DbSet<PRONAT_CatCicloProductivo> PRONAT_CatCicloProductivo { get; set; }

    public virtual DbSet<PRONAT_CatClima> PRONAT_CatClima { get; set; }

    public virtual DbSet<PRONAT_CatColorSemilla> PRONAT_CatColorSemilla { get; set; }

    public virtual DbSet<PRONAT_CatColorSemillaFrijol> PRONAT_CatColorSemillaFrijol { get; set; }

    public virtual DbSet<PRONAT_CatColorVariedadSemilla> PRONAT_CatColorVariedadSemilla { get; set; }

    public virtual DbSet<PRONAT_CatCultivoSistema> PRONAT_CatCultivoSistema { get; set; }

    public virtual DbSet<PRONAT_CatDestinoProduccion> PRONAT_CatDestinoProduccion { get; set; }

    public virtual DbSet<PRONAT_CatDiagnosticoMastitis> PRONAT_CatDiagnosticoMastitis { get; set; }

    public virtual DbSet<PRONAT_CatEnfermedadTrastorno> PRONAT_CatEnfermedadTrastorno { get; set; }

    public virtual DbSet<PRONAT_CatEspecie> PRONAT_CatEspecie { get; set; }

    public virtual DbSet<PRONAT_CatEstatusOperacion> PRONAT_CatEstatusOperacion { get; set; }

    public virtual DbSet<PRONAT_CatEtapa> PRONAT_CatEtapa { get; set; }

    public virtual DbSet<PRONAT_CatEtapaFrijol> PRONAT_CatEtapaFrijol { get; set; }

    public virtual DbSet<PRONAT_CatFuenteAguaAgr> PRONAT_CatFuenteAguaAgr { get; set; }

    public virtual DbSet<PRONAT_CatFuenteAguaGan> PRONAT_CatFuenteAguaGan { get; set; }

    public virtual DbSet<PRONAT_CatGenero> PRONAT_CatGenero { get; set; }

    public virtual DbSet<PRONAT_CatGrupoIndigena> PRONAT_CatGrupoIndigena { get; set; }

    public virtual DbSet<PRONAT_CatHabitoCrecimiento> PRONAT_CatHabitoCrecimiento { get; set; }

    public virtual DbSet<PRONAT_CatIdentificacionAnimales> PRONAT_CatIdentificacionAnimales { get; set; }

    public virtual DbSet<PRONAT_CatInfraestructura> PRONAT_CatInfraestructura { get; set; }

    public virtual DbSet<PRONAT_CatInsumo> PRONAT_CatInsumo { get; set; }

    public virtual DbSet<PRONAT_CatInsumoFrijol> PRONAT_CatInsumoFrijol { get; set; }

    public virtual DbSet<PRONAT_CatJornal> PRONAT_CatJornal { get; set; }

    public virtual DbSet<PRONAT_CatLenguaIndigena> PRONAT_CatLenguaIndigena { get; set; }

    public virtual DbSet<PRONAT_CatLimiteRendimientoEntidad> PRONAT_CatLimiteRendimientoEntidad { get; set; }

    public virtual DbSet<PRONAT_CatManejo> PRONAT_CatManejo { get; set; }

    public virtual DbSet<PRONAT_CatMateriaOrganica> PRONAT_CatMateriaOrganica { get; set; }

    public virtual DbSet<PRONAT_CatMeses> PRONAT_CatMeses { get; set; }

    public virtual DbSet<PRONAT_CatMetodoReproduccion> PRONAT_CatMetodoReproduccion { get; set; }

    public virtual DbSet<PRONAT_CatOrp> PRONAT_CatOrp { get; set; }

    public virtual DbSet<PRONAT_CatOtrosIngresos> PRONAT_CatOtrosIngresos { get; set; }

    public virtual DbSet<PRONAT_CatPendiente> PRONAT_CatPendiente { get; set; }

    public virtual DbSet<PRONAT_CatPh> PRONAT_CatPh { get; set; }

    public virtual DbSet<PRONAT_CatPorcentajeSiniestro> PRONAT_CatPorcentajeSiniestro { get; set; }

    public virtual DbSet<PRONAT_CatPractica> PRONAT_CatPractica { get; set; }

    public virtual DbSet<PRONAT_CatPracticaFrijol> PRONAT_CatPracticaFrijol { get; set; }

    public virtual DbSet<PRONAT_CatPracticaOrdena> PRONAT_CatPracticaOrdena { get; set; }

    public virtual DbSet<PRONAT_CatPracticasLeche> PRONAT_CatPracticasLeche { get; set; }

    public virtual DbSet<PRONAT_CatProducto> PRONAT_CatProducto { get; set; }

    public virtual DbSet<PRONAT_CatProductoSubTipo> PRONAT_CatProductoSubTipo { get; set; }

    public virtual DbSet<PRONAT_CatProgramaPertenencia> PRONAT_CatProgramaPertenencia { get; set; }

    public virtual DbSet<PRONAT_CatQuienInsemina> PRONAT_CatQuienInsemina { get; set; }

    public virtual DbSet<PRONAT_CatRazaCultivo> PRONAT_CatRazaCultivo { get; set; }

    public virtual DbSet<PRONAT_CatRazasHato> PRONAT_CatRazasHato { get; set; }

    public virtual DbSet<PRONAT_CatRealizaEmpadre> PRONAT_CatRealizaEmpadre { get; set; }

    public virtual DbSet<PRONAT_CatRegimenAgrario> PRONAT_CatRegimenAgrario { get; set; }

    public virtual DbSet<PRONAT_CatRegimenAgrarioLeche> PRONAT_CatRegimenAgrarioLeche { get; set; }

    public virtual DbSet<PRONAT_CatRegimenHidrico> PRONAT_CatRegimenHidrico { get; set; }

    public virtual DbSet<PRONAT_CatRegimenHidricoFrijol> PRONAT_CatRegimenHidricoFrijol { get; set; }

    public virtual DbSet<PRONAT_CatRegimenHidricoInst> PRONAT_CatRegimenHidricoInst { get; set; }

    public virtual DbSet<PRONAT_CatRegimenPropiedad> PRONAT_CatRegimenPropiedad { get; set; }

    public virtual DbSet<PRONAT_CatRegion> PRONAT_CatRegion { get; set; }

    public virtual DbSet<PRONAT_CatRegionEntidad> PRONAT_CatRegionEntidad { get; set; }

    public virtual DbSet<PRONAT_CatSemilla> PRONAT_CatSemilla { get; set; }

    public virtual DbSet<PRONAT_CatSistemaAlimentacion> PRONAT_CatSistemaAlimentacion { get; set; }

    public virtual DbSet<PRONAT_CatSistemaPastoreo> PRONAT_CatSistemaPastoreo { get; set; }

    public virtual DbSet<PRONAT_CatSistemaProductivo> PRONAT_CatSistemaProductivo { get; set; }

    public virtual DbSet<PRONAT_CatSubSuelo> PRONAT_CatSubSuelo { get; set; }

    public virtual DbSet<PRONAT_CatSuelo> PRONAT_CatSuelo { get; set; }

    public virtual DbSet<PRONAT_CatTenenciaTanque> PRONAT_CatTenenciaTanque { get; set; }

    public virtual DbSet<PRONAT_CatTextura> PRONAT_CatTextura { get; set; }

    public virtual DbSet<PRONAT_CatTipoComercializacion> PRONAT_CatTipoComercializacion { get; set; }

    public virtual DbSet<PRONAT_CatTipoLeche> PRONAT_CatTipoLeche { get; set; }

    public virtual DbSet<PRONAT_CatTipoManejo> PRONAT_CatTipoManejo { get; set; }

    public virtual DbSet<PRONAT_CatTipoOrdena> PRONAT_CatTipoOrdena { get; set; }

    public virtual DbSet<PRONAT_CatTipoOrdenadora> PRONAT_CatTipoOrdenadora { get; set; }

    public virtual DbSet<PRONAT_CatTipoRegistro> PRONAT_CatTipoRegistro { get; set; }

    public virtual DbSet<PRONAT_CatTipoSiniestro> PRONAT_CatTipoSiniestro { get; set; }

    public virtual DbSet<PRONAT_CatTipoSuplementacion> PRONAT_CatTipoSuplementacion { get; set; }

    public virtual DbSet<PRONAT_CatUnidad> PRONAT_CatUnidad { get; set; }

    public virtual DbSet<PRONAT_ECA> PRONAT_ECA { get; set; }

    public virtual DbSet<PRONAT_ECA_PRODUCTOR> PRONAT_ECA_PRODUCTOR { get; set; }

    public virtual DbSet<PRONAT_EtapaPractica> PRONAT_EtapaPractica { get; set; }

    public virtual DbSet<PRONAT_EtapaPracticaFrijol> PRONAT_EtapaPracticaFrijol { get; set; }

    public virtual DbSet<PRONAT_GastosEtapaFrijol> PRONAT_GastosEtapaFrijol { get; set; }

    public virtual DbSet<PRONAT_GastosEtapaMaiz> PRONAT_GastosEtapaMaiz { get; set; }

    public virtual DbSet<PRONAT_INSTLECHE_CatAccesoCentroAcopio> PRONAT_INSTLECHE_CatAccesoCentroAcopio { get; set; }

    public virtual DbSet<PRONAT_INSTLECHE_CatCapacitacionArea> PRONAT_INSTLECHE_CatCapacitacionArea { get; set; }

    public virtual DbSet<PRONAT_INSTLECHE_CatCicloProduccion> PRONAT_INSTLECHE_CatCicloProduccion { get; set; }

    public virtual DbSet<PRONAT_INSTLECHE_CatContenedorLeche> PRONAT_INSTLECHE_CatContenedorLeche { get; set; }

    public virtual DbSet<PRONAT_INSTLECHE_CatDanioEventosClimaticos> PRONAT_INSTLECHE_CatDanioEventosClimaticos { get; set; }

    public virtual DbSet<PRONAT_INSTLECHE_CatInfraestructuraExistente> PRONAT_INSTLECHE_CatInfraestructuraExistente { get; set; }

    public virtual DbSet<PRONAT_INSTLECHE_CatInstitucionFinanciamiento> PRONAT_INSTLECHE_CatInstitucionFinanciamiento { get; set; }

    public virtual DbSet<PRONAT_INSTLECHE_CatMaquinariaEquipoPecuario> PRONAT_INSTLECHE_CatMaquinariaEquipoPecuario { get; set; }

    public virtual DbSet<PRONAT_INSTLECHE_CatMedioTransporteLeche> PRONAT_INSTLECHE_CatMedioTransporteLeche { get; set; }

    public virtual DbSet<PRONAT_INSTLECHE_CatNecesidadEquipo> PRONAT_INSTLECHE_CatNecesidadEquipo { get; set; }

    public virtual DbSet<PRONAT_INSTLECHE_CatNecesidadInfraestructura> PRONAT_INSTLECHE_CatNecesidadInfraestructura { get; set; }

    public virtual DbSet<PRONAT_INSTLECHE_CatPeriodoPlagas> PRONAT_INSTLECHE_CatPeriodoPlagas { get; set; }

    public virtual DbSet<PRONAT_INSTLECHE_CatServicioCrediticio> PRONAT_INSTLECHE_CatServicioCrediticio { get; set; }

    public virtual DbSet<PRONAT_INSTLECHE_CatServicioUPP> PRONAT_INSTLECHE_CatServicioUPP { get; set; }

    public virtual DbSet<PRONAT_INSTLECHE_CatSistemaRiego> PRONAT_INSTLECHE_CatSistemaRiego { get; set; }

    public virtual DbSet<PRONAT_INSTLECHE_CatTipoApoyo> PRONAT_INSTLECHE_CatTipoApoyo { get; set; }

    public virtual DbSet<PRONAT_INST_MIEL_CatEspeciesMeliponinos> PRONAT_INST_MIEL_CatEspeciesMeliponinos { get; set; }

    public virtual DbSet<PRONAT_INST_MIEL_CatIncrementoColonia> PRONAT_INST_MIEL_CatIncrementoColonia { get; set; }

    public virtual DbSet<PRONAT_INST_MIEL_CatIncrementoColoniaMeliponina> PRONAT_INST_MIEL_CatIncrementoColoniaMeliponina { get; set; }

    public virtual DbSet<PRONAT_INST_MIEL_CatLimites> PRONAT_INST_MIEL_CatLimites { get; set; }

    public virtual DbSet<PRONAT_INST_MIEL_CatMaterialAhumador> PRONAT_INST_MIEL_CatMaterialAhumador { get; set; }

    public virtual DbSet<PRONAT_INST_MIEL_CatPlaga> PRONAT_INST_MIEL_CatPlaga { get; set; }

    public virtual DbSet<PRONAT_INST_MIEL_CatPracticasAgroecologicas> PRONAT_INST_MIEL_CatPracticasAgroecologicas { get; set; }

    public virtual DbSet<PRONAT_INST_MIEL_CatPresenciaAgroquimicos> PRONAT_INST_MIEL_CatPresenciaAgroquimicos { get; set; }

    public virtual DbSet<PRONAT_INST_MIEL_CatPrimerColonia> PRONAT_INST_MIEL_CatPrimerColonia { get; set; }

    public virtual DbSet<PRONAT_INST_MIEL_CatProductos> PRONAT_INST_MIEL_CatProductos { get; set; }

    public virtual DbSet<PRONAT_INST_MIEL_CatRazaApis> PRONAT_INST_MIEL_CatRazaApis { get; set; }

    public virtual DbSet<PRONAT_INST_MIEL_CatServicios> PRONAT_INST_MIEL_CatServicios { get; set; }

    public virtual DbSet<PRONAT_INST_MIEL_CatTipoCaja> PRONAT_INST_MIEL_CatTipoCaja { get; set; }

    public virtual DbSet<PRONAT_INST_MIEL_CatTipoLimite> PRONAT_INST_MIEL_CatTipoLimite { get; set; }

    public virtual DbSet<PRONAT_INST_MIEL_CatTipoMeliponario> PRONAT_INST_MIEL_CatTipoMeliponario { get; set; }

    public virtual DbSet<PRONAT_INST_MIEL_CatTipoSistema> PRONAT_INST_MIEL_CatTipoSistema { get; set; }

    public virtual DbSet<PRONAT_INST_MIEL_CatTratamientosDentro> PRONAT_INST_MIEL_CatTratamientosDentro { get; set; }

    public virtual DbSet<PRONAT_INST_MIEL_CatTratamientosDentroCaja> PRONAT_INST_MIEL_CatTratamientosDentroCaja { get; set; }

    public virtual DbSet<PRONAT_INST_MIEL_CatTratamientosFuera> PRONAT_INST_MIEL_CatTratamientosFuera { get; set; }

    public virtual DbSet<PRONAT_INST_MIEL_CatTratamientosFueraCaja> PRONAT_INST_MIEL_CatTratamientosFueraCaja { get; set; }

    public virtual DbSet<PRONAT_INST_MIEL_CatUbicacionMeliponario> PRONAT_INST_MIEL_CatUbicacionMeliponario { get; set; }

    public virtual DbSet<PRONAT_InstrMielApisTratDentro> PRONAT_InstrMielApisTratDentro { get; set; }

    public virtual DbSet<PRONAT_InstrMielApisTratFuera> PRONAT_InstrMielApisTratFuera { get; set; }

    public virtual DbSet<PRONAT_InstrMielMeliTratDentro> PRONAT_InstrMielMeliTratDentro { get; set; }

    public virtual DbSet<PRONAT_InstrMielMeliTratFuera> PRONAT_InstrMielMeliTratFuera { get; set; }

    public virtual DbSet<PRONAT_InstrumentoAsignacion> PRONAT_InstrumentoAsignacion { get; set; }

    public virtual DbSet<PRONAT_InstrumentoAsignacionCatEstatus> PRONAT_InstrumentoAsignacionCatEstatus { get; set; }

    public virtual DbSet<PRONAT_InstrumentoFrijol> PRONAT_InstrumentoFrijol { get; set; }

    public virtual DbSet<PRONAT_InstrumentoFrijolTiposSiniestro> PRONAT_InstrumentoFrijolTiposSiniestro { get; set; }

    public virtual DbSet<PRONAT_InstrumentoLeche> PRONAT_InstrumentoLeche { get; set; }

    public virtual DbSet<PRONAT_InstrumentoLecheCausaDesecho> PRONAT_InstrumentoLecheCausaDesecho { get; set; }

    public virtual DbSet<PRONAT_InstrumentoLecheDiagnosticoMastitis> PRONAT_InstrumentoLecheDiagnosticoMastitis { get; set; }

    public virtual DbSet<PRONAT_InstrumentoLecheEnfermedadTrastorno> PRONAT_InstrumentoLecheEnfermedadTrastorno { get; set; }

    public virtual DbSet<PRONAT_InstrumentoLecheInfraestructura> PRONAT_InstrumentoLecheInfraestructura { get; set; }

    public virtual DbSet<PRONAT_InstrumentoLechePracticaOrdena> PRONAT_InstrumentoLechePracticaOrdena { get; set; }

    public virtual DbSet<PRONAT_InstrumentoLechePracticas> PRONAT_InstrumentoLechePracticas { get; set; }

    public virtual DbSet<PRONAT_InstrumentoLecheProducto> PRONAT_InstrumentoLecheProducto { get; set; }

    public virtual DbSet<PRONAT_InstrumentoLecheTipoRegistro> PRONAT_InstrumentoLecheTipoRegistro { get; set; }

    public virtual DbSet<PRONAT_InstrumentoLecheTipoSuplementacion> PRONAT_InstrumentoLecheTipoSuplementacion { get; set; }

    public virtual DbSet<PRONAT_InstrumentoMaiz> PRONAT_InstrumentoMaiz { get; set; }

    public virtual DbSet<PRONAT_InstrumentoMaizTiposSiniestro> PRONAT_InstrumentoMaizTiposSiniestro { get; set; }

    public virtual DbSet<PRONAT_InstrumentoMiel> PRONAT_InstrumentoMiel { get; set; }

    public virtual DbSet<PRONAT_InstrumentoMielApisMaterialAhumador> PRONAT_InstrumentoMielApisMaterialAhumador { get; set; }

    public virtual DbSet<PRONAT_InstrumentoMielApisPracticasAgroecologicas> PRONAT_InstrumentoMielApisPracticasAgroecologicas { get; set; }

    public virtual DbSet<PRONAT_InstrumentoMielMeliponinaEspecie> PRONAT_InstrumentoMielMeliponinaEspecie { get; set; }

    public virtual DbSet<PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas> PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas { get; set; }

    public virtual DbSet<PRONAT_InstrumentoMielProductos> PRONAT_InstrumentoMielProductos { get; set; }

    public virtual DbSet<PRONAT_InstrumentoMielServicios> PRONAT_InstrumentoMielServicios { get; set; }

    public virtual DbSet<PRONAT_InstrumentoMiel_Apis> PRONAT_InstrumentoMiel_Apis { get; set; }

    public virtual DbSet<PRONAT_InstrumentoMiel_Meliponina> PRONAT_InstrumentoMiel_Meliponina { get; set; }

    public virtual DbSet<PRONAT_InstrumentoProgramacion> PRONAT_InstrumentoProgramacion { get; set; }

    public virtual DbSet<PRONAT_LaboresFrijol> PRONAT_LaboresFrijol { get; set; }

    public virtual DbSet<PRONAT_LaboresMaiz> PRONAT_LaboresMaiz { get; set; }

    public virtual DbSet<PRONAT_Predio> PRONAT_Predio { get; set; }

    public virtual DbSet<PRONAT_Productor> PRONAT_Productor { get; set; }

    public virtual DbSet<PRONAT_Productor_Predio> PRONAT_Productor_Predio { get; set; }

    public virtual DbSet<PRONAT_Productor_Programas> PRONAT_Productor_Programas { get; set; }

    public virtual DbSet<PRONAT_Productor_Transicion> PRONAT_Productor_Transicion { get; set; }

    public virtual DbSet<PRONAT_Productor_Verificacion> PRONAT_Productor_Verificacion { get; set; }

    public virtual DbSet<PRONAT_Tecnico> PRONAT_Tecnico { get; set; }

    public virtual DbSet<PRONAT_Tecnico_CultivosSecundarios> PRONAT_Tecnico_CultivosSecundarios { get; set; }

    public virtual DbSet<PRONAT_Tecnico_ECA> PRONAT_Tecnico_ECA { get; set; }

    public virtual DbSet<PRONAT_Tecnico_EntidadesMunicipiosSecundarios> PRONAT_Tecnico_EntidadesMunicipiosSecundarios { get; set; }

    public virtual DbSet<PRONAT_Tecnico_Productor> PRONAT_Tecnico_Productor { get; set; }

    public virtual DbSet<PRONAT_Tecnico_Verificacion> PRONAT_Tecnico_Verificacion { get; set; }
    
    public virtual DbSet<Resp_RolOperacion_JPA> Resp_RolOperacion_JPA { get; set; }    

    public virtual DbSet<V_DatosECA> V_DatosECA { get; set; }

    public virtual DbSet<V_DatosProductor> V_DatosProductor { get; set; }

    public virtual DbSet<V_DatosTecnico> V_DatosTecnico { get; set; }

    public virtual DbSet<V_MIG_RolPaginaPermisos> V_MIG_RolPaginaPermisos { get; set; }

    public virtual DbSet<V_ReporteGeneralInstrumentos> V_ReporteGeneralInstrumentos { get; set; }

    public virtual DbSet<V_UsuarioRolDetalle> V_UsuarioRolDetalle { get; set; }

    public virtual DbSet<v_Rep_ECA> v_Rep_ECA { get; set; }

    public virtual DbSet<v_Rep_Productores> v_Rep_Productores { get; set; }

    public virtual DbSet<v_Rep_Tecnico> v_Rep_Tecnico { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BD_PSP_regiones_>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("BD_PSP_regiones$");

            entity.Property(e => e.CARGO_2025)
                .HasMaxLength(255)
                .HasColumnName("CARGO 2025");
            entity.Property(e => e.CORREO_ELECTRONICO)
                .HasMaxLength(255)
                .HasColumnName("CORREO ELECTRONICO");
            entity.Property(e => e.CULTIVO_ACTUALIZADO)
                .HasMaxLength(255)
                .HasColumnName("CULTIVO ACTUALIZADO");
            entity.Property(e => e.CURP).HasMaxLength(255);
            entity.Property(e => e.EDO).HasMaxLength(255);
            entity.Property(e => e.ESTUS_2025)
                .HasMaxLength(255)
                .HasColumnName("ESTUS 2025");
            entity.Property(e => e.INICIO_DE_ACTIVIDADES)
                .HasColumnType("datetime")
                .HasColumnName("INICIO DE ACTIVIDADES");
            entity.Property(e => e.MUNICIPIO).HasMaxLength(255);
            entity.Property(e => e.NOMBRE_COMPLETO_S_A)
                .HasMaxLength(255)
                .HasColumnName("NOMBRE COMPLETO S/A");
            entity.Property(e => e.TERMINO_DE_ACTIVIDADES)
                .HasColumnType("datetime")
                .HasColumnName("TERMINO DE ACTIVIDADES");
            entity.Property(e => e.TF).HasMaxLength(255);
        });

        modelBuilder.Entity<CatEntidadFederativa>(entity =>
        {
            entity.HasKey(e => e.iCveEntidadFederativa);

            entity.HasIndex(e => e.iCveEntidadFederativa, "IX_CatEntidadFederativa_ID");

            entity.Property(e => e.iCveEntidadFederativa).ValueGeneratedNever();
            entity.Property(e => e.cDescEntidadFederativa).HasMaxLength(200);
        });

        modelBuilder.Entity<CatMunicipio>(entity =>
        {
            entity.HasKey(e => new { e.iCveEntidadFederativa, e.iCveMunicipio });

            entity.HasIndex(e => new { e.iCveEntidadFederativa, e.iCveMunicipio }, "IX_CatMunicipio_Entidad");

            entity.HasIndex(e => e.iCveMunicipio, "IX_CatMunicipio_ID");

            entity.HasIndex(e => new { e.iCveEntidadFederativa, e.iCveMunicipio }, "IX_Municipio_Estado").HasFillFactor(95);

            entity.HasIndex(e => new { e.iCveMunicipio, e.iCveEntidadFederativa }, "UK_CatMunicipio_Entidad").IsUnique();

            entity.Property(e => e.cDescMunicipio).HasMaxLength(200);

            entity.HasOne(d => d.iCveEntidadFederativaNavigation).WithMany(p => p.CatMunicipio)
                .HasForeignKey(d => d.iCveEntidadFederativa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CatMunicipio_CatEntidadFederativa");
        });

        modelBuilder.Entity<Cat_PerfilAcademico>(entity =>
        {
            entity.HasKey(e => e.iCvePerfilAcademico);

            entity.HasIndex(e => e.iCvePerfilAcademico, "IX_Cat_PerfilAcademico_ID");

            entity.Property(e => e.cDescPerfilAcademico).HasMaxLength(200);
        });

        modelBuilder.Entity<GeoEstados>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GeoEstad__3214EC07AFBFD4C3");

            entity.Property(e => e.Clave).HasMaxLength(10);
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<MIG_CatEstatusPage>(entity =>
        {
            entity.HasKey(e => e.iCveCatEstatusPage).HasName("PK_CatEstatusPage");

            entity.Property(e => e.cDescEstatusPage)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MIG_CatEstatusRol>(entity =>
        {
            entity.HasKey(e => e.iCveEstatus).HasName("PK_CatEstatusRol");

            entity.Property(e => e.cDescEstatus)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MIG_CatEstatusUsuarios>(entity =>
        {
            entity.HasKey(e => e.iCveEstatus).HasName("PK_CatEstatusUsuarios");

            entity.Property(e => e.iCveEstatus).ValueGeneratedNever();
            entity.Property(e => e.cDescEstatus)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MIG_CatHerramienta>(entity =>
        {
            entity.HasKey(e => e.iCveHerramienta).HasName("PK_MIG_Herramienta");

            entity.Property(e => e.iCveHerramienta).ValueGeneratedNever();
            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescHerramienta).HasMaxLength(200);
        });

        modelBuilder.Entity<MIG_CatPagina>(entity =>
        {
            entity.HasKey(e => e.iCvePagina).HasName("PK_MIG_Pagina");

            entity.Property(e => e.iCvePagina).ValueGeneratedNever();
            entity.Property(e => e.bActivo).HasDefaultValueSql("((1))");
            entity.Property(e => e.cRuta).HasMaxLength(200);

            entity.HasOne(d => d.iCveHerramientaNavigation).WithMany(p => p.MIG_CatPagina)
                .HasForeignKey(d => d.iCveHerramienta)
                .HasConstraintName("FK_MIG_Pagina_MIG_Herramienta");
        });

        modelBuilder.Entity<MIG_CatRol>(entity =>
        {
            entity.HasKey(e => e.iCveRol).HasName("PK_MIG_Rol");

            entity.Property(e => e.iCveRol).ValueGeneratedNever();
            entity.Property(e => e.cDescRol)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaultimaActualizacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.iCveEstatusNavigation).WithMany(p => p.MIG_CatRol)
                .HasForeignKey(d => d.iCveEstatus)
                .HasConstraintName("FK_MIG_Rol_CatEstatusRol");
        });

        modelBuilder.Entity<MIG_EstatusPage>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.dFechaAplicacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveCatEstatusPageNavigation).WithMany(p => p.MIG_EstatusPage)
                .HasForeignKey(d => d.iCveCatEstatusPage)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MIG_EstatusPage_MIG_CatEstatusPage");
        });

        modelBuilder.Entity<MIG_RolOperacion>(entity =>
        {
            entity.HasKey(e => e.iCveRolOperacion);

            entity.Property(e => e.dFechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.iCvePaginaNavigation).WithMany(p => p.MIG_RolOperacion)
                .HasForeignKey(d => d.iCvePagina)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MIG_RolOperacion_MIG_Pagina");

            entity.HasOne(d => d.iCveRolNavigation).WithMany(p => p.MIG_RolOperacion)
                .HasForeignKey(d => d.iCveRol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MIG_RolOperacion_MIG_Rol");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany(p => p.MIG_RolOperacioniCveUsuarioRegistroNavigation)
                .HasForeignKey(d => d.iCveUsuarioRegistro)
                .HasConstraintName("FK_MIG_RolOperacion_MIG_Usuarios");

            entity.HasOne(d => d.iCveUsuarioUltimaActualizacionNavigation).WithMany(p => p.MIG_RolOperacioniCveUsuarioUltimaActualizacionNavigation)
                .HasForeignKey(d => d.iCveUsuarioUltimaActualizacion)
                .HasConstraintName("FK_MIG_RolOperacion_MIG_Usuarios1");
        });

        modelBuilder.Entity<MIG_Usuarios>(entity =>
        {
            entity.HasKey(e => e.iCveUsuario).HasName("PK_MIG_Usuarios_1");

            entity.HasIndex(e => e.iCveTecnico, "IX_MIG_Usuarios__iCveTecnico");

            entity.HasIndex(e => new { e.cUsuario, e.cPassword }, "IX_MIG_Usuarios_cUsuario_cPassword");

            entity.Property(e => e.cEmail).HasMaxLength(200);
            entity.Property(e => e.cPassword).HasMaxLength(200);
            entity.Property(e => e.cUsuario).HasMaxLength(200);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.iCveEntidadFederativaNavigation).WithMany(p => p.MIG_Usuarios)
                .HasForeignKey(d => d.iCveEntidadFederativa)
                .HasConstraintName("FK_MIG_Usuarios_CatEntidadFederativa");

            entity.HasOne(d => d.iCveEstatusNavigation).WithMany(p => p.MIG_Usuarios)
                .HasForeignKey(d => d.iCveEstatus)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MIG_Usuarios_CatEstatusUsuarios");

            entity.HasOne(d => d.iCveRolNavigation).WithMany(p => p.MIG_Usuarios)
                .HasForeignKey(d => d.iCveRol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MIG_Usuarios_MIG_Rol");

            entity.HasOne(d => d.iCveTecnicoNavigation).WithMany(p => p.MIG_Usuarios)
                .HasForeignKey(d => d.iCveTecnico)
                .HasConstraintName("FK_MIG_Usuarios_PRONAT_Tecnico");
        });

        modelBuilder.Entity<MIG_UsuariosAcceso>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.dFechaUltimoAcceso).HasColumnType("datetime");

            entity.HasOne(d => d.iCveUsuarioNavigation).WithMany(p => p.MIG_UsuariosAcceso)
                .HasForeignKey(d => d.iCveUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MIG_UsuariosAcceso_MIG_Usuarios");
        });

        modelBuilder.Entity<MIG_UsuariosDetalle>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro).HasName("PK_MIG_UsuarioDetalle");

            entity.Property(e => e.cCURP)
                .HasMaxLength(18)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cEmail).HasMaxLength(50);
            entity.Property(e => e.cNombre)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cPrimerApellido)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cSegundoApellido)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cTelefono).HasMaxLength(20);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveEntidadFederativaNavigation).WithMany(p => p.MIG_UsuariosDetalle)
                .HasForeignKey(d => d.iCveEntidadFederativa)
                .HasConstraintName("FK_MIG_UsuariosDetalle_CatEntidadFederativa");

            entity.HasOne(d => d.iCveUsuarioNavigation).WithMany(p => p.MIG_UsuariosDetalleiCveUsuarioNavigation)
                .HasForeignKey(d => d.iCveUsuario)
                .HasConstraintName("FK_MIG_UsuariosDetalle_MIG_Usuarios");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany(p => p.MIG_UsuariosDetalleiCveUsuarioRegistroNavigation)
                .HasForeignKey(d => d.iCveUsuarioRegistro)
                .HasConstraintName("FK_MIG_UsuariosDetalle_MIG_Usuarios1");

            entity.HasOne(d => d.iCveUsuarioUltimaActualizacionNavigation).WithMany(p => p.MIG_UsuariosDetalleiCveUsuarioUltimaActualizacionNavigation)
                .HasForeignKey(d => d.iCveUsuarioUltimaActualizacion)
                .HasConstraintName("FK_MIG_UsuariosDetalle_MIG_Usuarios2");
        });

        modelBuilder.Entity<PRONAT_CatActividadExtra>(entity =>
        {
            entity.HasKey(e => e.iIdActividadExtra).HasName("PK_PRONAT_ActividadExtra");

            entity.Property(e => e.cDescActividadExtra)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatArregloSiembra>(entity =>
        {
            entity.HasKey(e => e.iIdArregloSiembra);

            entity.Property(e => e.cDescArregloSiembra)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatAsociacion>(entity =>
        {
            entity.HasKey(e => e.iIdAsociacion).HasName("PK_PRONAT_Asociacion");

            entity.Property(e => e.cDescAsociacion)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatBioinsumos>(entity =>
        {
            entity.HasKey(e => e.iIdBioinsumos).HasName("PK_PRONAT_Bioinsumos");

            entity.Property(e => e.cDescBioinsumos)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatCampanasZoosanitarias>(entity =>
        {
            entity.HasKey(e => e.iIdCampanasZoosanitarias).HasName("PK_PRONAT_CampanasZoosanitarias");

            entity.Property(e => e.cDescCampanasZoosanitarias)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatCanalComercializacion>(entity =>
        {
            entity.HasKey(e => e.iIdCanalComercializacion).HasName("PK_PRONAT_CanalComercializacion");

            entity.Property(e => e.cDescCanalComercializacion)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatCargoTecnico>(entity =>
        {
            entity.HasKey(e => e.iCveCargoTecnico).HasName("PK_PRONAT_CatTecnicoCargo");

            entity.Property(e => e.cDescCargoTecnico)
                .HasMaxLength(300)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatCategoriaCultivo>(entity =>
        {
            entity.HasKey(e => e.iCveCategoriaCultivo);

            entity.Property(e => e.cDescCategoriaCultivo).HasMaxLength(50);
        });

        modelBuilder.Entity<PRONAT_CatCategoriaSemilla>(entity =>
        {
            entity.HasKey(e => e.iIdCategoriaSemilla);

            entity.Property(e => e.cDescCategoriaSemilla)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatCausaDesecho>(entity =>
        {
            entity.HasKey(e => e.iIdCausaDesecho).HasName("PK_PRONAT_CausaDesecho");

            entity.Property(e => e.cDescCausaDesecho)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatCe>(entity =>
        {
            entity.HasKey(e => e.iIdCe);

            entity.Property(e => e.cDescCe)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatCicloAgricola>(entity =>
        {
            entity.HasKey(e => e.iIdCicloAgricola);

            entity.Property(e => e.cDescCicloAgricola)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatCicloProductivo>(entity =>
        {
            entity.HasKey(e => e.iCveCicloProductivo);

            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescCicloProductivo).HasMaxLength(50);
        });

        modelBuilder.Entity<PRONAT_CatClima>(entity =>
        {
            entity.HasKey(e => e.iIdClima);

            entity.Property(e => e.cDescClima)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatColorSemilla>(entity =>
        {
            entity.HasKey(e => e.iIdColorSemilla);

            entity.Property(e => e.cDescColorSemilla)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatColorSemillaFrijol>(entity =>
        {
            entity.HasKey(e => e.iIdColorSemilla);

            entity.Property(e => e.cDescColorSemilla)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatColorVariedadSemilla>(entity =>
        {
            entity.HasKey(e => e.iIdColorVariedadSemilla);

            entity.Property(e => e.cDescColorVariedadSemilla)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.HasOne(d => d.iIdColorSemillaNavigation).WithMany(p => p.PRONAT_CatColorVariedadSemilla)
                .HasForeignKey(d => d.iIdColorSemilla)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_CatColorVariedadSemilla_PRONAT_CatColorSemillaFrijol");
        });

        modelBuilder.Entity<PRONAT_CatCultivoSistema>(entity =>
        {
            entity.HasKey(e => e.iCveCultivoSistema).HasName("PK_PRONAT_CatCultivoSistema_1");

            entity.Property(e => e.cClave).HasMaxLength(50);
            entity.Property(e => e.cDescCultivoSistema).HasMaxLength(50);

            entity.HasOne(d => d.iCveCategoriaCultivoNavigation).WithMany(p => p.PRONAT_CatCultivoSistema)
                .HasForeignKey(d => d.iCveCategoriaCultivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_CatCultivoSistema_PRONAT_CatCategoriaCultivo2");
        });

        modelBuilder.Entity<PRONAT_CatDestinoProduccion>(entity =>
        {
            entity.HasKey(e => e.iIdDestinoProduccion);

            entity.Property(e => e.cDescDestinoProduccion)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatDiagnosticoMastitis>(entity =>
        {
            entity.HasKey(e => e.iIdDiagnosticoMastitis).HasName("PK_PRONAT_DiagnosticoMastitis");

            entity.Property(e => e.cDescDiagnosticoMastitis)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatEnfermedadTrastorno>(entity =>
        {
            entity.HasKey(e => e.iIdEnfermedadTrastorno).HasName("PK_PRONAT_EnfermedadTrastorno");

            entity.Property(e => e.cDescEnfermedadTrastorno)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatEspecie>(entity =>
        {
            entity.HasKey(e => e.iIdEspecie);

            entity.Property(e => e.cDescEspecie)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatEstatusOperacion>(entity =>
        {
            entity.HasKey(e => e.iCveEstatusOperacion);

            entity.Property(e => e.cDescEstatusOperacion).HasMaxLength(50);
            entity.Property(e => e.cTipoEstatusOperacion)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatEtapa>(entity =>
        {
            entity.HasKey(e => e.iIdEtapa);

            entity.Property(e => e.cDescEtapa)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.iOrdenMostrar).HasDefaultValueSql("((1))");
        });

        modelBuilder.Entity<PRONAT_CatEtapaFrijol>(entity =>
        {
            entity.HasKey(e => e.iIdEtapa);

            entity.Property(e => e.cDescEtapa)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.iOrdenMostrar).HasDefaultValueSql("((1))");
        });

        modelBuilder.Entity<PRONAT_CatFuenteAguaAgr>(entity =>
        {
            entity.HasKey(e => e.iIdFuenteAguaAgr).HasName("PK_PRONAT_FuenteAguaAgr");

            entity.Property(e => e.cDescFuenteAguaAgr)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatFuenteAguaGan>(entity =>
        {
            entity.HasKey(e => e.iIdFuenteAguaGan).HasName("PK_PRONAT_FuenteAguaGan");

            entity.Property(e => e.cDescFuenteAguaGan)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatGenero>(entity =>
        {
            entity.HasKey(e => e.iIdGenero).HasName("PK_PRONAT_Genero");

            entity.Property(e => e.cDescGenero)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatGrupoIndigena>(entity =>
        {
            entity.HasKey(e => e.iCveGrupoIndigena);

            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescGrupoIndigena).HasMaxLength(50);
        });

        modelBuilder.Entity<PRONAT_CatHabitoCrecimiento>(entity =>
        {
            entity.HasKey(e => e.iIdHabitoCrecimiento);

            entity.Property(e => e.cDescHabitoCrecimiento)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatIdentificacionAnimales>(entity =>
        {
            entity.HasKey(e => e.iIdIdentificacionAnimales).HasName("PK_PRONAT_IdentificacionAnimales");

            entity.Property(e => e.cDescIdentificacionAnimales)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatInfraestructura>(entity =>
        {
            entity.HasKey(e => e.iIdInfraestructura).HasName("PK_PRONAT_Infraestructura");

            entity.Property(e => e.cDescInfraestructura)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatInsumo>(entity =>
        {
            entity.HasKey(e => e.iIdInsumo);

            entity.Property(e => e.cDescInsumo)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatInsumoFrijol>(entity =>
        {
            entity.HasKey(e => e.iIdInsumo);

            entity.Property(e => e.cDescInsumo)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.HasOne(d => d.iIdPracticaFrijolNavigation).WithMany(p => p.PRONAT_CatInsumoFrijol)
                .HasForeignKey(d => d.iIdPracticaFrijol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_CatInsumoFrijol_PRONAT_CatPracticaFrijol");
        });

        modelBuilder.Entity<PRONAT_CatJornal>(entity =>
        {
            entity.HasKey(e => e.iIdJornal);

            entity.Property(e => e.cDescJornal)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatLenguaIndigena>(entity =>
        {
            entity.HasKey(e => e.iCveLenguaIndigena);

            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescLenguaIndigena).HasMaxLength(50);
        });

        modelBuilder.Entity<PRONAT_CatLimiteRendimientoEntidad>(entity =>
        {
            entity.HasKey(e => e.iIdLimite);

            entity.HasOne(d => d.iIdCveEntidadNavigation).WithMany(p => p.PRONAT_CatLimiteRendimientoEntidad)
                .HasForeignKey(d => d.iIdCveEntidad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_CatLimiteRendimientoEntidad_CatEntidadFederativa");
        });

        modelBuilder.Entity<PRONAT_CatManejo>(entity =>
        {
            entity.HasKey(e => e.iIdManejo);

            entity.Property(e => e.cDescManejo)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatMateriaOrganica>(entity =>
        {
            entity.HasKey(e => e.iIdMateriaOrganica);

            entity.Property(e => e.cDescMateriaOrganica)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatMeses>(entity =>
        {
            entity.HasKey(e => e.iIdMes);

            entity.Property(e => e.cDescMes)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatMetodoReproduccion>(entity =>
        {
            entity.HasKey(e => e.iIdMetodoReproduccion).HasName("PK_PRONAT_MetodoReproduccion");

            entity.Property(e => e.cDescMetodoReproduccion)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatOrp>(entity =>
        {
            entity.HasKey(e => e.iIdOrp);

            entity.Property(e => e.cDescOrp)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatOtrosIngresos>(entity =>
        {
            entity.HasKey(e => e.iIdOtrosIngresos).HasName("PK_PRONAT_OtrosIngresos");

            entity.Property(e => e.cDescOtrosIngresos)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatPendiente>(entity =>
        {
            entity.HasKey(e => e.iIdPendiente);

            entity.Property(e => e.cDescPendiente)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatPh>(entity =>
        {
            entity.HasKey(e => e.iIdPh);

            entity.Property(e => e.cDescPh)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatPorcentajeSiniestro>(entity =>
        {
            entity.HasKey(e => e.iIdPorcentajeSiniestro);

            entity.Property(e => e.cDescPorcentajeSiniestro)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatPractica>(entity =>
        {
            entity.HasKey(e => e.iIdPractica);

            entity.Property(e => e.cDescPractica)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.HasOne(d => d.iIdEtapaNavigation).WithMany(p => p.PRONAT_CatPractica)
                .HasForeignKey(d => d.iIdEtapa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_CatPractica_PRONAT_CatEtapa");
        });

        modelBuilder.Entity<PRONAT_CatPracticaFrijol>(entity =>
        {
            entity.HasKey(e => e.iIdPractica);

            entity.Property(e => e.cDescPractica)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.HasOne(d => d.iIdEtapaFrijolNavigation).WithMany(p => p.PRONAT_CatPracticaFrijol)
                .HasForeignKey(d => d.iIdEtapaFrijol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_CatPracticaFrijol_PRONAT_CatEtapaFrijol");
        });

        modelBuilder.Entity<PRONAT_CatPracticaOrdena>(entity =>
        {
            entity.HasKey(e => e.iIdPracticaOrdena).HasName("PK_PRONAT_PracticaOrdena");

            entity.Property(e => e.cDescPracticaOrdena)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatPracticasLeche>(entity =>
        {
            entity.HasKey(e => e.iIdPracticaLeche).HasName("PK_PRONAT_PracticasLeche");

            entity.Property(e => e.cDescPracticaLeche)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatProducto>(entity =>
        {
            entity.HasKey(e => e.iIdProducto).HasName("PK_PRONAT_Producto");

            entity.Property(e => e.cDescProducto)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatProductoSubTipo>(entity =>
        {
            entity.HasKey(e => e.iIdProductoSubTipo);

            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.cDescSubTipo)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.dFechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<PRONAT_CatProgramaPertenencia>(entity =>
        {
            entity.HasKey(e => e.iCveProgramaPertenencia);

            entity.Property(e => e.cDescProgramaPertenencia).HasMaxLength(200);
        });

        modelBuilder.Entity<PRONAT_CatQuienInsemina>(entity =>
        {
            entity.HasKey(e => e.iIdQuienInsemina).HasName("PK_PRONAT_QuienInsemina");

            entity.Property(e => e.cDescQuienInsemina)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatRazaCultivo>(entity =>
        {
            entity.HasKey(e => e.iIdRazaCultivo);

            entity.Property(e => e.cDescRazaCultivo)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatRazasHato>(entity =>
        {
            entity.HasKey(e => e.iIdRazasHato).HasName("PK_PRONAT_RazasHato");

            entity.Property(e => e.cDescRazasHato)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatRealizaEmpadre>(entity =>
        {
            entity.HasKey(e => e.iIdRealizaEmpadre).HasName("PK_PRONAT_RealizaEmpadre");

            entity.Property(e => e.cDescRealizaEmpadre)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatRegimenAgrario>(entity =>
        {
            entity.HasKey(e => e.iCveRegimenAgrario);

            entity.Property(e => e.cDescRegimenAgrario).HasMaxLength(100);
        });

        modelBuilder.Entity<PRONAT_CatRegimenAgrarioLeche>(entity =>
        {
            entity.HasKey(e => e.iIdRegimenAgrarioLeche).HasName("PK_PRONAT_RegimenAgrarioLeche");

            entity.Property(e => e.cDescRegimenAgrarioLeche)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatRegimenHidrico>(entity =>
        {
            entity.HasKey(e => e.iCveRegimenHidrico).HasName("PK__PRONAT_C__4D3FB4549404AAFF");

            entity.Property(e => e.cDescRegimenHidrico).HasMaxLength(100);
        });

        modelBuilder.Entity<PRONAT_CatRegimenHidricoFrijol>(entity =>
        {
            entity.HasKey(e => e.iIdRegimenHidrico);

            entity.Property(e => e.cDescRegimenHidrico)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatRegimenHidricoInst>(entity =>
        {
            entity.HasKey(e => e.iIdRegimenHidricoInst);

            entity.Property(e => e.cDescRegimenHidricoInst)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatRegimenPropiedad>(entity =>
        {
            entity.HasKey(e => e.iIdRegimenPropiedad).HasName("PK_PRONAT_RegimenPropiedad");

            entity.Property(e => e.cDescRegimenPropiedad)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatRegion>(entity =>
        {
            entity.HasKey(e => e.iCveRegion);

            entity.Property(e => e.cDescRegion).HasMaxLength(200);
        });

        modelBuilder.Entity<PRONAT_CatRegionEntidad>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro).HasName("PK__PRONAT_C__E0C9F49C1658297E");

            entity.HasOne(d => d.iCveEntidadFederativaNavigation).WithMany(p => p.PRONAT_CatRegionEntidad)
                .HasForeignKey(d => d.iCveEntidadFederativa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_CatRegionEntidad_CatEntidadFederativa");

            entity.HasOne(d => d.iCveRegionNavigation).WithMany(p => p.PRONAT_CatRegionEntidad)
                .HasForeignKey(d => d.iCveRegion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_CatRegionEntidad_PRONAT_CatRegion");
        });

        modelBuilder.Entity<PRONAT_CatSemilla>(entity =>
        {
            entity.HasKey(e => e.iIdSemilla);

            entity.Property(e => e.cDescSemilla)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatSistemaAlimentacion>(entity =>
        {
            entity.HasKey(e => e.iIdSistemaAlimentacion).HasName("PK_PRONAT_SistemaAlimentacion");

            entity.Property(e => e.cDescSistemaAlimentacion)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatSistemaPastoreo>(entity =>
        {
            entity.HasKey(e => e.iIdSistemaPastoreo).HasName("PK_PRONAT_SistemaPastoreo");

            entity.Property(e => e.cDescSistemaPastoreo)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatSistemaProductivo>(entity =>
        {
            entity.HasKey(e => e.iIdSistProd);

            entity.Property(e => e.cDescSistProd)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatSubSuelo>(entity =>
        {
            entity.HasKey(e => e.iIdSubSuelo);

            entity.Property(e => e.cDescSubSuelo)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.HasOne(d => d.iIdSueloNavigation).WithMany(p => p.PRONAT_CatSubSuelo)
                .HasForeignKey(d => d.iIdSuelo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_CatSubSuelo_PRONAT_CatSuelo");
        });

        modelBuilder.Entity<PRONAT_CatSuelo>(entity =>
        {
            entity.HasKey(e => e.iIdSuelo);

            entity.Property(e => e.cDescSuelo)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatTenenciaTanque>(entity =>
        {
            entity.HasKey(e => e.iIdTenenciaTanque).HasName("PK_PRONAT_TenenciaTanque");

            entity.Property(e => e.cDescTenenciaTanque)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatTextura>(entity =>
        {
            entity.HasKey(e => e.iIdTextura);

            entity.Property(e => e.cDescTextura)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatTipoComercializacion>(entity =>
        {
            entity.HasKey(e => e.iCveTipoComercializacion);

            entity.Property(e => e.cDescTipoComercializacion).HasMaxLength(150);
        });

        modelBuilder.Entity<PRONAT_CatTipoLeche>(entity =>
        {
            entity.HasKey(e => e.iIdTipoLeche).HasName("PK_PRONAT_TipoLeche");

            entity.Property(e => e.cDescTipoLeche)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatTipoManejo>(entity =>
        {
            entity.HasKey(e => e.iIdTipoManejo);

            entity.Property(e => e.cDescTipoManejo)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatTipoOrdena>(entity =>
        {
            entity.HasKey(e => e.iIdTipoOrdena).HasName("PK_PRONAT_TipoOrdena");

            entity.Property(e => e.cDescTipoOrdena)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatTipoOrdenadora>(entity =>
        {
            entity.HasKey(e => e.iIdTipoOrdenadora).HasName("PK_PRONAT_TipoOrdenadora");

            entity.Property(e => e.cDescTipoOrdenadora)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatTipoRegistro>(entity =>
        {
            entity.HasKey(e => e.iIdTipoRegistro).HasName("PK_PRONAT_TipoRegistro");

            entity.Property(e => e.cDescTipoRegistro)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatTipoSiniestro>(entity =>
        {
            entity.HasKey(e => e.iIdTipoSiniestro);

            entity.Property(e => e.cDescTipoSiniestro)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatTipoSuplementacion>(entity =>
        {
            entity.HasKey(e => e.iIdTipoSuplementacion).HasName("PK_PRONAT_TipoSuplementacion");

            entity.Property(e => e.cDescTipoSuplementacion)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_CatUnidad>(entity =>
        {
            entity.HasKey(e => e.iIdUnidad);

            entity.Property(e => e.cDescUnidad)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_ECA>(entity =>
        {
            entity.HasKey(e => e.iCveECA);

            entity.HasIndex(e => e.iCveEstatusOperacion, "IX_PRONAT_ECA_Estatus")
                .HasFilter("([iCveEstatusOperacion]=(1))")
                .HasFillFactor(90);

            entity.HasIndex(e => new { e.cCveECA_PRONAT, e.iCveECA }, "IX_PRONAT_ECA_cCveECA_PRONAT_iCveECA");

            entity.HasIndex(e => new { e.fLatitud, e.fLongitud, e.iCveEstatusOperacion }, "IX_PRONAT_ECA_fLatitud_fLongitud_iCveEstatusOperacion");

            entity.HasIndex(e => new { e.iCveEntidadFederativa, e.iCveEstatusOperacion }, "IX_PRONAT_ECA_iCveEntidadFederativa_iCveEstatusOperacion");

            entity.HasIndex(e => e.iCveEstatusOperacion, "IX_PRONAT_ECA_iCveEstatusOperacion");

            entity.Property(e => e.cCveECA_PRONAT).HasMaxLength(50);
            entity.Property(e => e.cCveECA_SADER).HasMaxLength(50);
            entity.Property(e => e.cDetalleBioInsumos).HasMaxLength(200);
            entity.Property(e => e.cDetalleGermoplasma).HasMaxLength(200);
            entity.Property(e => e.cLocalidad)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cMotivoBaja).HasMaxLength(200);
            entity.Property(e => e.cNombreECA).HasMaxLength(200);
            entity.Property(e => e.dFechaBaja).HasColumnType("datetime");
            entity.Property(e => e.dFechaCreacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveCategoriaCultivoNavigation).WithMany(p => p.PRONAT_ECA)
                .HasForeignKey(d => d.iCveCategoriaCultivo)
                .HasConstraintName("FK_PRONAT_ECA_PRONAT_CatCategoriaCultivo");

            entity.HasOne(d => d.iCveCicloProductivoNavigation).WithMany(p => p.PRONAT_ECA)
                .HasForeignKey(d => d.iCveCicloProductivo)
                .HasConstraintName("FK_PRONAT_ECA_PRONAT_CatCicloProductivo");

            entity.HasOne(d => d.iCveCultivoSistemaNavigation).WithMany(p => p.PRONAT_ECA)
                .HasForeignKey(d => d.iCveCultivoSistema)
                .HasConstraintName("FK_PRONAT_ECA_PRONAT_CatCultivoSistema");

            entity.HasOne(d => d.iCveEntidadFederativaNavigation).WithMany(p => p.PRONAT_ECA)
                .HasForeignKey(d => d.iCveEntidadFederativa)
                .HasConstraintName("FK_PRONAT_ECA_CatEntidadFederativa1");

            entity.HasOne(d => d.iCveEstatusOperacionNavigation).WithMany(p => p.PRONAT_ECA)
                .HasForeignKey(d => d.iCveEstatusOperacion)
                .HasConstraintName("FK_PRONAT_ECA_PRONAT_CatEstatusOperacion");

            entity.HasOne(d => d.iCveRegimenHidricoNavigation).WithMany(p => p.PRONAT_ECA)
                .HasForeignKey(d => d.iCveRegimenHidrico)
                .HasConstraintName("FK_PRONAT_ECA_PRONAT_CatRegimenHidrico");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany(p => p.PRONAT_ECAiCveUsuarioRegistroNavigation)
                .HasForeignKey(d => d.iCveUsuarioRegistro)
                .HasConstraintName("FK_PRONAT_ECA_MIG_Usuarios");

            entity.HasOne(d => d.iCveUsuarioUltimaActualizacionNavigation).WithMany(p => p.PRONAT_ECAiCveUsuarioUltimaActualizacionNavigation)
                .HasForeignKey(d => d.iCveUsuarioUltimaActualizacion)
                .HasConstraintName("FK_PRONAT_ECA_MIG_Usuarios1");

            entity.HasOne(d => d.iCve).WithMany(p => p.PRONAT_ECA)
                .HasForeignKey(d => new { d.iCveEntidadFederativa, d.iCveMunicipio })
                .HasConstraintName("FK_PRONAT_ECA_CatMunicipio1");
        });

        modelBuilder.Entity<PRONAT_ECA_PRODUCTOR>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro).HasName("PK_iCveRegistro");

            entity.HasIndex(e => new { e.bActivo, e.iCveProductor }, "IX_PRONAT_ECA_PRODUCTOR_Activo")
                .HasFilter("([bActivo]=(1))")
                .HasFillFactor(90);

            entity.HasIndex(e => new { e.iCveECA, e.iCveProductor }, "IX_PRONAT_ECA_PRODUCTOR_ECA_Productor").HasFillFactor(90);

            entity.HasIndex(e => e.iCveProductor, "IX_PRONAT_ECA_PRODUCTOR_iCveProductor").HasFilter("([bActivo]=(1))");

            entity.HasIndex(e => e.iCveProductor, "UQ_PRONAT_ECA_PRODUCTOR_Activo")
                .IsUnique()
                .HasFilter("([bActivo]=(1))")
                .HasFillFactor(95);

            entity.Property(e => e.dFechaBajaParticipacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaInicioParticipacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveECANavigation).WithMany(p => p.PRONAT_ECA_PRODUCTOR)
                .HasForeignKey(d => d.iCveECA)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_ECA_PRODUCTOR_PRONAT_ECA1");

            entity.HasOne(d => d.iCveProductorNavigation).WithOne(p => p.PRONAT_ECA_PRODUCTOR)
                .HasForeignKey<PRONAT_ECA_PRODUCTOR>(d => d.iCveProductor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_ECA_PRODUCTOR_PRONAT_Productor");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany(p => p.PRONAT_ECA_PRODUCTORiCveUsuarioRegistroNavigation)
                .HasForeignKey(d => d.iCveUsuarioRegistro)
                .HasConstraintName("FK_PRONAT_ECA_PRODUCTOR_MIG_Usuarios2");

            entity.HasOne(d => d.iCveUsuarioUltimaActualizacionNavigation).WithMany(p => p.PRONAT_ECA_PRODUCTORiCveUsuarioUltimaActualizacionNavigation)
                .HasForeignKey(d => d.iCveUsuarioUltimaActualizacion)
                .HasConstraintName("FK_PRONAT_ECA_PRODUCTOR_MIG_Usuarios3");
        });

        modelBuilder.Entity<PRONAT_EtapaPractica>(entity =>
        {
            entity.HasKey(e => e.iIdEtapaPractica);

            entity.Property(e => e.cOtrosInsumos)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.HasOne(d => d.iIdEtapaNavigation).WithMany(p => p.PRONAT_EtapaPractica)
                .HasForeignKey(d => d.iIdEtapa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_EtapaPractica_PRONAT_CatEtapa");

            entity.HasOne(d => d.iIdInstrumentoMaizNavigation).WithMany(p => p.PRONAT_EtapaPractica)
                .HasForeignKey(d => d.iIdInstrumentoMaiz)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_EtapaPractica_PRONAT_InstrumentoMaiz");

            entity.HasOne(d => d.iIdInsumoNavigation).WithMany(p => p.PRONAT_EtapaPractica)
                .HasForeignKey(d => d.iIdInsumo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_EtapaPractica_PRONAT_CatInsumo");

            entity.HasOne(d => d.iIdMesNavigation).WithMany(p => p.PRONAT_EtapaPractica)
                .HasForeignKey(d => d.iIdMes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_EtapaPractica_PRONAT_CatMeses");

            entity.HasOne(d => d.iIdPracticaNavigation).WithMany(p => p.PRONAT_EtapaPractica)
                .HasForeignKey(d => d.iIdPractica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_EtapaPractica_PRONAT_CatPractica");

            entity.HasOne(d => d.iIdTipoManejoNavigation).WithMany(p => p.PRONAT_EtapaPractica)
                .HasForeignKey(d => d.iIdTipoManejo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_EtapaPractica_PRONAT_CatTipoManejo");

            entity.HasOne(d => d.iIdUnidadNavigation).WithMany(p => p.PRONAT_EtapaPractica)
                .HasForeignKey(d => d.iIdUnidad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_EtapaPractica_PRONAT_CatUnidad");
        });

        modelBuilder.Entity<PRONAT_EtapaPracticaFrijol>(entity =>
        {
            entity.HasKey(e => e.iIdEtapaPracticaFrijol);

            entity.Property(e => e.cOtrosInsumos)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.HasOne(d => d.iIdEtapaNavigation).WithMany(p => p.PRONAT_EtapaPracticaFrijol)
                .HasForeignKey(d => d.iIdEtapa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_EtapaPracticaFrijol_PRONAT_CatEtapaFrijol");

            entity.HasOne(d => d.iIdInstrumentoFrijolNavigation).WithMany(p => p.PRONAT_EtapaPracticaFrijol)
                .HasForeignKey(d => d.iIdInstrumentoFrijol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_EtapaPracticaFrijol_PRONAT_InstrumentoFrijol");

            entity.HasOne(d => d.iIdInsumoNavigation).WithMany(p => p.PRONAT_EtapaPracticaFrijol)
                .HasForeignKey(d => d.iIdInsumo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_EtapaPracticaFrijol_PRONAT_CatInsumoFrijol");

            entity.HasOne(d => d.iIdMesNavigation).WithMany(p => p.PRONAT_EtapaPracticaFrijol)
                .HasForeignKey(d => d.iIdMes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_EtapaPracticaFrijol_PRONAT_CatMeses");

            entity.HasOne(d => d.iIdPracticaNavigation).WithMany(p => p.PRONAT_EtapaPracticaFrijol)
                .HasForeignKey(d => d.iIdPractica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_EtapaPracticaFrijol_PRONAT_CatPracticaFrijol");

            entity.HasOne(d => d.iIdTipoManejoNavigation).WithMany(p => p.PRONAT_EtapaPracticaFrijol)
                .HasForeignKey(d => d.iIdTipoManejo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_EtapaPracticaFrijol_PRONAT_CatTipoManejo");

            entity.HasOne(d => d.iIdUnidadNavigation).WithMany(p => p.PRONAT_EtapaPracticaFrijol)
                .HasForeignKey(d => d.iIdUnidad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_EtapaPracticaFrijol_PRONAT_CatUnidad");
        });

        modelBuilder.Entity<PRONAT_GastosEtapaFrijol>(entity =>
        {
            entity.HasKey(e => e.iIdGastoEtapa);

            entity.HasOne(d => d.iIdEtapaNavigation).WithMany(p => p.PRONAT_GastosEtapaFrijol)
                .HasForeignKey(d => d.iIdEtapa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_GastosEtapaFrijol_PRONAT_CatEtapaFrijol");

            entity.HasOne(d => d.iIdInstrumentoNavigation).WithMany(p => p.PRONAT_GastosEtapaFrijol)
                .HasForeignKey(d => d.iIdInstrumento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_GastosEtapaFrijol_PRONAT_InstrumentoFrijol");
        });

        modelBuilder.Entity<PRONAT_GastosEtapaMaiz>(entity =>
        {
            entity.HasKey(e => e.iIdGastoEtapa);

            entity.HasIndex(e => e.iIdInstrumento, "IX_PRONAT_GastosEtapaMaiz_iIdInstrumento");

            entity.HasOne(d => d.iIdEtapaNavigation).WithMany(p => p.PRONAT_GastosEtapaMaiz)
                .HasForeignKey(d => d.iIdEtapa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_GastosEtapaMaiz_PRONAT_CatEtapa");

            entity.HasOne(d => d.iIdInstrumentoNavigation).WithMany(p => p.PRONAT_GastosEtapaMaiz)
                .HasForeignKey(d => d.iIdInstrumento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_GastosEtapaMaiz_PRONAT_InstrumentoMaiz");
        });

        modelBuilder.Entity<PRONAT_INSTLECHE_CatAccesoCentroAcopio>(entity =>
        {
            entity.HasKey(e => e.iCveAccesoCentroAcopio);

            entity.Property(e => e.cDescAccesoCentroAcopio).HasMaxLength(50);
        });

        modelBuilder.Entity<PRONAT_INSTLECHE_CatCapacitacionArea>(entity =>
        {
            entity.HasKey(e => e.iCveCapacitacionArea);

            entity.Property(e => e.cDescCapacitacionArea).HasMaxLength(50);
        });

        modelBuilder.Entity<PRONAT_INSTLECHE_CatCicloProduccion>(entity =>
        {
            entity.HasKey(e => e.iCveCicloProduccion);

            entity.Property(e => e.cDescCicloProduccion).HasMaxLength(50);
        });

        modelBuilder.Entity<PRONAT_INSTLECHE_CatContenedorLeche>(entity =>
        {
            entity.HasKey(e => e.iCveContenedorLeche);

            entity.Property(e => e.cDescContenedorLeche).HasMaxLength(50);
        });

        modelBuilder.Entity<PRONAT_INSTLECHE_CatDanioEventosClimaticos>(entity =>
        {
            entity.HasKey(e => e.iCveDanioEventos);

            entity.Property(e => e.cDescDanioEventos).HasMaxLength(50);
        });

        modelBuilder.Entity<PRONAT_INSTLECHE_CatInfraestructuraExistente>(entity =>
        {
            entity.HasKey(e => e.iCveInfraestructura);

            entity.Property(e => e.cDescInfraestructura).HasMaxLength(50);
        });

        modelBuilder.Entity<PRONAT_INSTLECHE_CatInstitucionFinanciamiento>(entity =>
        {
            entity.HasKey(e => e.iCveInstitucionFin);

            entity.Property(e => e.cDescInstitucionFin).HasMaxLength(50);
        });

        modelBuilder.Entity<PRONAT_INSTLECHE_CatMaquinariaEquipoPecuario>(entity =>
        {
            entity.HasKey(e => e.iCveMaquinariaEquipo);

            entity.Property(e => e.cDescMaquinariaEquipo).HasMaxLength(50);
        });

        modelBuilder.Entity<PRONAT_INSTLECHE_CatMedioTransporteLeche>(entity =>
        {
            entity.HasKey(e => e.iCveMedioTransporteLeche);

            entity.Property(e => e.cDescMedioTransporteLeche).HasMaxLength(50);
        });

        modelBuilder.Entity<PRONAT_INSTLECHE_CatNecesidadEquipo>(entity =>
        {
            entity.HasKey(e => e.iCveNecesidadEquipo);

            entity.Property(e => e.cDescNecesidadEquipo).HasMaxLength(50);
        });

        modelBuilder.Entity<PRONAT_INSTLECHE_CatNecesidadInfraestructura>(entity =>
        {
            entity.HasKey(e => e.iCveNecesidadInfraestructura);

            entity.Property(e => e.cDescNecesidadInfraestructura).HasMaxLength(50);
        });

        modelBuilder.Entity<PRONAT_INSTLECHE_CatPeriodoPlagas>(entity =>
        {
            entity.HasKey(e => e.iCvePeriodoPlagas);

            entity.Property(e => e.cDescPeriodoPlagas).HasMaxLength(50);
        });

        modelBuilder.Entity<PRONAT_INSTLECHE_CatServicioCrediticio>(entity =>
        {
            entity.HasKey(e => e.iCveServicioCrediticio);

            entity.Property(e => e.cDescServicioCrediticio).HasMaxLength(50);
        });

        modelBuilder.Entity<PRONAT_INSTLECHE_CatServicioUPP>(entity =>
        {
            entity.HasKey(e => e.iCveServicioUPP);

            entity.Property(e => e.cDescServicioUPP).HasMaxLength(50);
        });

        modelBuilder.Entity<PRONAT_INSTLECHE_CatSistemaRiego>(entity =>
        {
            entity.HasKey(e => e.iCveSistemaRiego);

            entity.Property(e => e.cDescSistemaRiego).HasMaxLength(50);
        });

        modelBuilder.Entity<PRONAT_INSTLECHE_CatTipoApoyo>(entity =>
        {
            entity.HasKey(e => e.iCveTipoApoyo);

            entity.Property(e => e.cDescTipoApoyo).HasMaxLength(50);
        });

        modelBuilder.Entity<PRONAT_INST_MIEL_CatEspeciesMeliponinos>(entity =>
        {
            entity.HasKey(e => e.iIdEspeciesMeliponinos);

            entity.Property(e => e.cDescEspeciesMeliponinos)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_INST_MIEL_CatIncrementoColonia>(entity =>
        {
            entity.HasKey(e => e.iIdIncrementoColonia);

            entity.Property(e => e.cDescIncrementoColonia)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_INST_MIEL_CatIncrementoColoniaMeliponina>(entity =>
        {
            entity.HasKey(e => e.iIdIncrementoColonia);

            entity.Property(e => e.cDescIncrementoColonia)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_INST_MIEL_CatLimites>(entity =>
        {
            entity.HasKey(e => e.iIdLimite);

            entity.HasOne(d => d.iIdSistemaNavigation).WithMany(p => p.PRONAT_INST_MIEL_CatLimites)
                .HasForeignKey(d => d.iIdSistema)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_INST_MIEL_CatLimites_PRONAT_INST_MIEL_CatTipoSistema");

            entity.HasOne(d => d.iIdTipoLimiteNavigation).WithMany(p => p.PRONAT_INST_MIEL_CatLimites)
                .HasForeignKey(d => d.iIdTipoLimite)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_INST_MIEL_CatLimites_PRONAT_INST_MIEL_CatTipoLimite");
        });

        modelBuilder.Entity<PRONAT_INST_MIEL_CatMaterialAhumador>(entity =>
        {
            entity.HasKey(e => e.iIdMaterial);

            entity.Property(e => e.cDescMaterial)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_INST_MIEL_CatPlaga>(entity =>
        {
            entity.HasKey(e => e.iIdPlaga);

            entity.Property(e => e.cDescPlaga)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_INST_MIEL_CatPracticasAgroecologicas>(entity =>
        {
            entity.HasKey(e => e.iIdPractica);

            entity.Property(e => e.cDescPractica)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.HasOne(d => d.iIdSistemaNavigation).WithMany(p => p.PRONAT_INST_MIEL_CatPracticasAgroecologicas)
                .HasForeignKey(d => d.iIdSistema)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_INST_MIEL_CatPracticasAgroecologicas_PRONAT_INST_MIEL_CatTipoSistema");
        });

        modelBuilder.Entity<PRONAT_INST_MIEL_CatPresenciaAgroquimicos>(entity =>
        {
            entity.HasKey(e => e.iIdPresenciaAgroquimicos);

            entity.Property(e => e.cDescPresenciaAgroquimicos)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_INST_MIEL_CatPrimerColonia>(entity =>
        {
            entity.HasKey(e => e.iIdPrimerColonia);

            entity.Property(e => e.cDescPrimerColonia)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_INST_MIEL_CatProductos>(entity =>
        {
            entity.HasKey(e => e.iIdProducto);

            entity.Property(e => e.cDescProducto)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.HasOne(d => d.iIdSistemaNavigation).WithMany(p => p.PRONAT_INST_MIEL_CatProductos)
                .HasForeignKey(d => d.iIdSistema)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_INST_MIEL_CatProductos_PRONAT_INST_MIEL_CatTipoSistema");
        });

        modelBuilder.Entity<PRONAT_INST_MIEL_CatRazaApis>(entity =>
        {
            entity.HasKey(e => e.iIdRaza);

            entity.Property(e => e.cDescRaza)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_INST_MIEL_CatServicios>(entity =>
        {
            entity.HasKey(e => e.iIdServicio);

            entity.Property(e => e.cDescServicio)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.HasOne(d => d.iIdSistemaNavigation).WithMany(p => p.PRONAT_INST_MIEL_CatServicios)
                .HasForeignKey(d => d.iIdSistema)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_INST_MIEL_CatServicios_PRONAT_INST_MIEL_CatTipoSistema");
        });

        modelBuilder.Entity<PRONAT_INST_MIEL_CatTipoCaja>(entity =>
        {
            entity.HasKey(e => e.iIdTipoCaja);

            entity.Property(e => e.cDescTipoCaja)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_INST_MIEL_CatTipoLimite>(entity =>
        {
            entity.HasKey(e => e.iIdTipoLimite);

            entity.Property(e => e.cDescTipoLimite)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_INST_MIEL_CatTipoMeliponario>(entity =>
        {
            entity.HasKey(e => e.iIdTipoMeliponario);

            entity.Property(e => e.cDescTipoMeliponario)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_INST_MIEL_CatTipoSistema>(entity =>
        {
            entity.HasKey(e => e.iIdTipoSistema);

            entity.Property(e => e.cDescTipoSistema)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_INST_MIEL_CatTratamientosDentro>(entity =>
        {
            entity.HasKey(e => e.iIdTratamientosDentro);

            entity.Property(e => e.cDescTratamientosDentro)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_INST_MIEL_CatTratamientosDentroCaja>(entity =>
        {
            entity.HasKey(e => e.iIdTratamientosDentro);

            entity.Property(e => e.cDescTratamientosDentro)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_INST_MIEL_CatTratamientosFuera>(entity =>
        {
            entity.HasKey(e => e.iIdTratamientosFuera);

            entity.Property(e => e.cDescTratamientosFuera)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_INST_MIEL_CatTratamientosFueraCaja>(entity =>
        {
            entity.HasKey(e => e.iIdTratamientosFuera);

            entity.Property(e => e.cDescTratamientosFuera)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_INST_MIEL_CatUbicacionMeliponario>(entity =>
        {
            entity.HasKey(e => e.iIdUbicacionMeliponario);

            entity.Property(e => e.cDescUbicacionMeliponario)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_InstrMielApisTratDentro>(entity =>
        {
            entity.HasKey(e => e.iIdInstMielApisDentroCaja);

            entity.HasOne(d => d.iIdInstrumentoMielApisNavigation).WithMany(p => p.PRONAT_InstrMielApisTratDentro)
                .HasForeignKey(d => d.iIdInstrumentoMielApis)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrMielApisTratDentro_PRONAT_InstrumentoMiel_Apis");

            entity.HasOne(d => d.iIdTratamientoDentroNavigation).WithMany(p => p.PRONAT_InstrMielApisTratDentro)
                .HasForeignKey(d => d.iIdTratamientoDentro)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrMielApisTratDentro_PRONAT_INST_MIEL_CatTratamientosDentro");
        });

        modelBuilder.Entity<PRONAT_InstrMielApisTratFuera>(entity =>
        {
            entity.HasKey(e => e.iIdInstMielApisFueraCaja);

            entity.HasOne(d => d.iIdInstrumentoMielApisNavigation).WithMany(p => p.PRONAT_InstrMielApisTratFuera)
                .HasForeignKey(d => d.iIdInstrumentoMielApis)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrMielApisTratFuera_PRONAT_InstrumentoMiel_Apis");

            entity.HasOne(d => d.iIdTratamientoFueraNavigation).WithMany(p => p.PRONAT_InstrMielApisTratFuera)
                .HasForeignKey(d => d.iIdTratamientoFuera)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrMielApisTratFuera_PRONAT_INST_MIEL_CatTratamientosFuera");
        });

        modelBuilder.Entity<PRONAT_InstrMielMeliTratDentro>(entity =>
        {
            entity.HasKey(e => e.iIdInstMielMeliDentroCaja);

            entity.HasOne(d => d.iIdInstrumentoMielMeliNavigation).WithMany(p => p.PRONAT_InstrMielMeliTratDentro)
                .HasForeignKey(d => d.iIdInstrumentoMielMeli)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrMielMeliTratDentro_PRONAT_InstrumentoMiel_Meliponina");

            entity.HasOne(d => d.iIdTratamientoDentroNavigation).WithMany(p => p.PRONAT_InstrMielMeliTratDentro)
                .HasForeignKey(d => d.iIdTratamientoDentro)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrMielMeliTratDentro_PRONAT_INST_MIEL_CatTratamientosDentroCaja");
        });

        modelBuilder.Entity<PRONAT_InstrMielMeliTratFuera>(entity =>
        {
            entity.HasKey(e => e.iIdInstMielMeliFueraCaja);

            entity.HasOne(d => d.iIdInstrumentoMielMeliNavigation).WithMany(p => p.PRONAT_InstrMielMeliTratFuera)
                .HasForeignKey(d => d.iIdInstrumentoMielMeli)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrMielMeliTratFuera_PRONAT_InstrumentoMiel_Meliponina");

            entity.HasOne(d => d.iIdTratamientoFueraNavigation).WithMany(p => p.PRONAT_InstrMielMeliTratFuera)
                .HasForeignKey(d => d.iIdTratamientoFuera)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrMielMeliTratFuera_PRONAT_INST_MIEL_CatTratamientosFueraCaja");
        });

        modelBuilder.Entity<PRONAT_InstrumentoAsignacion>(entity =>
        {
            entity.HasKey(e => e.iCveInstrumentoAsignacion).HasName("PK__PRONAT_A__E8B80937C521139A");

            entity.HasIndex(e => new { e.iCveProductor, e.iCveInstrumentoProgramacion }, "IXU_Asig_Prod_Prog_Activa")
                .IsUnique()
                .HasFilter("([bActivo]=(1))");

            entity.HasIndex(e => e.iCveProductor, "IX_IA_Productor");

            entity.HasIndex(e => new { e.iCveProductor, e.iCveInstrumentoProgramacion }, "IX_IA_Productor_Instrumento");

            entity.HasIndex(e => new { e.iCveProductor, e.iCveInstrumentoProgramacion }, "IX_InstrumentoAsignacion_Productor_Programacion").HasFillFactor(90);

            entity.HasIndex(e => new { e.iCveInstrumentoProgramacion, e.bActivo }, "IX_PRONAT_InstrumentoAsignacion_iCveInstrumentoProgramacion_bActivo");

            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.dFechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
            entity.Property(e => e.iCveCatEstatusAsignacion).HasDefaultValueSql("((1))");

            entity.HasOne(d => d.iCveInstrumentoProgramacionNavigation).WithMany(p => p.PRONAT_InstrumentoAsignacion)
                .HasForeignKey(d => d.iCveInstrumentoProgramacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AsigInst_Instrumento");

            entity.HasOne(d => d.iCveProductorNavigation).WithMany(p => p.PRONAT_InstrumentoAsignacion)
                .HasForeignKey(d => d.iCveProductor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AsigInst_Productor");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany(p => p.PRONAT_InstrumentoAsignacioniCveUsuarioRegistroNavigation)
                .HasForeignKey(d => d.iCveUsuarioRegistro)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AsigInst_UsrReg");

            entity.HasOne(d => d.iCveUsuarioUltimaActualizacionNavigation).WithMany(p => p.PRONAT_InstrumentoAsignacioniCveUsuarioUltimaActualizacionNavigation)
                .HasForeignKey(d => d.iCveUsuarioUltimaActualizacion)
                .HasConstraintName("FK_AsigInst_UsrAct");
        });

        modelBuilder.Entity<PRONAT_InstrumentoAsignacionCatEstatus>(entity =>
        {
            entity.HasKey(e => e.iCveCatEstatusAsignacion);

            entity.Property(e => e.cDescripcion)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_InstrumentoFrijol>(entity =>
        {
            entity.HasKey(e => e.iIdIntrumentoFrijol);

            entity.Property(e => e.cNombreComercial)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.dFechaCosecha).HasColumnType("datetime");
            entity.Property(e => e.dFechaSiembra).HasColumnType("datetime");

            entity.HasOne(d => d.iIdArregloSiembraNavigation).WithMany(p => p.PRONAT_InstrumentoFrijol)
                .HasForeignKey(d => d.iIdArregloSiembra)
                .HasConstraintName("FK_PRONAT_InstrumentoFrijol_PRONAT_CatArregloSiembra");

            entity.HasOne(d => d.iIdCategoriaSemillaNavigation).WithMany(p => p.PRONAT_InstrumentoFrijol)
                .HasForeignKey(d => d.iIdCategoriaSemilla)
                .HasConstraintName("FK_PRONAT_InstrumentoFrijol_PRONAT_CatCategoriaSemilla");

            entity.HasOne(d => d.iIdCicloAgricolaNavigation).WithMany(p => p.PRONAT_InstrumentoFrijol)
                .HasForeignKey(d => d.iIdCicloAgricola)
                .HasConstraintName("FK_PRONAT_InstrumentoFrijol_PRONAT_CatCicloAgricola");

            entity.HasOne(d => d.iIdColorSemillaNavigation).WithMany(p => p.PRONAT_InstrumentoFrijol)
                .HasForeignKey(d => d.iIdColorSemilla)
                .HasConstraintName("FK_PRONAT_InstrumentoFrijol_PRONAT_CatColorSemilla");

            entity.HasOne(d => d.iIdDestinoProduccion1Navigation).WithMany(p => p.PRONAT_InstrumentoFrijoliIdDestinoProduccion1Navigation)
                .HasForeignKey(d => d.iIdDestinoProduccion1)
                .HasConstraintName("FK_PRONAT_InstrumentoFrijol_PRONAT_CatDestinoProduccion1");

            entity.HasOne(d => d.iIdDestinoProduccion2Navigation).WithMany(p => p.PRONAT_InstrumentoFrijoliIdDestinoProduccion2Navigation)
                .HasForeignKey(d => d.iIdDestinoProduccion2)
                .HasConstraintName("FK_PRONAT_InstrumentoFrijol_PRONAT_CatDestinoProduccion2");

            entity.HasOne(d => d.iIdDestinoProduccion3Navigation).WithMany(p => p.PRONAT_InstrumentoFrijoliIdDestinoProduccion3Navigation)
                .HasForeignKey(d => d.iIdDestinoProduccion3)
                .HasConstraintName("FK_PRONAT_InstrumentoFrijol_PRONAT_CatDestinoProduccion3");

            entity.HasOne(d => d.iIdEspecieNavigation).WithMany(p => p.PRONAT_InstrumentoFrijol)
                .HasForeignKey(d => d.iIdEspecie)
                .HasConstraintName("FK_PRONAT_InstrumentoFrijol_PRONAT_CatEspecie");

            entity.HasOne(d => d.iIdHabitoCrecimientoNavigation).WithMany(p => p.PRONAT_InstrumentoFrijol)
                .HasForeignKey(d => d.iIdHabitoCrecimiento)
                .HasConstraintName("FK_PRONAT_InstrumentoFrijol_PRONAT_CatHabitoCrecimiento");

            entity.HasOne(d => d.iIdManejoNavigation).WithMany(p => p.PRONAT_InstrumentoFrijol)
                .HasForeignKey(d => d.iIdManejo)
                .HasConstraintName("FK_PRONAT_InstrumentoFrijol_PRONAT_CatManejo");

            entity.HasOne(d => d.iIdPorcentajeSiniestroNavigation).WithMany(p => p.PRONAT_InstrumentoFrijol)
                .HasForeignKey(d => d.iIdPorcentajeSiniestro)
                .HasConstraintName("FK_PRONAT_InstrumentoFrijol_PRONAT_CatPorcentajeSiniestro");

            entity.HasOne(d => d.iIdRegimenHidricoNavigation).WithMany(p => p.PRONAT_InstrumentoFrijol)
                .HasForeignKey(d => d.iIdRegimenHidrico)
                .HasConstraintName("FK_PRONAT_InstrumentoFrijol_PRONAT_CatRegimenHidricoFrijol");

            entity.HasOne(d => d.iIdSemillaNavigation).WithMany(p => p.PRONAT_InstrumentoFrijol)
                .HasForeignKey(d => d.iIdSemilla)
                .HasConstraintName("FK_PRONAT_InstrumentoFrijol_PRONAT_CatSemilla");

            entity.HasOne(d => d.iIdTexturaNavigation).WithMany(p => p.PRONAT_InstrumentoFrijol)
                .HasForeignKey(d => d.iIdTextura)
                .HasConstraintName("FK_PRONAT_InstrumentoFrijol_PRONAT_CatTextura");

            entity.HasOne(d => d.iIdVariedadSemillaNavigation).WithMany(p => p.PRONAT_InstrumentoFrijol)
                .HasForeignKey(d => d.iIdVariedadSemilla)
                .HasConstraintName("FK_PRONAT_InstrumentoFrijol_PRONAT_CatColorVariedadSemilla");
        });

        modelBuilder.Entity<PRONAT_InstrumentoFrijolTiposSiniestro>(entity =>
        {
            entity.HasKey(e => e.iIdIntrumentoFrijolTipoSiniestro);

            entity.HasOne(d => d.iIdIntrumentoFrijolNavigation).WithMany(p => p.PRONAT_InstrumentoFrijolTiposSiniestro)
                .HasForeignKey(d => d.iIdIntrumentoFrijol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoFrijolTiposSiniestro_PRONAT_InstrumentoFrijol");

            entity.HasOne(d => d.iIdTipoSiniestroNavigation).WithMany(p => p.PRONAT_InstrumentoFrijolTiposSiniestro)
                .HasForeignKey(d => d.iIdTipoSiniestro)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoFrijolTiposSiniestro_PRONAT_CatTipoSiniestro");
        });

        modelBuilder.Entity<PRONAT_InstrumentoLeche>(entity =>
        {
            entity.HasKey(e => e.iIdInstrumentoLeche);

            entity.Property(e => e.cEspecificarCanalComer).HasMaxLength(150);
            entity.Property(e => e.cNombreAsociacion).HasMaxLength(150);
            entity.Property(e => e.cOtraActividad).HasMaxLength(150);
            entity.Property(e => e.cOtraOrdenadora).HasMaxLength(150);
            entity.Property(e => e.dFechaCaptura).HasColumnType("datetime");

            entity.HasOne(d => d.iIdActividadExtraNavigation).WithMany(p => p.PRONAT_InstrumentoLeche)
                .HasForeignKey(d => d.iIdActividadExtra)
                .HasConstraintName("FK_PRONAT_InstrumentoLeche_PRONAT_CatActividadExtra");

            entity.HasOne(d => d.iIdAsociacionNavigation).WithMany(p => p.PRONAT_InstrumentoLeche)
                .HasForeignKey(d => d.iIdAsociacion)
                .HasConstraintName("FK_PRONAT_InstrumentoLeche_PRONAT_CatAsociacion");

            entity.HasOne(d => d.iIdBioinsumosNavigation).WithMany(p => p.PRONAT_InstrumentoLeche)
                .HasForeignKey(d => d.iIdBioinsumos)
                .HasConstraintName("FK_PRONAT_InstrumentoLeche_PRONAT_CatBioinsumos");

            entity.HasOne(d => d.iIdCampanasZoosanitariasNavigation).WithMany(p => p.PRONAT_InstrumentoLeche)
                .HasForeignKey(d => d.iIdCampanasZoosanitarias)
                .HasConstraintName("FK_PRONAT_InstrumentoLeche_PRONAT_CatCampanasZoosanitarias");

            entity.HasOne(d => d.iIdCanalComercializacionNavigation).WithMany(p => p.PRONAT_InstrumentoLeche)
                .HasForeignKey(d => d.iIdCanalComercializacion)
                .HasConstraintName("FK_PRONAT_InstrumentoLeche_PRONAT_CatCanalComercializacion");

            entity.HasOne(d => d.iIdClimaNavigation).WithMany(p => p.PRONAT_InstrumentoLeche)
                .HasForeignKey(d => d.iIdClima)
                .HasConstraintName("FK_PRONAT_InstrumentoLeche_PRONAT_CatClima");

            entity.HasOne(d => d.iIdFuenteAguaAgrNavigation).WithMany(p => p.PRONAT_InstrumentoLeche)
                .HasForeignKey(d => d.iIdFuenteAguaAgr)
                .HasConstraintName("FK_PRONAT_InstrumentoLeche_PRONAT_CatFuenteAguaAgr");

            entity.HasOne(d => d.iIdFuenteAguaGanNavigation).WithMany(p => p.PRONAT_InstrumentoLeche)
                .HasForeignKey(d => d.iIdFuenteAguaGan)
                .HasConstraintName("FK_PRONAT_InstrumentoLeche_PRONAT_CatFuenteAguaGan");

            entity.HasOne(d => d.iIdGeneroNavigation).WithMany(p => p.PRONAT_InstrumentoLeche)
                .HasForeignKey(d => d.iIdGenero)
                .HasConstraintName("FK_PRONAT_InstrumentoLeche_PRONAT_CatGenero");

            entity.HasOne(d => d.iIdIdentificacionAnimalesNavigation).WithMany(p => p.PRONAT_InstrumentoLeche)
                .HasForeignKey(d => d.iIdIdentificacionAnimales)
                .HasConstraintName("FK_PRONAT_InstrumentoLeche_PRONAT_CatIdentificacionAnimales");

            entity.HasOne(d => d.iIdMetodoReproduccionNavigation).WithMany(p => p.PRONAT_InstrumentoLeche)
                .HasForeignKey(d => d.iIdMetodoReproduccion)
                .HasConstraintName("FK_PRONAT_InstrumentoLeche_PRONAT_CatMetodoReproduccion");

            entity.HasOne(d => d.iIdOtrosIngresosNavigation).WithMany(p => p.PRONAT_InstrumentoLeche)
                .HasForeignKey(d => d.iIdOtrosIngresos)
                .HasConstraintName("FK_PRONAT_InstrumentoLeche_PRONAT_CatOtrosIngresos");

            entity.HasOne(d => d.iIdQuienInseminaNavigation).WithMany(p => p.PRONAT_InstrumentoLeche)
                .HasForeignKey(d => d.iIdQuienInsemina)
                .HasConstraintName("FK_PRONAT_InstrumentoLeche_PRONAT_CatQuienInsemina");

            entity.HasOne(d => d.iIdRazasHatoNavigation).WithMany(p => p.PRONAT_InstrumentoLeche)
                .HasForeignKey(d => d.iIdRazasHato)
                .HasConstraintName("FK_PRONAT_InstrumentoLeche_PRONAT_CatRazasHato");

            entity.HasOne(d => d.iIdRealizaEmpadreNavigation).WithMany(p => p.PRONAT_InstrumentoLeche)
                .HasForeignKey(d => d.iIdRealizaEmpadre)
                .HasConstraintName("FK_PRONAT_InstrumentoLeche_PRONAT_CatRealizaEmpadre");

            entity.HasOne(d => d.iIdRegimenAgrarioNavigation).WithMany(p => p.PRONAT_InstrumentoLeche)
                .HasForeignKey(d => d.iIdRegimenAgrario)
                .HasConstraintName("FK_PRONAT_InstrumentoLeche_PRONAT_CatRegimenAgrarioLeche");

            entity.HasOne(d => d.iIdRegimenPropiedadNavigation).WithMany(p => p.PRONAT_InstrumentoLeche)
                .HasForeignKey(d => d.iIdRegimenPropiedad)
                .HasConstraintName("FK_PRONAT_InstrumentoLeche_PRONAT_CatRegimenPropiedad");

            entity.HasOne(d => d.iIdSistemaAlimentacionNavigation).WithMany(p => p.PRONAT_InstrumentoLeche)
                .HasForeignKey(d => d.iIdSistemaAlimentacion)
                .HasConstraintName("FK_PRONAT_InstrumentoLeche_PRONAT_CatSistemaAlimentacion");

            entity.HasOne(d => d.iIdSistemaPastoreoNavigation).WithMany(p => p.PRONAT_InstrumentoLeche)
                .HasForeignKey(d => d.iIdSistemaPastoreo)
                .HasConstraintName("FK_PRONAT_InstrumentoLeche_PRONAT_CatSistemaPastoreo");

            entity.HasOne(d => d.iIdSistemaProductivoNavigation).WithMany(p => p.PRONAT_InstrumentoLeche)
                .HasForeignKey(d => d.iIdSistemaProductivo)
                .HasConstraintName("FK_PRONAT_InstrumentoLeche_PRONAT_CatSistemaProductivo");

            entity.HasOne(d => d.iIdTenenciaTanqueNavigation).WithMany(p => p.PRONAT_InstrumentoLeche)
                .HasForeignKey(d => d.iIdTenenciaTanque)
                .HasConstraintName("FK_PRONAT_InstrumentoLeche_PRONAT_CatTenenciaTanque");

            entity.HasOne(d => d.iIdTipoLecheNavigation).WithMany(p => p.PRONAT_InstrumentoLeche)
                .HasForeignKey(d => d.iIdTipoLeche)
                .HasConstraintName("FK_PRONAT_InstrumentoLeche_PRONAT_CatTipoLeche");

            entity.HasOne(d => d.iIdTipoOrdenaNavigation).WithMany(p => p.PRONAT_InstrumentoLeche)
                .HasForeignKey(d => d.iIdTipoOrdena)
                .HasConstraintName("FK_PRONAT_InstrumentoLeche_PRONAT_CatTipoOrdena");

            entity.HasOne(d => d.iIdTipoOrdenadoraNavigation).WithMany(p => p.PRONAT_InstrumentoLeche)
                .HasForeignKey(d => d.iIdTipoOrdenadora)
                .HasConstraintName("FK_PRONAT_InstrumentoLeche_PRONAT_CatTipoOrdenadora");
        });

        modelBuilder.Entity<PRONAT_InstrumentoLecheCausaDesecho>(entity =>
        {
            entity.HasKey(e => e.iIdInstrumentoLecheCausaDesecho);

            entity.HasOne(d => d.iIdCausaDesechoNavigation).WithMany(p => p.PRONAT_InstrumentoLecheCausaDesecho)
                .HasForeignKey(d => d.iIdCausaDesecho)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoLecheCausaDesecho_PRONAT_CatCausaDesecho");

            entity.HasOne(d => d.iIdInstrumentoLecheNavigation).WithMany(p => p.PRONAT_InstrumentoLecheCausaDesecho)
                .HasForeignKey(d => d.iIdInstrumentoLeche)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoLecheCausaDesecho_PRONAT_InstrumentoLeche");
        });

        modelBuilder.Entity<PRONAT_InstrumentoLecheDiagnosticoMastitis>(entity =>
        {
            entity.HasKey(e => e.iIdInstrumentoLecheDiagnosticoMastitis);

            entity.HasOne(d => d.iIdDiagnosticoMastitisNavigation).WithMany(p => p.PRONAT_InstrumentoLecheDiagnosticoMastitis)
                .HasForeignKey(d => d.iIdDiagnosticoMastitis)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoLecheDiagnosticoMastitis_PRONAT_CatDiagnosticoMastitis");

            entity.HasOne(d => d.iIdInstrumentoLecheNavigation).WithMany(p => p.PRONAT_InstrumentoLecheDiagnosticoMastitis)
                .HasForeignKey(d => d.iIdInstrumentoLeche)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoLecheDiagnosticoMastitis_PRONAT_InstrumentoLeche");
        });

        modelBuilder.Entity<PRONAT_InstrumentoLecheEnfermedadTrastorno>(entity =>
        {
            entity.HasKey(e => e.iIdInstrumentoLecheEnfermedadTrastorno);

            entity.HasOne(d => d.iIdEnfermedadTrastornoNavigation).WithMany(p => p.PRONAT_InstrumentoLecheEnfermedadTrastorno)
                .HasForeignKey(d => d.iIdEnfermedadTrastorno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoLecheEnfermedadTrastorno_PRONAT_CatEnfermedadTrastorno");

            entity.HasOne(d => d.iIdInstrumentoLecheNavigation).WithMany(p => p.PRONAT_InstrumentoLecheEnfermedadTrastorno)
                .HasForeignKey(d => d.iIdInstrumentoLeche)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoLecheEnfermedadTrastorno_PRONAT_InstrumentoLeche");
        });

        modelBuilder.Entity<PRONAT_InstrumentoLecheInfraestructura>(entity =>
        {
            entity.HasKey(e => e.iIdInstrumentoLecheInfraestructura);

            entity.HasOne(d => d.iIdInfraestructuraNavigation).WithMany(p => p.PRONAT_InstrumentoLecheInfraestructura)
                .HasForeignKey(d => d.iIdInfraestructura)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoLecheInfraestructura_PRONAT_CatInfraestructura");

            entity.HasOne(d => d.iIdInstrumentoLecheNavigation).WithMany(p => p.PRONAT_InstrumentoLecheInfraestructura)
                .HasForeignKey(d => d.iIdInstrumentoLeche)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoLecheInfraestructura_PRONAT_InstrumentoLeche");
        });

        modelBuilder.Entity<PRONAT_InstrumentoLechePracticaOrdena>(entity =>
        {
            entity.HasKey(e => e.iIdInstrumentoLechePracticaOrdena);

            entity.HasOne(d => d.iIdInstrumentoLecheNavigation).WithMany(p => p.PRONAT_InstrumentoLechePracticaOrdena)
                .HasForeignKey(d => d.iIdInstrumentoLeche)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoLechePracticaOrdena_PRONAT_InstrumentoLeche");

            entity.HasOne(d => d.iIdPracticaOrdenaNavigation).WithMany(p => p.PRONAT_InstrumentoLechePracticaOrdena)
                .HasForeignKey(d => d.iIdPracticaOrdena)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoLechePracticaOrdena_PRONAT_CatPracticaOrdena");
        });

        modelBuilder.Entity<PRONAT_InstrumentoLechePracticas>(entity =>
        {
            entity.HasKey(e => e.iIdIntrumentoLechePractica);

            entity.HasOne(d => d.iIdInstrumentoLecheNavigation).WithMany(p => p.PRONAT_InstrumentoLechePracticas)
                .HasForeignKey(d => d.iIdInstrumentoLeche)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoLechePracticas_PRONAT_InstrumentoLeche");

            entity.HasOne(d => d.iIdMesNavigation).WithMany(p => p.PRONAT_InstrumentoLechePracticas)
                .HasForeignKey(d => d.iIdMes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoLechePracticas_PRONAT_CatMeses");

            entity.HasOne(d => d.iIdPracticaNavigation).WithMany(p => p.PRONAT_InstrumentoLechePracticas)
                .HasForeignKey(d => d.iIdPractica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoLechePracticas_PRONAT_CatPracticasLeche");
        });

        modelBuilder.Entity<PRONAT_InstrumentoLecheProducto>(entity =>
        {
            entity.HasKey(e => e.iIdInstrumentoLecheProducto);

            entity.HasOne(d => d.iIdInstrumentoLecheNavigation).WithMany(p => p.PRONAT_InstrumentoLecheProducto)
                .HasForeignKey(d => d.iIdInstrumentoLeche)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoLecheProducto_PRONAT_InstrumentoLeche");

            entity.HasOne(d => d.iIdProductoNavigation).WithMany(p => p.PRONAT_InstrumentoLecheProducto)
                .HasForeignKey(d => d.iIdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoLecheProducto_PRONAT_CatProducto");
        });

        modelBuilder.Entity<PRONAT_InstrumentoLecheTipoRegistro>(entity =>
        {
            entity.HasKey(e => e.iIdInstrumentoLecheTipoRegistro);

            entity.HasOne(d => d.iIdInstrumentoLecheNavigation).WithMany(p => p.PRONAT_InstrumentoLecheTipoRegistro)
                .HasForeignKey(d => d.iIdInstrumentoLeche)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoLecheTipoRegistro_PRONAT_InstrumentoLeche");

            entity.HasOne(d => d.iIdTipoRegistroNavigation).WithMany(p => p.PRONAT_InstrumentoLecheTipoRegistro)
                .HasForeignKey(d => d.iIdTipoRegistro)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoLecheTipoRegistro_PRONAT_CatTipoRegistro");
        });

        modelBuilder.Entity<PRONAT_InstrumentoLecheTipoSuplementacion>(entity =>
        {
            entity.HasKey(e => e.iIdInstrumentoLecheTipoSuplementacion);

            entity.HasOne(d => d.iIdInstrumentoLecheNavigation).WithMany(p => p.PRONAT_InstrumentoLecheTipoSuplementacion)
                .HasForeignKey(d => d.iIdInstrumentoLeche)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoLecheTipoSuplementacion_PRONAT_InstrumentoLeche");

            entity.HasOne(d => d.iIdTipoSuplementacionNavigation).WithMany(p => p.PRONAT_InstrumentoLecheTipoSuplementacion)
                .HasForeignKey(d => d.iIdTipoSuplementacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoLecheTipoSuplementacion_PRONAT_CatTipoSuplementacion");
        });

        modelBuilder.Entity<PRONAT_InstrumentoMaiz>(entity =>
        {
            entity.HasKey(e => e.iIdIntrumentoMaiz);

            entity.Property(e => e.cNombreComercial)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cVariedad)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.dFechaCosecha).HasColumnType("datetime");
            entity.Property(e => e.dFechaSiembra).HasColumnType("datetime");

            entity.HasOne(d => d.iIdCicloAgricolaNavigation).WithMany(p => p.PRONAT_InstrumentoMaiz)
                .HasForeignKey(d => d.iIdCicloAgricola)
                .HasConstraintName("FK_PRONAT_InstrumentoMaiz_PRONAT_CatCicloAgricola");

            entity.HasOne(d => d.iIdColorSemillaNavigation).WithMany(p => p.PRONAT_InstrumentoMaiz)
                .HasForeignKey(d => d.iIdColorSemilla)
                .HasConstraintName("FK_PRONAT_InstrumentoMaiz_PRONAT_CatColorSemilla");

            entity.HasOne(d => d.iIdDestinoProduccion1Navigation).WithMany(p => p.PRONAT_InstrumentoMaiziIdDestinoProduccion1Navigation)
                .HasForeignKey(d => d.iIdDestinoProduccion1)
                .HasConstraintName("FK_PRONAT_InstrumentoMaiz_PRONAT_CatDestinoProduccion1");

            entity.HasOne(d => d.iIdDestinoProduccion2Navigation).WithMany(p => p.PRONAT_InstrumentoMaiziIdDestinoProduccion2Navigation)
                .HasForeignKey(d => d.iIdDestinoProduccion2)
                .HasConstraintName("FK_PRONAT_InstrumentoMaiz_PRONAT_CatDestinoProduccion2");

            entity.HasOne(d => d.iIdDestinoProduccion3Navigation).WithMany(p => p.PRONAT_InstrumentoMaiziIdDestinoProduccion3Navigation)
                .HasForeignKey(d => d.iIdDestinoProduccion3)
                .HasConstraintName("FK_PRONAT_InstrumentoMaiz_PRONAT_CatDestinoProduccion3");

            entity.HasOne(d => d.iIdPorcentajeSiniestroNavigation).WithMany(p => p.PRONAT_InstrumentoMaiz)
                .HasForeignKey(d => d.iIdPorcentajeSiniestro)
                .HasConstraintName("FK_PRONAT_InstrumentoMaiz_PRONAT_CatPorcentajeSiniestro");

            entity.HasOne(d => d.iIdRazaCultivoNavigation).WithMany(p => p.PRONAT_InstrumentoMaiz)
                .HasForeignKey(d => d.iIdRazaCultivo)
                .HasConstraintName("FK_PRONAT_InstrumentoMaiz_PRONAT_CatRazaCultivo");

            entity.HasOne(d => d.iIdRegimenHidricoInstNavigation).WithMany(p => p.PRONAT_InstrumentoMaiz)
                .HasForeignKey(d => d.iIdRegimenHidricoInst)
                .HasConstraintName("FK_PRONAT_InstrumentoMaiz_PRONAT_CatRegimenHidricoInst");

            entity.HasOne(d => d.iIdSemillaNavigation).WithMany(p => p.PRONAT_InstrumentoMaiz)
                .HasForeignKey(d => d.iIdSemilla)
                .HasConstraintName("FK_PRONAT_InstrumentoMaiz_PRONAT_CatSemilla");

            entity.HasOne(d => d.iIdTexturaNavigation).WithMany(p => p.PRONAT_InstrumentoMaiz)
                .HasForeignKey(d => d.iIdTextura)
                .HasConstraintName("FK_PRONAT_InstrumentoMaiz_PRONAT_CatTextura");
        });

        modelBuilder.Entity<PRONAT_InstrumentoMaizTiposSiniestro>(entity =>
        {
            entity.HasKey(e => e.iIdIntrumentoMaizTipoSiniestro);

            entity.HasOne(d => d.iIdIntrumentoMaizNavigation).WithMany(p => p.PRONAT_InstrumentoMaizTiposSiniestro)
                .HasForeignKey(d => d.iIdIntrumentoMaiz)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoMaizTiposSiniestro_PRONAT_InstrumentoMaiz");

            entity.HasOne(d => d.iIdTipoSiniestroNavigation).WithMany(p => p.PRONAT_InstrumentoMaizTiposSiniestro)
                .HasForeignKey(d => d.iIdTipoSiniestro)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoMaizTiposSiniestro_PRONAT_CatTipoSiniestro");
        });

        modelBuilder.Entity<PRONAT_InstrumentoMiel>(entity =>
        {
            entity.HasKey(e => e.iIdInstrumentoMiel);

            entity.Property(e => e.cJustificacionRendimiento)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PRONAT_InstrumentoMielApisMaterialAhumador>(entity =>
        {
            entity.HasKey(e => e.iIdInstrumentoMielApisMaterialAhumador);

            entity.HasOne(d => d.iIdInstrumentoMielApisNavigation).WithMany(p => p.PRONAT_InstrumentoMielApisMaterialAhumador)
                .HasForeignKey(d => d.iIdInstrumentoMielApis)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoMielApisMaterialAhumador_PRONAT_InstrumentoMiel_Apis");

            entity.HasOne(d => d.iIdMaterialNavigation).WithMany(p => p.PRONAT_InstrumentoMielApisMaterialAhumador)
                .HasForeignKey(d => d.iIdMaterial)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoMielApisMaterialAhumador_PRONAT_INST_MIEL_CatMaterialAhumador");
        });

        modelBuilder.Entity<PRONAT_InstrumentoMielApisPracticasAgroecologicas>(entity =>
        {
            entity.HasKey(e => e.iIdIntMielApiPractica);

            entity.HasOne(d => d.iIdIntMielApiNavigation).WithMany(p => p.PRONAT_InstrumentoMielApisPracticasAgroecologicas)
                .HasForeignKey(d => d.iIdIntMielApi)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoMielApisPracticasAgroecologicas_PRONAT_InstrumentoMiel_Apis");

            entity.HasOne(d => d.iIdPracticaNavigation).WithMany(p => p.PRONAT_InstrumentoMielApisPracticasAgroecologicas)
                .HasForeignKey(d => d.iIdPractica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoMielApisPracticasAgroecologicas_PRONAT_INST_MIEL_CatPracticasAgroecologicas");
        });

        modelBuilder.Entity<PRONAT_InstrumentoMielMeliponinaEspecie>(entity =>
        {
            entity.HasKey(e => e.iIdMielMeliponinaEspecie);

            entity.Property(e => e.cNombreEspecie)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.cTipoCaja)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.HasOne(d => d.iIdCajaNavigation).WithMany(p => p.PRONAT_InstrumentoMielMeliponinaEspecie)
                .HasForeignKey(d => d.iIdCaja)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoMielMeliponinaEspecie_PRONAT_INST_MIEL_CatTipoCaja");

            entity.HasOne(d => d.iIdEspecieNavigation).WithMany(p => p.PRONAT_InstrumentoMielMeliponinaEspecie)
                .HasForeignKey(d => d.iIdEspecie)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoMielMeliponinaEspecie_PRONAT_INST_MIEL_CatEspeciesMeliponinos");

            entity.HasOne(d => d.iIdMielMeliponinaNavigation).WithMany(p => p.PRONAT_InstrumentoMielMeliponinaEspecie)
                .HasForeignKey(d => d.iIdMielMeliponina)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoMielMeliponinaEspecie_PRONAT_InstrumentoMiel_Meliponina");

            entity.HasOne(d => d.iIdPrimerColoniaNavigation).WithMany(p => p.PRONAT_InstrumentoMielMeliponinaEspecie)
                .HasForeignKey(d => d.iIdPrimerColonia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoMielMeliponinaEspecie_PRONAT_INST_MIEL_CatPrimerColonia");
        });

        modelBuilder.Entity<PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas>(entity =>
        {
            entity.HasKey(e => e.iIdIntMielMeliponinaPractica);

            entity.HasOne(d => d.iIdIntMielMeliponinaNavigation).WithMany(p => p.PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas)
                .HasForeignKey(d => d.iIdIntMielMeliponina)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas_PRONAT_InstrumentoMiel_Meliponina");

            entity.HasOne(d => d.iIdPracticaNavigation).WithMany(p => p.PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas)
                .HasForeignKey(d => d.iIdPractica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas_PRONAT_INST_MIEL_CatPracticasAgroecologicas");
        });

        modelBuilder.Entity<PRONAT_InstrumentoMielProductos>(entity =>
        {
            entity.HasKey(e => e.iIdInstrumentoMielProducto);

            entity.HasOne(d => d.iIdInstrumentoMielNavigation).WithMany(p => p.PRONAT_InstrumentoMielProductos)
                .HasForeignKey(d => d.iIdInstrumentoMiel)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoMielProductos_PRONAT_InstrumentoMiel");

            entity.HasOne(d => d.iIdProductoNavigation).WithMany(p => p.PRONAT_InstrumentoMielProductos)
                .HasForeignKey(d => d.iIdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoMielProductos_PRONAT_INST_MIEL_CatProductos");
        });

        modelBuilder.Entity<PRONAT_InstrumentoMielServicios>(entity =>
        {
            entity.HasKey(e => e.iIdInstrumentoMielServicio);

            entity.HasOne(d => d.iIdInstrumentoMielNavigation).WithMany(p => p.PRONAT_InstrumentoMielServicios)
                .HasForeignKey(d => d.iIdInstrumentoMiel)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoMielServicios_PRONAT_InstrumentoMiel");

            entity.HasOne(d => d.iIdServicioNavigation).WithMany(p => p.PRONAT_InstrumentoMielServicios)
                .HasForeignKey(d => d.iIdServicio)
                .HasConstraintName("FK_PRONAT_InstrumentoMielServicios_PRONAT_INST_MIEL_CatServicios");
        });

        modelBuilder.Entity<PRONAT_InstrumentoMiel_Apis>(entity =>
        {
            entity.HasKey(e => e.iIdIntMielApi).HasName("PK_PRONAT_InstrumentoMiel_Apis_1");

            entity.HasOne(d => d.iIdIncrementoColoniaNavigation).WithMany(p => p.PRONAT_InstrumentoMiel_Apis)
                .HasForeignKey(d => d.iIdIncrementoColonia)
                .HasConstraintName("FK_PRONAT_InstrumentoMiel_Apis_PRONAT_INST_MIEL_CatIncrementoColonia");

            entity.HasOne(d => d.iIdInstrumentoMielNavigation).WithMany(p => p.PRONAT_InstrumentoMiel_Apis)
                .HasForeignKey(d => d.iIdInstrumentoMiel)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoMiel_Apis_PRONAT_InstrumentoMiel");

            entity.HasOne(d => d.iIdPresenciaAgroquimicosNavigation).WithMany(p => p.PRONAT_InstrumentoMiel_Apis)
                .HasForeignKey(d => d.iIdPresenciaAgroquimicos)
                .HasConstraintName("FK_PRONAT_InstrumentoMiel_Apis_PRONAT_INST_MIEL_CatPresenciaAgroquimicos");

            entity.HasOne(d => d.iIdRazaNavigation).WithMany(p => p.PRONAT_InstrumentoMiel_Apis)
                .HasForeignKey(d => d.iIdRaza)
                .HasConstraintName("FK_PRONAT_InstrumentoMiel_Apis_PRONAT_INST_MIEL_CatRazaApis");

            entity.HasOne(d => d.iIdTratamientosDentroNavigation).WithMany(p => p.PRONAT_InstrumentoMiel_Apis)
                .HasForeignKey(d => d.iIdTratamientosDentro)
                .HasConstraintName("FK_PRONAT_InstrumentoMiel_Apis_PRONAT_INST_MIEL_CatTratamientosDentro");

            entity.HasOne(d => d.iIdTratamientosFueraNavigation).WithMany(p => p.PRONAT_InstrumentoMiel_Apis)
                .HasForeignKey(d => d.iIdTratamientosFuera)
                .HasConstraintName("FK_PRONAT_InstrumentoMiel_Apis_PRONAT_INST_MIEL_CatTratamientosFuera");
        });

        modelBuilder.Entity<PRONAT_InstrumentoMiel_Meliponina>(entity =>
        {
            entity.HasKey(e => e.iIdInstMielMeliponina);

            entity.HasOne(d => d.iIdIncrementaColoniaNavigation).WithMany(p => p.PRONAT_InstrumentoMiel_Meliponina)
                .HasForeignKey(d => d.iIdIncrementaColonia)
                .HasConstraintName("FK_PRONAT_InstrumentoMiel_Meliponina_PRONAT_INST_MIEL_CatIncrementoColoniaMeliponina");

            entity.HasOne(d => d.iIdInstrumentoMielNavigation).WithMany(p => p.PRONAT_InstrumentoMiel_Meliponina)
                .HasForeignKey(d => d.iIdInstrumentoMiel)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_InstrumentoMiel_Meliponina_PRONAT_InstrumentoMiel");

            entity.HasOne(d => d.iIdPlagaNavigation).WithMany(p => p.PRONAT_InstrumentoMiel_Meliponina)
                .HasForeignKey(d => d.iIdPlaga)
                .HasConstraintName("FK_PRONAT_InstrumentoMiel_Meliponina_PRONAT_INST_MIEL_CatPlaga");

            entity.HasOne(d => d.iIdPresenciaAgroquimicoNavigation).WithMany(p => p.PRONAT_InstrumentoMiel_Meliponina)
                .HasForeignKey(d => d.iIdPresenciaAgroquimico)
                .HasConstraintName("FK_PRONAT_InstrumentoMiel_Meliponina_PRONAT_INST_MIEL_CatPresenciaAgroquimicos");

            entity.HasOne(d => d.iIdTipoMeliponarioNavigation).WithMany(p => p.PRONAT_InstrumentoMiel_Meliponina)
                .HasForeignKey(d => d.iIdTipoMeliponario)
                .HasConstraintName("FK_PRONAT_InstrumentoMiel_Meliponina_PRONAT_INST_MIEL_CatTipoMeliponario");

            entity.HasOne(d => d.iIdTratamientoDentroNavigation).WithMany(p => p.PRONAT_InstrumentoMiel_Meliponina)
                .HasForeignKey(d => d.iIdTratamientoDentro)
                .HasConstraintName("FK_PRONAT_InstrumentoMiel_Meliponina_PRONAT_INST_MIEL_CatTratamientosDentroCaja");

            entity.HasOne(d => d.iIdTratamientoFueraNavigation).WithMany(p => p.PRONAT_InstrumentoMiel_Meliponina)
                .HasForeignKey(d => d.iIdTratamientoFuera)
                .HasConstraintName("FK_PRONAT_InstrumentoMiel_Meliponina_PRONAT_INST_MIEL_CatTratamientosFueraCaja");

            entity.HasOne(d => d.iIdUbicacionMeliponarioNavigation).WithMany(p => p.PRONAT_InstrumentoMiel_Meliponina)
                .HasForeignKey(d => d.iIdUbicacionMeliponario)
                .HasConstraintName("FK_PRONAT_InstrumentoMiel_Meliponina_PRONAT_INST_MIEL_CatUbicacionMeliponario");
        });

        modelBuilder.Entity<PRONAT_InstrumentoProgramacion>(entity =>
        {
            entity.HasKey(e => e.iCveInstrumentoProgramacion).HasName("PK__PRONAT_I__866283DA8C1114BF");

            entity.HasIndex(e => new { e.bActivo, e.iCveInstrumentoProgramacion }, "IX_IProg_Activo");

            entity.HasIndex(e => new { e.bActivo, e.iCveInstrumentoProgramacion }, "IX_InstrumentoProgramacion_Activos").HasFillFactor(90);

            entity.Property(e => e.bActivo)
                .IsRequired()
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.dFechaLimiteCaptura).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany(p => p.PRONAT_InstrumentoProgramacioniCveUsuarioRegistroNavigation)
                .HasForeignKey(d => d.iCveUsuarioRegistro)
                .HasConstraintName("FK_PRONAT_Instrumento_UsrReg");

            entity.HasOne(d => d.iCveUsuarioUltimaActualizacionNavigation).WithMany(p => p.PRONAT_InstrumentoProgramacioniCveUsuarioUltimaActualizacionNavigation)
                .HasForeignKey(d => d.iCveUsuarioUltimaActualizacion)
                .HasConstraintName("FK_PRONAT_Instrumento_UsrAct");
        });

        modelBuilder.Entity<PRONAT_LaboresFrijol>(entity =>
        {
            entity.HasKey(e => e.iIdLabor);

            entity.HasOne(d => d.iIdEtapaNavigation).WithMany(p => p.PRONAT_LaboresFrijol)
                .HasForeignKey(d => d.iIdEtapa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_LaboresFrijol_PRONAT_CatEtapaFrijol");
        });

        modelBuilder.Entity<PRONAT_LaboresMaiz>(entity =>
        {
            entity.HasKey(e => e.iIdLabor);

            entity.HasOne(d => d.iIdEtapaNavigation).WithMany(p => p.PRONAT_LaboresMaiz)
                .HasForeignKey(d => d.iIdEtapa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_LaboresMaiz_PRONAT_CatEtapa");
        });

        modelBuilder.Entity<PRONAT_Predio>(entity =>
        {
            entity.HasKey(e => e.iCvePredio);

            entity.HasIndex(e => new { e.iCveEntidadFederativa, e.iCveEstatusOperacion }, "IX_PRONAT_Predio_iCveEntidadFederativa_iCveEstatusOperacion");

            entity.HasIndex(e => e.iCveEstatusOperacion, "IX_PRONAT_Predio_iCveEstatusOperacion");

            entity.HasIndex(e => new { e.fLatitud, e.fLongitud }, "IX_Predio_LatLon").HasFillFactor(90);

            entity.HasIndex(e => new { e.iCvePredio, e.iCveEstatusOperacion }, "IX_Predio_Status");

            entity.Property(e => e.cLocalidad_Comunidad).HasMaxLength(100);
            entity.Property(e => e.cTelefono).HasMaxLength(18);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveCategoriaCultivoNavigation).WithMany(p => p.PRONAT_Predio)
                .HasForeignKey(d => d.iCveCategoriaCultivo)
                .HasConstraintName("FK_PRONAT_Predio_PRONAT_CatCategoriaCultivo");

            entity.HasOne(d => d.iCveCultivoSistemaNavigation).WithMany(p => p.PRONAT_Predio)
                .HasForeignKey(d => d.iCveCultivoSistema)
                .HasConstraintName("FK_PRONAT_Predio_PRONAT_CatCultivoSistema1");

            entity.HasOne(d => d.iCveEntidadFederativaNavigation).WithMany(p => p.PRONAT_Predio)
                .HasForeignKey(d => d.iCveEntidadFederativa)
                .HasConstraintName("FK_PRONAT_Predio_CatEntidadFederativa");

            entity.HasOne(d => d.iCveEstatusOperacionNavigation).WithMany(p => p.PRONAT_Predio)
                .HasForeignKey(d => d.iCveEstatusOperacion)
                .HasConstraintName("FK_PRONAT_Predio_PRONAT_CatEstatusOperacion1");

            entity.HasOne(d => d.iCveRegimenHidricoNavigation).WithMany(p => p.PRONAT_Predio)
                .HasForeignKey(d => d.iCveRegimenHidrico)
                .HasConstraintName("FK_PRONAT_Predio_PRONAT_CatRegimenHidrico1");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany(p => p.PRONAT_PredioiCveUsuarioRegistroNavigation)
                .HasForeignKey(d => d.iCveUsuarioRegistro)
                .HasConstraintName("FK_PRONAT_Predio_MIG_Usuarios2");

            entity.HasOne(d => d.iCveUsuarioUltimaActualizacionNavigation).WithMany(p => p.PRONAT_PredioiCveUsuarioUltimaActualizacionNavigation)
                .HasForeignKey(d => d.iCveUsuarioUltimaActualizacion)
                .HasConstraintName("FK_PRONAT_Predio_MIG_Usuarios3");

            entity.HasOne(d => d.iCve).WithMany(p => p.PRONAT_Predio)
                .HasForeignKey(d => new { d.iCveEntidadFederativa, d.iCveMunicipio })
                .HasConstraintName("FK_PRONAT_Predio_CatMunicipio1");
        });

        modelBuilder.Entity<PRONAT_Productor>(entity =>
        {
            entity.HasKey(e => e.iCveProductor).HasName("PK__PRONAT_P__C3DA8086074CD82B");

            entity.HasIndex(e => new { e.iCveEntidadFederativa, e.iCveEstatusOperacion }, "IX_PRONAT_Productor_EntidadEstatus").HasFillFactor(90);

            entity.HasIndex(e => e.iCveEstatusOperacion, "IX_PRONAT_Productor_Estatus").HasFillFactor(90);

            entity.HasIndex(e => new { e.iCveEstatusOperacion, e.iCveEntidadFederativa, e.iCveCultivoSistema }, "IX_Productor_Activos_Filtros").HasFillFactor(90);

            entity.HasIndex(e => e.cCURP, "IX_Productor_CURP").HasFillFactor(90);

            entity.HasIndex(e => new { e.iCveEstatusOperacion, e.iCveEntidadFederativa }, "IX_Productor_Estatus_Entidad");

            entity.HasIndex(e => e.iCveEstatusOperacion, "IX_Productor_Estatus_Filtros_Covering").HasFillFactor(90);

            entity.Property(e => e.cCURP)
                .HasMaxLength(18)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cLocalidad_Comunidad).HasMaxLength(100);
            entity.Property(e => e.cNombre).HasMaxLength(100);
            entity.Property(e => e.cPrimerApellido).HasMaxLength(100);
            entity.Property(e => e.cRFC).HasMaxLength(13);
            entity.Property(e => e.cSegundoApellido).HasMaxLength(100);
            entity.Property(e => e.cSexo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.dFechaBaja).HasColumnType("datetime");
            entity.Property(e => e.dFechaInicio).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveEntidadFederativaNavigation).WithMany(p => p.PRONAT_ProductoriCveEntidadFederativaNavigation)
                .HasForeignKey(d => d.iCveEntidadFederativa)
                .HasConstraintName("FK_PRONAT_Productor_CatEntidadFederativa");

            entity.HasOne(d => d.iCveEntidadFederativa_PartNavigation).WithMany(p => p.PRONAT_ProductoriCveEntidadFederativa_PartNavigation)
                .HasForeignKey(d => d.iCveEntidadFederativa_Part)
                .HasConstraintName("FK_PRONAT_Productor_CatEntidadFederativa1");

            entity.HasOne(d => d.iCveEstatusOperacionNavigation).WithMany(p => p.PRONAT_Productor)
                .HasForeignKey(d => d.iCveEstatusOperacion)
                .HasConstraintName("FK_PRONAT_Productor_PRONAT_CatEstatusOperacion");

            entity.HasOne(d => d.iCveGrupoIndigenaNavigation).WithMany(p => p.PRONAT_Productor)
                .HasForeignKey(d => d.iCveGrupoIndigena)
                .HasConstraintName("FK_PRONAT_Productor_PRONAT_CatGrupoIndigena1");

            entity.HasOne(d => d.iCveLenguaIndigenaNavigation).WithMany(p => p.PRONAT_Productor)
                .HasForeignKey(d => d.iCveLenguaIndigena)
                .HasConstraintName("FK_PRONAT_Productor_PRONAT_CatLenguaIndigena1");

            entity.HasOne(d => d.iCveRegimenAgrarioNavigation).WithMany(p => p.PRONAT_Productor)
                .HasForeignKey(d => d.iCveRegimenAgrario)
                .HasConstraintName("FK_PRONAT_Productor_PRONAT_CatRegimenAgrario");

            entity.HasOne(d => d.iCveTipoComercializacionNavigation).WithMany(p => p.PRONAT_Productor)
                .HasForeignKey(d => d.iCveTipoComercializacion)
                .HasConstraintName("FK_PRONAT_Productor_PRONAT_CatTipoComercializacion");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany(p => p.PRONAT_ProductoriCveUsuarioRegistroNavigation)
                .HasForeignKey(d => d.iCveUsuarioRegistro)
                .HasConstraintName("FK_PRONAT_Productor_MIG_Usuarios");

            entity.HasOne(d => d.iCveUsuarioUltimaActualizacionNavigation).WithMany(p => p.PRONAT_ProductoriCveUsuarioUltimaActualizacionNavigation)
                .HasForeignKey(d => d.iCveUsuarioUltimaActualizacion)
                .HasConstraintName("FK_PRONAT_Productor_MIG_Usuarios1");

            entity.HasOne(d => d.iCve).WithMany(p => p.PRONAT_ProductoriCve)
                .HasForeignKey(d => new { d.iCveEntidadFederativa, d.iCveMunicipio })
                .HasConstraintName("FK_PRONAT_Productor_CatMunicipio");

            entity.HasOne(d => d.iCveNavigation).WithMany(p => p.PRONAT_ProductoriCveNavigation)
                .HasForeignKey(d => new { d.iCveEntidadFederativa_Part, d.iCveMunicipio_Part })
                .HasConstraintName("FK_PRONAT_Productor_CatMunicipio1");
        });

        modelBuilder.Entity<PRONAT_Productor_Predio>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.HasIndex(e => new { e.iCveProductor, e.iCvePredio, e.bActivo }, "IX_ProdPred_iCveProductor");

            entity.HasIndex(e => e.iCveProductor, "UQ_PRONAT_Productor_Predio_Activo")
                .IsUnique()
                .HasFilter("([bActivo]=(1))")
                .HasFillFactor(95);

            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCvePredioNavigation).WithMany(p => p.PRONAT_Productor_Predio)
                .HasForeignKey(d => d.iCvePredio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_Productor_Predio_PRONAT_Predio");

            entity.HasOne(d => d.iCveProductorNavigation).WithOne(p => p.PRONAT_Productor_Predio)
                .HasForeignKey<PRONAT_Productor_Predio>(d => d.iCveProductor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_Productor_Predio_PRONAT_Productor");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany(p => p.PRONAT_Productor_PredioiCveUsuarioRegistroNavigation)
                .HasForeignKey(d => d.iCveUsuarioRegistro)
                .HasConstraintName("FK_PRONAT_Productor_Predio_MIG_Usuarios2");

            entity.HasOne(d => d.iCveUsuarioUltimaActualizacionNavigation).WithMany(p => p.PRONAT_Productor_PredioiCveUsuarioUltimaActualizacionNavigation)
                .HasForeignKey(d => d.iCveUsuarioUltimaActualizacion)
                .HasConstraintName("FK_PRONAT_Productor_Predio_MIG_Usuarios3");
        });

        modelBuilder.Entity<PRONAT_Productor_Programas>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.HasIndex(e => e.iCveProductor, "IX_PRONAT_Productor_Programas_iCveProductor");

            entity.HasIndex(e => new { e.iCveProductor, e.iCveProgramaPertenencia, e.bActivo }, "IX_PRONAT_Productor_Programas_iCveProductor_iCveProgramaPertenencia_bActivo");

            entity.HasIndex(e => new { e.iCveProductor, e.iCveProgramaPertenencia, e.bActivo, e.iCveRegistro, e.dFechaFin }, "IX_PRONAT_Productor_Programas_iCveProductor_iCveProgramaPertenencia_bActivo_iCveRegistro_dFechaFin");

            entity.Property(e => e.dFechaFin).HasColumnType("datetime");
            entity.Property(e => e.dFechaInicio).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveProductorNavigation).WithMany(p => p.PRONAT_Productor_Programas)
                .HasForeignKey(d => d.iCveProductor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_Productor_Programas_PRONAT_Productor1");

            entity.HasOne(d => d.iCveProgramaPertenenciaNavigation).WithMany(p => p.PRONAT_Productor_Programas)
                .HasForeignKey(d => d.iCveProgramaPertenencia)
                .HasConstraintName("FK_PRONAT_Productor_Programas_PRONAT_CatProgramaPertenencia");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany(p => p.PRONAT_Productor_ProgramasiCveUsuarioRegistroNavigation)
                .HasForeignKey(d => d.iCveUsuarioRegistro)
                .HasConstraintName("FK_PRONAT_Productor_Programas_MIG_Usuarios2");

            entity.HasOne(d => d.iCveUsuarioUltimaActualizacionNavigation).WithMany(p => p.PRONAT_Productor_ProgramasiCveUsuarioUltimaActualizacionNavigation)
                .HasForeignKey(d => d.iCveUsuarioUltimaActualizacion)
                .HasConstraintName("FK_PRONAT_Productor_Programas_MIG_Usuarios3");
        });

        modelBuilder.Entity<PRONAT_Productor_Transicion>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<PRONAT_Productor_Verificacion>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.HasIndex(e => e.iCveProductor, "IX_PRONAT_Productor_Verificacion_Covering");

            entity.HasIndex(e => e.iCveProductor, "IX_PRONAT_Productor_Verificacion_iCveProductor");

            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");

            entity.HasOne(d => d.iCveProductorNavigation).WithMany(p => p.PRONAT_Productor_Verificacion)
                .HasForeignKey(d => d.iCveProductor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_Productor_Verificacion_PRONAT_Productor");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany(p => p.PRONAT_Productor_Verificacion)
                .HasForeignKey(d => d.iCveUsuarioRegistro)
                .HasConstraintName("FK_PRONAT_Productor_Verificacion_MIG_Usuarios1");
        });

        modelBuilder.Entity<PRONAT_Tecnico>(entity =>
        {
            entity.HasKey(e => e.iCveTecnico);

            entity.HasIndex(e => e.iCveEstatusOperacion, "IX_PRONAT_Tecnico_Estatus");

            entity.HasIndex(e => new { e.iCveEstatusOperacion, e.iCveTecnico }, "IX_PRONAT_Tecnico_Estatus_Covering");

            entity.HasIndex(e => new { e.iCveEntidadFederativa, e.iCveTecnico }, "IX_PRONAT_Tecnico_Filtros");

            entity.HasIndex(e => new { e.iCveEstatusOperacion, e.iCveTecnico }, "IX_Tecnico_Activos").HasFillFactor(90);

            entity.Property(e => e.cCURP)
                .HasMaxLength(18)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cEmail).HasMaxLength(100);
            entity.Property(e => e.cLocalidad).HasMaxLength(200);
            entity.Property(e => e.cNombre)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cPrimerApellido)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cSegundoApellido)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cTelefono).HasMaxLength(20);
            entity.Property(e => e.dFechaIngreso).HasColumnType("date");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveCategoriaCultivoNavigation).WithMany(p => p.PRONAT_Tecnico)
                .HasForeignKey(d => d.iCveCategoriaCultivo)
                .HasConstraintName("FK_PRONAT_Tecnico_PRONAT_CatCategoriaCultivo");

            entity.HasOne(d => d.iCveCultivoSistemaNavigation).WithMany(p => p.PRONAT_Tecnico)
                .HasForeignKey(d => d.iCveCultivoSistema)
                .HasConstraintName("FK_PRONAT_Tecnico_PRONAT_CatCultivoSistema");

            entity.HasOne(d => d.iCveEntidadFederativaNavigation).WithMany(p => p.PRONAT_Tecnico)
                .HasForeignKey(d => d.iCveEntidadFederativa)
                .HasConstraintName("FK_PRONAT_Tecnico_CatEntidadFederativa");

            entity.HasOne(d => d.iCveEstatusOperacionNavigation).WithMany(p => p.PRONAT_Tecnico)
                .HasForeignKey(d => d.iCveEstatusOperacion)
                .HasConstraintName("FK_PRONAT_Tecnico_PRONAT_CatEstatusOperacion");

            entity.HasOne(d => d.iCveGrupoIndigenaNavigation).WithMany(p => p.PRONAT_Tecnico)
                .HasForeignKey(d => d.iCveGrupoIndigena)
                .HasConstraintName("FK_PRONAT_Tecnico_PRONAT_CatGrupoIndigena");

            entity.HasOne(d => d.iCveLenguaIndigenaNavigation).WithMany(p => p.PRONAT_Tecnico)
                .HasForeignKey(d => d.iCveLenguaIndigena)
                .HasConstraintName("FK_PRONAT_Tecnico_PRONAT_CatLenguaIndigena");

            entity.HasOne(d => d.iCvePerfilAcademicoNavigation).WithMany(p => p.PRONAT_Tecnico)
                .HasForeignKey(d => d.iCvePerfilAcademico)
                .HasConstraintName("FK_PRONAT_Tecnico_Cat_PerfilAcademico");

            entity.HasOne(d => d.iCveTecnicoCargoNavigation).WithMany(p => p.PRONAT_Tecnico)
                .HasForeignKey(d => d.iCveTecnicoCargo)
                .HasConstraintName("FK_PRONAT_Tecnico_PRONAT_CatCargoTecnico");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany(p => p.PRONAT_TecnicoiCveUsuarioRegistroNavigation)
                .HasForeignKey(d => d.iCveUsuarioRegistro)
                .HasConstraintName("FK_PRONAT_Tecnico_MIG_Usuarios");

            entity.HasOne(d => d.iCveUsuarioUltimaActualizacionNavigation).WithMany(p => p.PRONAT_TecnicoiCveUsuarioUltimaActualizacionNavigation)
                .HasForeignKey(d => d.iCveUsuarioUltimaActualizacion)
                .HasConstraintName("FK_PRONAT_Tecnico_MIG_Usuarios1");

            entity.HasOne(d => d.iCve).WithMany(p => p.PRONAT_Tecnico)
                .HasForeignKey(d => new { d.iCveEntidadFederativa, d.iCveMunicipio })
                .HasConstraintName("FK_PRONAT_Tecnico_CatMunicipio");
        });

        modelBuilder.Entity<PRONAT_Tecnico_CultivosSecundarios>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro).HasName("PK_PRONAT_PRONAT_Tecnico_CultivosSecundarios");

            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveTecnicoNavigation).WithMany(p => p.PRONAT_Tecnico_CultivosSecundarios)
                .HasForeignKey(d => d.iCveTecnico)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TecCult_Tecnico");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany(p => p.PRONAT_Tecnico_CultivosSecundariosiCveUsuarioRegistroNavigation)
                .HasForeignKey(d => d.iCveUsuarioRegistro)
                .HasConstraintName("FK_TecCult_MIG_Usuarios_Registro");

            entity.HasOne(d => d.iCveUsuarioUltimaActualizacionNavigation).WithMany(p => p.PRONAT_Tecnico_CultivosSecundariosiCveUsuarioUltimaActualizacionNavigation)
                .HasForeignKey(d => d.iCveUsuarioUltimaActualizacion)
                .HasConstraintName("FK_TecCult_MIG_Usuarios_Actualizacion");
        });

        modelBuilder.Entity<PRONAT_Tecnico_ECA>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.HasIndex(e => e.iCveTecnico, "IX_PRONAT_Tecnico_ECA_iCveTecnico").HasFilter("([bActivo]=(1))");

            entity.HasIndex(e => new { e.iCveTecnico, e.iCveECA }, "UQ_PRONAT_Tecnico_ECA_Activo")
                .IsUnique()
                .HasFilter("([bActivo]=(1))")
                .HasFillFactor(95);

            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveECANavigation).WithMany(p => p.PRONAT_Tecnico_ECA)
                .HasForeignKey(d => d.iCveECA)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_Tecnico_ECA_PRONAT_ECA1");

            entity.HasOne(d => d.iCveTecnicoNavigation).WithMany(p => p.PRONAT_Tecnico_ECA)
                .HasForeignKey(d => d.iCveTecnico)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_Tecnico_ECA_PRONAT_Tecnico1");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany(p => p.PRONAT_Tecnico_ECAiCveUsuarioRegistroNavigation)
                .HasForeignKey(d => d.iCveUsuarioRegistro)
                .HasConstraintName("FK_PRONAT_Tecnico_ECA_MIG_Usuarios2");

            entity.HasOne(d => d.iCveUsuarioUltimaActualizacionNavigation).WithMany(p => p.PRONAT_Tecnico_ECAiCveUsuarioUltimaActualizacionNavigation)
                .HasForeignKey(d => d.iCveUsuarioUltimaActualizacion)
                .HasConstraintName("FK_PRONAT_Tecnico_ECA_MIG_Usuarios3");
        });

        modelBuilder.Entity<PRONAT_Tecnico_EntidadesMunicipiosSecundarios>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro).HasName("PK_PRONAT_PRONAT_Tecnico_EntidadesMunicipiosSecundarios");

            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<PRONAT_Tecnico_Productor>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.HasIndex(e => new { e.bActivo, e.iCveProductor }, "IX_PRONAT_Tecnico_Productor_Activo")
                .HasFilter("([bActivo]=(1))")
                .HasFillFactor(90);

            entity.HasIndex(e => new { e.iCveTecnico, e.iCveProductor, e.bActivo }, "IX_PRONAT_Tecnico_Productor_Compuesto");

            entity.HasIndex(e => new { e.bActivo, e.iCveTecnico, e.iCveProductor }, "IX_PRONAT_Tecnico_Productor_Optimizado");

            entity.HasIndex(e => new { e.iCveProductor, e.bActivo }, "IX_PRONAT_Tecnico_Productor_Productor_Activo").HasFillFactor(90);

            entity.HasIndex(e => e.iCveProductor, "IX_PRONAT_Tecnico_Productor_iCveProductor").HasFilter("([bActivo]=(1))");

            entity.HasIndex(e => new { e.bActivo, e.iCveTecnico, e.iCveProductor }, "IX_TP_Activo_Tecnico_Productor");

            entity.HasIndex(e => new { e.bActivo, e.iCveTecnico, e.iCveProductor }, "IX_TecnicoProductor_Activos").HasFillFactor(90);

            entity.HasIndex(e => e.iCveProductor, "UQ_PRONAT_Tecnico_Productor_Activo")
                .IsUnique()
                .HasFilter("([bActivo]=(1))")
                .HasFillFactor(95);

            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");

            entity.HasOne(d => d.iCveProductorNavigation).WithOne(p => p.PRONAT_Tecnico_Productor)
                .HasForeignKey<PRONAT_Tecnico_Productor>(d => d.iCveProductor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_Tecnico_Productor_PRONAT_Productor");

            entity.HasOne(d => d.iCveTecnicoNavigation).WithMany(p => p.PRONAT_Tecnico_Productor)
                .HasForeignKey(d => d.iCveTecnico)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_Tecnico_Productor_PRONAT_Tecnico1");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany(p => p.PRONAT_Tecnico_ProductoriCveUsuarioRegistroNavigation)
                .HasForeignKey(d => d.iCveUsuarioRegistro)
                .HasConstraintName("FK_PRONAT_Tecnico_Productor_MIG_Usuarios2");

            entity.HasOne(d => d.iCveUsuarioUltimaActualizacionNavigation).WithMany(p => p.PRONAT_Tecnico_ProductoriCveUsuarioUltimaActualizacionNavigation)
                .HasForeignKey(d => d.iCveUsuarioUltimaActualizacion)
                .HasConstraintName("FK_PRONAT_Tecnico_Productor_MIG_Usuarios3");
        });

        modelBuilder.Entity<PRONAT_Tecnico_Verificacion>(entity =>
        {
            entity.HasKey(e => e.iCveRegistro);

            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");

            entity.HasOne(d => d.iCveTecnicoNavigation).WithMany(p => p.PRONAT_Tecnico_Verificacion)
                .HasForeignKey(d => d.iCveTecnico)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PRONAT_Tecnico_Verificacion_PRONAT_Tecnico");

            entity.HasOne(d => d.iCveUsuarioRegistroNavigation).WithMany(p => p.PRONAT_Tecnico_Verificacion)
                .HasForeignKey(d => d.iCveUsuarioRegistro)
                .HasConstraintName("FK_PRONAT_Tecnico_Verificacion_MIG_Usuarios");
        });
       
        modelBuilder.Entity<Resp_RolOperacion_JPA>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.cRuta).HasMaxLength(200);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });        

        modelBuilder.Entity<V_DatosECA>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_DatosECA");

            entity.Property(e => e.cCveECA_PRONAT).HasMaxLength(50);
            entity.Property(e => e.cCveECA_SADER).HasMaxLength(50);
            entity.Property(e => e.cDescCategoriaCultivo).HasMaxLength(50);
            entity.Property(e => e.cDescCicloProductivo).HasMaxLength(50);
            entity.Property(e => e.cDescCultivoSistema).HasMaxLength(50);
            entity.Property(e => e.cDescEntidadFederativa).HasMaxLength(200);
            entity.Property(e => e.cDescMunicipio).HasMaxLength(200);
            entity.Property(e => e.cDescRegimenHidrico).HasMaxLength(100);
            entity.Property(e => e.cDetalleBioInsumos).HasMaxLength(200);
            entity.Property(e => e.cDetalleGermoplasma).HasMaxLength(200);
            entity.Property(e => e.cLocalidad)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.cMotivoBaja).HasMaxLength(200);
            entity.Property(e => e.cNombreECA).HasMaxLength(200);
            entity.Property(e => e.dFechaBaja).HasColumnType("datetime");
            entity.Property(e => e.dFechaCreacion).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<V_DatosProductor>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_DatosProductor");

            entity.Property(e => e.cCURP)
                .HasMaxLength(18)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cDescCategoriaCultivo).HasMaxLength(50);
            entity.Property(e => e.cDescCultivoSistema).HasMaxLength(50);
            entity.Property(e => e.cDescEntidadFederativa).HasMaxLength(200);
            entity.Property(e => e.cDescEntidadFederativa_Part).HasMaxLength(200);
            entity.Property(e => e.cDescEstatusOperacion).HasMaxLength(50);
            entity.Property(e => e.cDescMunicipio).HasMaxLength(200);
            entity.Property(e => e.cDescMunicipio_Part).HasMaxLength(200);
            entity.Property(e => e.cDescRegimenAgrario).HasMaxLength(100);
            entity.Property(e => e.cDescTipoComercializacion).HasMaxLength(50);
            entity.Property(e => e.cLocalidad_Comunidad).HasMaxLength(100);
            entity.Property(e => e.cNombre).HasMaxLength(100);
            entity.Property(e => e.cPrimerApellido).HasMaxLength(100);
            entity.Property(e => e.cRFC).HasMaxLength(13);
            entity.Property(e => e.cSegundoApellido).HasMaxLength(100);
            entity.Property(e => e.cSexo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cTipoEstatusOperacion)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.dFechaBaja).HasColumnType("datetime");
            entity.Property(e => e.dFechaInicio).HasColumnType("datetime");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<V_DatosTecnico>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_DatosTecnico");

            entity.Property(e => e.cCURP)
                .HasMaxLength(18)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cDescCargoTecnico)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.cDescCategoriaCultivo).HasMaxLength(50);
            entity.Property(e => e.cDescCultivoSistema).HasMaxLength(50);
            entity.Property(e => e.cDescEntidadFederativa).HasMaxLength(200);
            entity.Property(e => e.cDescEntidadFederativa_Part).HasMaxLength(200);
            entity.Property(e => e.cDescEstatusOperacion).HasMaxLength(50);
            entity.Property(e => e.cDescMunicipio).HasMaxLength(200);
            entity.Property(e => e.cDescMunicipio_Part).HasMaxLength(200);
            entity.Property(e => e.cDescPerfilAcademico).HasMaxLength(200);
            entity.Property(e => e.cEmail).HasMaxLength(50);
            entity.Property(e => e.cLocalidad).HasMaxLength(200);
            entity.Property(e => e.cNombre)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cPrimerApellido)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cSegundoApellido)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cTelefono).HasMaxLength(20);
            entity.Property(e => e.dFechaIngreso).HasColumnType("date");
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<V_MIG_RolPaginaPermisos>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_MIG_RolPaginaPermisos");

            entity.Property(e => e.cDescHerramienta).HasMaxLength(200);
            entity.Property(e => e.cDescRol)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cRuta).HasMaxLength(200);
        });

        modelBuilder.Entity<V_ReporteGeneralInstrumentos>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_ReporteGeneralInstrumentos");

            entity.Property(e => e.cCURP)
                .HasMaxLength(18)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.cCorreo).HasMaxLength(100);
            entity.Property(e => e.cDescCategoriaCultivo).HasMaxLength(50);
            entity.Property(e => e.cDescCultivoSistema).HasMaxLength(50);
            entity.Property(e => e.cEstado).HasMaxLength(200);
            entity.Property(e => e.cEstatus)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.cLocalidad_Comunidad).HasMaxLength(100);
            entity.Property(e => e.cMunicipio).HasMaxLength(200);
            entity.Property(e => e.cNombreCompleto).HasMaxLength(302);
            entity.Property(e => e.cNombreECA).HasMaxLength(200);
            entity.Property(e => e.cNombreTecnico)
                .HasMaxLength(602)
                .IsUnicode(false);
            entity.Property(e => e.cTelefono).HasMaxLength(20);
            entity.Property(e => e.dFechaAsignacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<V_UsuarioRolDetalle>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_UsuarioRolDetalle");

            entity.Property(e => e.cDescEntidadFederativa).HasMaxLength(200);
            entity.Property(e => e.cDescRol)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.cEmail).HasMaxLength(200);
            entity.Property(e => e.cPassword).HasMaxLength(200);
            entity.Property(e => e.cUsuario).HasMaxLength(200);
            entity.Property(e => e.dFechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.dFechaUltimaActualizacion).HasColumnType("datetime");
        });

        modelBuilder.Entity<v_Rep_ECA>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_Rep_ECA");

            entity.Property(e => e.CicloDesc).HasMaxLength(50);
            entity.Property(e => e.CultSysDesc).HasMaxLength(50);
            entity.Property(e => e.CveECA).HasMaxLength(50);
            entity.Property(e => e.DetalleBioInsumos).HasMaxLength(200);
            entity.Property(e => e.DetalleGermoplasma).HasMaxLength(200);
            entity.Property(e => e.EntDesc).HasMaxLength(200);
            entity.Property(e => e.EstatusDesc).HasMaxLength(50);
            entity.Property(e => e.FechaBaja).HasColumnType("datetime");
            entity.Property(e => e.FechaCreacion).HasColumnType("datetime");
            entity.Property(e => e.Localidad)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.MotivoBaja).HasMaxLength(200);
            entity.Property(e => e.MunDesc).HasMaxLength(200);
            entity.Property(e => e.NombreECA).HasMaxLength(200);
            entity.Property(e => e.RegHidDesc).HasMaxLength(100);
        });

        modelBuilder.Entity<v_Rep_Productores>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_Rep_Productores");

            entity.Property(e => e.Apellido1).HasMaxLength(100);
            entity.Property(e => e.Apellido2).HasMaxLength(100);
            entity.Property(e => e.CURP)
                .HasMaxLength(18)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CURP_Tecnico_Literal)
                .HasMaxLength(12)
                .IsUnicode(false);
            entity.Property(e => e.CultSysDesc).HasMaxLength(50);
            entity.Property(e => e.CultivoPredio_Literal)
                .HasMaxLength(17)
                .IsUnicode(false);
            entity.Property(e => e.CveECA_Literal)
                .HasMaxLength(7)
                .IsUnicode(false);
            entity.Property(e => e.Domicilio_Literal)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.EntDesc).HasMaxLength(200);
            entity.Property(e => e.EstatusDesc).HasMaxLength(50);
            entity.Property(e => e.EstatusPredio_Literal)
                .HasMaxLength(27)
                .IsUnicode(false);
            entity.Property(e => e.FechaBaja).HasColumnType("datetime");
            entity.Property(e => e.FechaInicio).HasColumnType("datetime");
            entity.Property(e => e.GrupoDesc).HasMaxLength(50);
            entity.Property(e => e.Latitud_Literal)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.LenguaDesc).HasMaxLength(50);
            entity.Property(e => e.Localidad).HasMaxLength(100);
            entity.Property(e => e.Localidad_Comunidad_Literal)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Longitud_Literal)
                .HasMaxLength(9)
                .IsUnicode(false);
            entity.Property(e => e.MunDesc).HasMaxLength(200);
            entity.Property(e => e.NOMBRE_Tecnico_Literal)
                .HasMaxLength(14)
                .IsUnicode(false);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.NombreECA_Literal)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.RFC).HasMaxLength(13);
            entity.Property(e => e.RegAgrarioDesc).HasMaxLength(100);
            entity.Property(e => e.RegimenHidrico_Literal)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Sexo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Superficie_Literal)
                .HasMaxLength(11)
                .IsUnicode(false);
            entity.Property(e => e.Telefono_Literal)
                .HasMaxLength(9)
                .IsUnicode(false);
            entity.Property(e => e.TipoComDesc).HasMaxLength(150);
        });

        modelBuilder.Entity<v_Rep_Tecnico>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_Rep_Tecnico");

            entity.Property(e => e.Apellido1)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Apellido2)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CURP)
                .HasMaxLength(18)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.CargoDesc)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.CultSysDesc).HasMaxLength(50);
            entity.Property(e => e.CveECA_Literal)
                .HasMaxLength(7)
                .IsUnicode(false);
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.EntParticularDesc).HasMaxLength(200);
            entity.Property(e => e.EntTrabajoDesc).HasMaxLength(200);
            entity.Property(e => e.EstatusDesc).HasMaxLength(50);
            entity.Property(e => e.FechaIngreso).HasColumnType("date");
            entity.Property(e => e.GrupoDesc).HasMaxLength(50);
            entity.Property(e => e.LenguaDesc).HasMaxLength(50);
            entity.Property(e => e.Localidad).HasMaxLength(200);
            entity.Property(e => e.MunParticularDesc).HasMaxLength(200);
            entity.Property(e => e.MunTrabajoDesc).HasMaxLength(200);
            entity.Property(e => e.Nombre)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.NombreECA_Literal)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PerfilDesc).HasMaxLength(200);
            entity.Property(e => e.Telefono).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
