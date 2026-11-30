using Dapper;
using Microsoft.Data.SqlClient;
using PRONAT.DTO;
using PRONAT.DTO.Instrumentos;
using System.Data;

namespace PRONAT.DAL.Repositorios.Contrato
{
    public interface IPRONAT_Repository
    {
        Task<bool> PRONAT_Editar_V_DatosProductor(V_DatosProductorDTO item);
        Task<bool> PRONAT_Editar_V_DatosTecnico(V_DatosTecnicoDTO item);
        Task<bool> PRONAT_ADD_V_DatosProductor(V_DatosProductorDTO item);
        Task<bool> PRONAT_ADD_V_DatosTecnico(V_DatosTecnicoDTO item);
        Task<bool> PRONAT_AsignarProductorATecnico(PRONAT_Tecnico_ProductorDTO item);
        Task<bool> PRONAT_DesasignarProductorATecnico(PRONAT_Tecnico_ProductorDTO item);
        Task<List<PRONAT_LeerPredioActivoXProductorDTO>> PRONAT_LeerPredioActivoXProductor(PRONAT_LeerPredioActivoXProductorDTO item);
        Task<List<V_DatosProductorDTO>?> PRONAT_LeerProductoresAsignadosATecnico(PRONAT_TecnicoDTO item);
        Task<List<V_DatosProductorDTO>?> PRONAT_LeerProductoresNOAsignadosATecnico(PRONAT_TecnicoDTO item);
        Task<List<PRONAT_LeerProductoresXTecnicoXAsignacionDTO>> PRONAT_LeerProductoresXTecnico(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item);
        Task<List<PRONAT_LeerProductoresXTecnicoXAsignacionDTO>> PRONAT_LeerProductoresXTecnicoXAsignacion(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item);
        Task<List<PRONAT_LeerTransicionActivoXProductorDTO>> PRONAT_LeerTransicionActivoXProductor(PRONAT_LeerTransicionActivoXProductorDTO item);
        Task<PRONAT_Tecnico_DASH_AsignacionDTO> PRONAT_Tecnico_DASH_Asignacion(PRONAT_Tecnico_DASH_AsignacionDTO item);
        Task<bool> PRONAT_EditarTransicionXProductor(PRONAT_LeerTransicionActivoXProductorDTO item);
        Task<bool> PRONAT_AsignarProductorInstrumento(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item);
        Task<bool> PRONAT_CrearTransicionXProductor(PRONAT_LeerTransicionActivoXProductorDTO item);
        Task<bool> PRONAT_EliminarPredioXProductor(PRONAT_LeerPredioActivoXProductorDTO item);
        Task<bool> PRONAT_EliminarTransicionXProductor(PRONAT_LeerTransicionActivoXProductorDTO item);
        Task<bool> PRONAT_QuitarAsignacionProductorInstrumento(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item);
        Task<bool> PRONAT_EditarPredioXProductor(PRONAT_LeerPredioActivoXProductorDTO item);
        Task<bool> PRONAT_CrearPredioXProductor(PRONAT_LeerPredioActivoXProductorDTO item);
         Task<bool> PRONAT_VerificarProductor(PRONAT_ProductorDTO item);
        Task<PRONAT_Tecnico_DASH_OverviewDTO?> PRONAT_Tecnico_DASH_Overview(int iCveTecnico);
        Task<PRONAT_ConteoProdcutorEcasXTecnico> PRONAT_ConteoProductoresXTecnico(int iCveTecnico);
        Task<PRONAT_ConteoProdcutorEcasXTecnico> PRONAT_ConteoEcasXTecnico(int iCveTecnico);
        Task<PRONAT_ConteoProdcutorEcasXTecnico> PRONAT_ConteoPrediosXTecnico(int iCveTecnico);
        Task<PRONAT_ConteoProdcutorEcasXTecnico> PRONAT_ConteoCultivosXTecnico(int iCveTecnico);
        Task<List<PRONAT_TecnicosRegional_Entidad>> PRONAT_ConteoEntidadTecnicos(PRONAT_TecnicoDTO item);
        Task<List<PRONAT_TecnicosRegional_Entidad>> PRONAT_ConteoRegionTecnicos(PRONAT_TecnicoDTO item);
        Task<PRONAT_VisorDireccionTecnicos> PRONAT_ConteoNacionalTecnicos();
        Task<List<V_DatosECADTO>?> Leer_Lista_PRONAT_ECASxTECNICO(int? iCveTecnico);
        Task<List<V_DatosECADTO>?> Leer_Lista_PRONAT_ECASxCVESADER(string cCveECA_SADER);
        Task<bool> PRONAT_EliminarRelacionECA(PRONAT_Tecnico_ECADTO item);
        Task<List<V_DatosECADTO>?> Leer_Lista_PRONAT_ECAS_Disponibles(V_DatosTecnicoDTO item);
        Task<bool> PRONAT_AgregarRelacionECA(PRONAT_Tecnico_ECADTO item);
        Task<List<V_DatosECADTO>?> Leer_Lista_PRONAT_ECAS();
        Task<List<V_DatosECADTO>?> Leer_Lista_PRONAT_ECASxPRODUCTOR(int iCveProductor);
        Task<bool> PRONAT_AgregarRelacionECA_Productor(PRONAT_ECA_PRODUCTORDTO item);
        Task<bool> PRONAT_AsignarProductorAECA(PRONAT_ECA_PRODUCTORDTO item);
        Task<bool> PRONAT_EliminarRelacionECAxPRODUCTOR(PRONAT_ECA_PRODUCTORDTO item);
        Task<List<PRONAT_MapeoPredioProductoresXTecnicoDTO>?> PRONAT_MapeoPredioProductoresXTecnico(PRONAT_TecnicoDTO item);
        Task<PRONAT_ConteoDashInicioDTO?> PRONAT_ConteoDashInicio(PRONAT_TecnicoDTO item);
        Task<List<SP_PRONAT_ProductoresConVerificacion_DetalleDTO>?> SP_PRONAT_ProductoresConVerificacion_Detalle(PRONAT_TecnicoDTO item);
        Task<SP_PRONAT_ProductoresConVerificacion_ResumenDTO?> SP_PRONAT_ProductoresConVerificacion_Resumen(PRONAT_TecnicoDTO item);
        Task<List<SP_PRONAT_ProductoresConAsignacion_DetalleDTO>?> SP_PRONAT_ProductoresConAsignacion_Detalle(PRONAT_TecnicoDTO item);
        Task<SP_PRONAT_ProductoresConAsignacion_ResumenDTO?> SP_PRONAT_ProductoresConAsignacion_Resumen(PRONAT_TecnicoDTO item);

