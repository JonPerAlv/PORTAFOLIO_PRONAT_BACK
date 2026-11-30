using PRONAT.DTO;
using PRONAT.DTO.Instrumentos;

namespace PRONAT.BLL.Servicios.Contrato
{
    public interface ITecnicosService
    {
        Task<V_DatosTecnicoDTO?> Leer_V_DatosTecnico(int iCveTecnico);
        Task<List<V_DatosTecnicoDTO>?> PRONAT_Leer_Lista_V_DatosTecnico(PRONAT_TecnicoDTO item);
        Task<List<V_DatosTecnico_ConteosDTO>?> PRONAT_Leer_Lista_V_DatosTecnico_Conteos(PRONAT_TecnicoDTO item);
        Task<bool> PRONAT_ADD_V_DatosTecnico(V_DatosTecnicoDTO item);
        Task<bool> PRONAT_Editar_V_DatosTecnico(V_DatosTecnicoDTO item);
        Task<bool> PRONAT_DarDeBajaTecnico(PRONAT_TecnicoDTO item);
        Task<bool> PRONAT_ReincorporarTecnico(PRONAT_TecnicoDTO item);
        Task<bool> PRONAT_ValidarTecnico(PRONAT_TecnicoDTO item);
        Task<bool> PRONAT_Actualizar_EstatusTecnico(List<V_DatosTecnicoDTO> items);
        Task<List<PRONAT_ResultadoCargaTecnicos>> PRONAT_ADD_List_DatosTecnico(List<V_DatosTecnicoDTO> items);
        Task<int> PRONAT_InsertTecnicoCultivoSecundario(PRONAT_TecnicoCultivoSecundarioDTO dto);
        Task<List<PRONAT_TecnicoCultivoSecundarioDTO>?> PRONAT_GetTecnicoCultivosSecundarios(int iCveTecnico);
        Task<bool> PRONAT_UpdateTecnicoCultivoSecundario(PRONAT_TecnicoCultivoSecundarioDTO dto);
        Task<bool> PRONAT_DeleteTecnicoCultivoSecundario(PRONAT_TecnicoCultivoSecundarioDTO dto);
        Task<int> PRONAT_InsertTecnicoEntidadMunicipioSecundario(PRONAT_TecnicoEntidadMunicipioSecundarioDTO dto);
        Task<List<PRONAT_TecnicoEntidadMunicipioSecundarioDTO>?> PRONAT_GetTecnicoEntidadesMunicipiosSecundarios(int iCveTecnico);
        Task<bool> PRONAT_UpdateTecnicoEntidadMunicipioSecundario(PRONAT_TecnicoEntidadMunicipioSecundarioDTO dto);
        Task<bool> PRONAT_DeleteTecnicoEntidadMunicipioSecundario(PRONAT_TecnicoEntidadMunicipioSecundarioDTO dto);
        Task<PRONAT_Tecnico_DASH_AsignacionDTO> PRONAT_Tecnico_DASH_Asignacion(PRONAT_Tecnico_DASH_AsignacionDTO item);
        Task<PRONAT_Tecnico_DASH_OverviewDTO?> PRONAT_Tecnico_DASH_Overview(int iCveTecnico);
        Task<List<PRONAT_MapeoPredioProductoresXTecnicoDTO>?> PRONAT_MapeoPredioProductoresXTecnico(PRONAT_TecnicoDTO item);
        Task<PRONAT_ConteoProdcutorEcasXTecnico> PRONAT_ConteoProductoresXTecnico(int iCveTecnico);
        Task<List<PRONAT_LeerProductoresXTecnicoXAsignacionDTO>> PRONAT_LeerProductoresXTecnico(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item);
        Task<List<PRONAT_LeerProductoresXTecnicoXAsignacionDTO>> PRONAT_LeerProductoresXTecnicoXAsignacion(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item);
        Task<PRONAT_VisorDireccionTecnicos> PRONAT_VisorDireccionTecnico(PRONAT_TecnicoDTO item);
        Task<bool> PRONAT_ReasignarEcas(CambioPRONATTecnicoECASDTO item);
        Task<bool> PRONAT_ReasignarProductores(CambioPRONATTecnicoDTO item);
        Task<bool> PRONAT_ReasignarTodoTecnico(CambioPRONATTecnicoDTO item);
    }
}
