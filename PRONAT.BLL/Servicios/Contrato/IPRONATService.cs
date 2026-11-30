using Microsoft.AspNetCore.Mvc;
using PRONAT.DTO;
using PRONAT.DTO.Instrumentos;
using PRONAT.Model;

namespace PRONAT.BLL.Servicios.Contrato
{
    public interface IPRONATService
    {
        Task<List<PRONAT_CatCargoTecnicoDTO>> Leer_Lista_PRONAT_CatCargoTecnico();

        Task<List<PRONAT_CatCategoriaCultivoDTO>> Leer_Lista_PRONAT_CatCategoriaCultivo();

        Task<List<PRONAT_CatCicloAsignacionDTO>> Leer_Lista_PRONAT_CatCicloAsignacion();

        Task<List<PRONAT_CatCicloProductivoDTO>> Leer_Lista_PRONAT_CatCicloProductivo();

        Task<List<PRONAT_CatCultivoSistemaDTO>> Leer_Lista_PRONAT_CatCultivoSistema([FromRoute] int iCveCategoriaCultivo);

        Task<List<PRONAT_CatCultivoSistemaDTO>?> Leer_Lista_PRONAT_CatCultivoSistemaCompleto();

        Task<List<PRONAT_CatEstatusOperacionDTO>> Leer_Lista_PRONAT_CatEstatusOperacion([FromRoute] string cTipoEstatusOperacion);

        Task<List<PRONAT_CatEstatusOperacionDTO>?> Leer_Lista_PRONAT_CatEstatusOperacionCompleto();

        Task<List<PRONAT_CatProgramaPertenenciaDTO>> Leer_Lista_PRONAT_CatProgramaPertenencia();

        Task<List<PRONAT_CatRegimenHidricoDTO>> Leer_Lista_PRONAT_CatRegimenHidrico();

        Task<List<PRONAT_CatRegionDTO>> Leer_Lista_PRONAT_CatRegion();

        Task<List<PRONAT_CatRegionEntidadDTO>> Leer_Lista_PRONAT_CatRegionEntidad(int iCveEntidadFederativa);

        Task<V_DatosProductorDTO?> Leer_V_DatosProductor(int iCveProductor);

        Task<V_DatosTecnicoDTO> Leer_V_DatosTecnico(int iCveTecnico);

        Task<bool> PRONAT_EditarTransicionXProductor(PRONAT_LeerTransicionActivoXProductorDTO item);

        Task<bool> PRONAT_ADD_V_DatosProductor(V_DatosProductorDTO item);

        Task<bool> PRONAT_AsignarProductorInstrumento(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item);

        Task<bool> PRONAT_CrearTransicionXProductor(PRONAT_LeerTransicionActivoXProductorDTO item);

        Task<bool> PRONAT_DesasignarProductorATecnico(PRONAT_Tecnico_ProductorDTO item);

        

        Task<bool> PRONAT_Editar_CatCategoriaCultivo(PRONAT_CatCategoriaCultivoDTO item);

        Task<bool> PRONAT_Editar_CatCicloAsignacion(PRONAT_CatCicloAsignacionDTO item);

        Task<bool> PRONAT_Editar_CatCicloProductivo(PRONAT_CatCicloProductivoDTO item);

        Task<bool> PRONAT_Editar_CatCultivoSistema(PRONAT_CatCultivoSistemaDTO item);

        Task<bool> PRONAT_Editar_CatEstatusOperacion(PRONAT_CatEstatusOperacionDTO item);

        Task<bool> PRONAT_Editar_CatProgramaPertenencia(PRONAT_CatProgramaPertenenciaDTO item);

        Task<bool> PRONAT_Editar_CatRegimenHidrico(PRONAT_CatRegimenHidricoDTO item);

        Task<bool> PRONAT_Editar_CatRegion(PRONAT_CatRegionDTO item);

        Task<bool> PRONAT_Editar_CatRegionEntidad(PRONAT_CatRegionEntidadDTO item);