        Task<bool> PRONAT_EliminarECA(PRONAT_ECADTO item);
        Task<List<V_DatosTecnicoDTO>?> PRONAT_Leer_Lista_V_DatosTecnico(PRONAT_TecnicoDTO item);

        Task<bool> PRONAT_DarDeBajaTecnico(PRONAT_TecnicoDTO item);
        Task<bool> PRONAT_ReincorporarTecnico(PRONAT_TecnicoDTO item);
        Task<List<V_DatosTecnico_ConteosDTO>> PRONAT_Leer_Lista_V_DatosTecnico_Conteos(PRONAT_TecnicoDTO item);
        Task<bool> PRONAT_ReasignarProductores(CambioPRONATTecnicoDTO item);

        Task<bool> PRONAT_ValidarTecnico(PRONAT_TecnicoDTO item);


        Task<DatosGenerales> DatosGeneralesInstrumento(int iCveTecnico, int iCveProductor, int iCveEca, int iCvePredio);
        Task<bool> PRONAT_Actualizar_EstatusTecnico(V_DatosTecnicoDTO item);
        Task<bool> PRONAT_ADD_Masivo_Tecnico(V_DatosTecnicoDTO item);

        Task<CatEntidadFederativaDTO?> PRONAT_ObtenerEntidadXUbicacion(PRONAT_LeerPredioActivoXProductorDTO item);
        Task<List<PRONAT_LeerProductor_ProgramasDTO>?> PRONAT_LeerProductorProgramasXProductor(int iCveProductor);

        Task<bool> PRONAT_EliminarProgramaXProductor(PRONAT_LeerProductor_ProgramasDTO item);
        Task<bool> PRONAT_CrearprogramaXProductor(PRONAT_Productor_ProgramasDTO item);
        Task<bool> PRONAT_EditarprogramaXProductor(PRONAT_Productor_ProgramasDTO item);
        Task<bool> PRONAT_CrearECA(V_DatosECADTO item);
        Task<bool> PRONAT_EditarECA(V_DatosECADTO item);
        Task<bool> PRONAT_ReasignarProductorXID(CambioPRONATTecnicoDTO item);

        Task<List<V_DatosProductorDTO>?> PRONAT_LeerProductoresXECA(int iCveECA);
        Task<List<V_DatosProductorDTO>?> PRONAT_LeerProductoresSinECA(int iCveTecnico);


        Task<int> PRONAT_InsertTecnicoEntidadMunicipioSecundario(PRONAT_TecnicoEntidadMunicipioSecundarioDTO dto);
        Task<List<PRONAT_TecnicoEntidadMunicipioSecundarioDTO>?> PRONAT_GetTecnicoEntidadesMunicipiosSecundarios(int iCveTecnico);
        Task<bool> PRONAT_UpdateTecnicoEntidadMunicipioSecundario(PRONAT_TecnicoEntidadMunicipioSecundarioDTO dto);
        Task<bool> PRONAT_DeleteTecnicoEntidadMunicipioSecundario(PRONAT_TecnicoEntidadMunicipioSecundarioDTO dto);
        Task<bool> PRONAT_DeleteTecnicoCultivoSecundario(PRONAT_TecnicoCultivoSecundarioDTO dto);
        Task<List<PRONAT_TecnicoCultivoSecundarioDTO>?> PRONAT_GetTecnicoCultivosSecundarios(int iCveTecnico);
        Task<bool> PRONAT_UpdateTecnicoCultivoSecundario(PRONAT_TecnicoCultivoSecundarioDTO dto);
        Task<int> PRONAT_InsertTecnicoCultivoSecundario(PRONAT_TecnicoCultivoSecundarioDTO dto);

        Task<bool> PRONAT_ReasignarEcas(CambioPRONATTecnicoECASDTO item);
        Task<bool> PRONAT_ReasignarTodoTecnico(CambioPRONATTecnicoDTO item);

        Task<List<PRONAT_ReporteProductorDTO>?> Leer_PRONAT_ReporteProductor();

        // ✅ NUEVOS MÉTODOS
        Task<ValidarTecnicoConDatosDTO?> PRONAT_ValidarTecnicoConDatos(int iCveTecnico);
        Task<bool> PRONAT_ReactivarAsignacionInstrumento(ReactivarAsignacionDTO item);
    }
}