        Task<bool> PRONAT_Editar_V_DatosProductor(V_DatosProductorDTO item);

        

        Task<bool> PRONAT_EliminarPredioXProductor(PRONAT_LeerPredioActivoXProductorDTO item);

        Task<bool> PRONAT_EliminarTransicionXProductor(PRONAT_LeerTransicionActivoXProductorDTO item);

        Task<List<PRONAT_LeerPredioActivoXProductorDTO>?> PRONAT_LeerPredioActivoXProductor(PRONAT_LeerPredioActivoXProductorDTO item);

        Task<List<V_DatosProductorDTO>?> PRONAT_LeerProductoresAsignadosATecnico(PRONAT_TecnicoDTO item);

        Task<List<V_DatosProductorDTO>?> PRONAT_LeerProductoresNOAsignadosATecnico(PRONAT_TecnicoDTO item);

        Task<List<PRONAT_LeerProductoresXTecnicoXAsignacionDTO>> PRONAT_LeerProductoresXTecnico(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item);

        Task<List<PRONAT_LeerProductoresXTecnicoXAsignacionDTO>> PRONAT_LeerProductoresXTecnicoXAsignacion(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item);

        Task<List<PRONAT_LeerTransicionActivoXProductorDTO>?> PRONAT_LeerTransicionActivoXProductor(PRONAT_LeerTransicionActivoXProductorDTO item);

        Task<bool> PRONAT_QuitarAsignacionProductorInstrumento(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item);

        

        Task<bool> PRONAT_Registro_CatCategoriaCultivo(PRONAT_CatCategoriaCultivoDTO item);

        Task<bool> PRONAT_Registro_CatCicloAsignacion(PRONAT_CatCicloAsignacionDTO item);

        Task<bool> PRONAT_Registro_CatCicloProductivo(PRONAT_CatCicloProductivoDTO item);

        Task<bool> PRONAT_Registro_CatCultivoSistema(PRONAT_CatCultivoSistemaDTO item);

        Task<bool> PRONAT_Registro_CatEstatusOperacion(PRONAT_CatEstatusOperacionDTO item);

        Task<bool> PRONAT_Registro_CatProgramaPertenencia(PRONAT_CatProgramaPertenenciaDTO item);

        Task<bool> PRONAT_Registro_CatRegimenHidrico(PRONAT_CatRegimenHidricoDTO item);

        Task<bool> PRONAT_Registro_CatRegion(PRONAT_CatRegionDTO item);

        Task<bool> PRONAT_Registro_CatRegionEntidad(PRONAT_CatRegionEntidadDTO item);

        Task<PRONAT_Tecnico_DASH_AsignacionDTO> PRONAT_Tecnico_DASH_Asignacion(PRONAT_Tecnico_DASH_AsignacionDTO item);
        Task<bool> PRONAT_EditarPredioXProductor(PRONAT_LeerPredioActivoXProductorDTO item);
        Task<bool> PRONAT_CrearPredioXProductor(PRONAT_LeerPredioActivoXProductorDTO item);
        Task<bool> PRONAT_VerificarProductor(PRONAT_ProductorDTO item);
        Task<bool> PRONAT_Leer_VerificarProductor(int iCveProductor);
        Task<PRONAT_Tecnico_DASH_OverviewDTO?> PRONAT_Tecnico_DASH_Overview(int iCveTecnico);
        Task<PRONAT_ConteoProdcutorEcasXTecnico> PRONAT_ConteoProductoresXTecnico(int iCveTecnico);
        Task<PRONAT_VisorDireccionTecnicos> PRONAT_VisorDireccionTecnico(PRONAT_TecnicoDTO item);
        Task<List<PRONAT_CatGrupoIndigenaDTO>?> Leer_Lista_PRONAT_CatGrupoIndigena();
        Task<bool> PRONAT_Editar_CatGrupoIndigena(PRONAT_CatGrupoIndigenaDTO item);
        Task<bool> PRONAT_Registro_CatGrupoIndigena(PRONAT_CatGrupoIndigenaDTO item);
        Task<List<PRONAT_CatLenguaIndigenaDTO>?> Leer_Lista_PRONAT_CatLenguaIndigena();
        Task<bool> PRONAT_Editar_CatLenguaIndigena(PRONAT_CatLenguaIndigenaDTO item);
        Task<bool> PRONAT_Registro_CatLenguaIndigena(PRONAT_CatLenguaIndigenaDTO item);

        Task<List<PRONAT_CatRegimenAgrarioDTO>?> Leer_Lista_PRONAT_CatRegimenAgrario();
        Task<bool> PRONAT_Editar_CatRegimenAgrario(PRONAT_CatRegimenAgrarioDTO item);
        Task<bool> PRONAT_Registro_CatRegimenAgrario(PRONAT_CatRegimenAgrarioDTO item);
        Task<bool> PRONAT_EliminarRelacionECA(PRONAT_Tecnico_ECADTO item);
        Task<bool> PRONAT_AgregarRelacionECA(PRONAT_Tecnico_ECADTO item);
        
        Task<bool> PRONAT_AgregarRelacionECA_Productor(PRONAT_ECA_PRODUCTORDTO item);
        Task<bool> PRONAT_EliminarRelacionECAxPRODUCTOR(PRONAT_ECA_PRODUCTORDTO item);
        Task<List<PRONAT_MapeoPredioProductoresXTecnicoDTO>?> PRONAT_MapeoPredioProductoresXTecnico(PRONAT_TecnicoDTO item);
        Task<PRONAT_ConteoDashInicioDTO?> PRONAT_ConteoDashInicio(PRONAT_TecnicoDTO item);
        Task<bool> PRONAT_EliminarECA(PRONAT_ECADTO item);
        Task<bool> PRONAT_CrearECA(V_DatosECADTO item);
        Task<bool> PRONAT_EditarECA(V_DatosECADTO item);

        Task<List<V_DatosTecnicoDTO>?> PRONAT_Leer_Lista_V_DatosTecnico(PRONAT_TecnicoDTO item);
        Task<bool> PRONAT_DarDeBajaTecnico(PRONAT_TecnicoDTO item);
        
        Task<List<V_DatosTecnico_ConteosDTO>?> PRONAT_Leer_Lista_V_DatosTecnico_Conteos(PRONAT_TecnicoDTO item);
        Task<bool> PRONAT_ReasignarProductores(CambioPRONATTecnicoDTO item);
        Task<bool> PRONAT_ReincorporarTecnico(PRONAT_TecnicoDTO item);
        Task<DatosGenerales> DatosGeneralesInstrumento(int iCveTecnico, int iCveProductor, int iCveEca, int iCvePredio);
        Task<List<PRONAT_ResultadoCargaTecnicos>> PRONAT_ADD_List_DatosTecnico(List<V_DatosTecnicoDTO> items);
        Task<bool> PRONAT_Actualizar_EstatusTecnico(List<V_DatosTecnicoDTO> items);
        Task<CatEntidadFederativaDTO?> PRONAT_ObtenerEntidadXUbicacion(PRONAT_LeerPredioActivoXProductorDTO item);
        Task<bool> PRONAT_ValidarTecnico(PRONAT_TecnicoDTO item);
        Task<List<PRONAT_LeerProductor_ProgramasDTO>?> PRONAT_LeerProductorProgramasXProductor(int iCveProductor);
        Task<bool> PRONAT_EliminarProgramaXProductor(PRONAT_LeerProductor_ProgramasDTO item);
        Task<bool> PRONAT_CrearprogramaXProductor(PRONAT_Productor_ProgramasDTO item);
        Task<bool> PRONAT_EditarprogramaXProductor(PRONAT_Productor_ProgramasDTO item);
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
        
        // ✅ NUEVOS MÉTODOS
        Task<ValidarTecnicoConDatosDTO?> PRONAT_ValidarTecnicoConDatos(int iCveTecnico);
        Task<bool> PRONAT_ReactivarAsignacionInstrumento(ReactivarAsignacionDTO item);
    }
}