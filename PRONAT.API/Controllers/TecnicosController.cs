using Microsoft.AspNetCore.Mvc;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DTO;
using PRONAT.Utility;
using System.Text.Json;

namespace PRONAT.API.Controllers
{
    [Route("api/Tecnicos")]
    public class TecnicosController : BaseApiController
    {
        private readonly ITecnicosService _tecnicosService;

        public TecnicosController(ITecnicosService tecnicosService)
        {
            _tecnicosService = tecnicosService;
        }

        [HttpGet]
        [Route("Leer_V_DatosTecnico/{iCveTecnico:int}")]
        public async Task<IActionResult> Leer_V_DatosTecnico([FromRoute] int iCveTecnico)
        {
            return await HandleAsync(async () => await _tecnicosService.Leer_V_DatosTecnico(iCveTecnico), "Tecnicos/Leer_V_DatosTecnico Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_Leer_Lista_V_DatosTecnico")]
        public async Task<IActionResult> PRONAT_Leer_Lista_V_DatosTecnico([FromBody] PRONAT_TecnicoDTO item)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_Leer_Lista_V_DatosTecnico(item), "Tecnicos/PRONAT_Leer_Lista_V_DatosTecnico Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_Leer_Lista_V_DatosTecnico_Conteos")]
        public async Task<IActionResult> PRONAT_Leer_Lista_V_DatosTecnico_Conteos([FromBody] PRONAT_TecnicoDTO item)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_Leer_Lista_V_DatosTecnico_Conteos(item), "Tecnicos/PRONAT_Leer_Lista_V_DatosTecnico_Conteos Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_ADD_V_DatosTecnico")]
        public async Task<IActionResult> PRONAT_ADD_V_DatosTecnico([FromBody] V_DatosTecnicoDTO item)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_ADD_V_DatosTecnico(item), "Tecnicos/PRONAT_ADD_V_DatosTecnico Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_Editar_V_DatosTecnico")]
        public async Task<IActionResult> PRONAT_Editar_V_DatosTecnico([FromBody] V_DatosTecnicoDTO item)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_Editar_V_DatosTecnico(item), "Tecnicos/PRONAT_Editar_V_DatosTecnico Exitoso");
        }

        [HttpGet()]
        [Route("PRONAT_ConteoProductoresXTecnico/{iCveTecnico}")]
        public async Task<IActionResult> PRONAT_ConteoProductoresXTecnico(int iCveTecnico)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_ConteoProductoresXTecnico(iCveTecnico), "Tecnicos/PRONAT_ConteoProductoresXTecnico Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_LeerProductoresXTecnico")]
        public async Task<IActionResult> PRONAT_LeerProductoresXTecnico([FromBody] PRONAT_LeerProductoresXTecnicoXAsignacionDTO item)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_LeerProductoresXTecnico(item), "Tecnicos/PRONAT_LeerProductoresXTecnico Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_LeerProductoresXTecnicoXAsignacion")]
        public async Task<IActionResult> PRONAT_LeerProductoresXTecnicoXAsignacion([FromBody] PRONAT_LeerProductoresXTecnicoXAsignacionDTO item)
        {
            try
            {
                Console.WriteLine($"[API] PRONAT_LeerProductoresXTecnicoXAsignacion payload: {JsonSerializer.Serialize(item)}");
            }
            catch { }
            return await HandleAsync(async () => await _tecnicosService.PRONAT_LeerProductoresXTecnicoXAsignacion(item), "Tecnicos/PRONAT_LeerProductoresXTecnicoXAsignacion Exitoso");
        }

        [HttpPost()]
        [Route("PRONAT_Tecnico_DASH_Asignacion")]
        public async Task<IActionResult> PRONAT_Tecnico_DASH_Asignacion([FromBody] PRONAT_Tecnico_DASH_AsignacionDTO item)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_Tecnico_DASH_Asignacion(item), "Tecnicos/PRONAT_Tecnico_DASH_Asignacion Exitoso");
        }

        [HttpGet]
        [Route("PRONAT_Tecnico_DASH_Overview/{iCveTecnico:int}")]
        public async Task<IActionResult> PRONAT_Tecnico_DASH_Overview(int iCveTecnico)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_Tecnico_DASH_Overview(iCveTecnico), "Tecnicos/PRONAT_Tecnico_DASH_Overview Exitoso");
        }

        [HttpPost()]
        [Route("PRONAT_VisorDireccionTecnico")]
        public async Task<IActionResult> PRONAT_VisorDireccionTecnico([FromBody] PRONAT_TecnicoDTO item)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_VisorDireccionTecnico(item), "Tecnicos/PRONAT_VisorDireccionTecnico Exitoso");
        }

        [HttpPost()]
        [Route("PRONAT_MapeoPredioProductoresXTecnico")]
        public async Task<IActionResult> PRONAT_MapeoPredioProductoresXTecnico([FromBody] PRONAT_TecnicoDTO item)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_MapeoPredioProductoresXTecnico(item), "Tecnicos/PRONAT_MapeoPredioProductoresXTecnico Exitoso");
        }

        [HttpPost()]
        [Route("PRONAT_DarDeBajaTecnico")]
        public async Task<IActionResult> PRONAT_DarDeBajaTecnico([FromBody] PRONAT_TecnicoDTO item)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_DarDeBajaTecnico(item), "Tecnicos/PRONAT_DarDeBajaTecnico Exitoso");
        }

        [HttpPost()]
        [Route("PRONAT_ReasignarProductores")]
        public async Task<IActionResult> PRONAT_ReasignarProductores([FromBody] CambioPRONATTecnicoDTO item)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_ReasignarProductores(item), "Tecnicos/PRONAT_ReasignarProductores Exitoso");
        }

        [HttpPost()]
        [Route("PRONAT_ReasignarTodoTecnico")]
        public async Task<IActionResult> PRONAT_ReasignarTodoTecnico([FromBody] CambioPRONATTecnicoDTO item)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_ReasignarTodoTecnico(item), "Tecnicos/PRONAT_ReasignarTodoTecnico Exitoso");
        }

        [HttpPost()]
        [Route("PRONAT_ReincorporarTecnico")]
        public async Task<IActionResult> PRONAT_ReincorporarTecnico([FromBody] PRONAT_TecnicoDTO item)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_ReincorporarTecnico(item), "Tecnicos/PRONAT_ReincorporarTecnico Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_ADD_List_DatosTecnico")]
        public async Task<IActionResult> PRONAT_ADD_List_DatosTecnico([FromBody] List<V_DatosTecnicoDTO> items)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_ADD_List_DatosTecnico(items), "Tecnicos/PRONAT_ADD_V_DatosTecnico Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_Actualizar_EstatusTecnico")]
        public async Task<IActionResult> PRONAT_Actualizar_EstatusTecnico([FromBody] List<V_DatosTecnicoDTO> items)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_Actualizar_EstatusTecnico(items), "Tecnicos/PRONAT_Actualizar_EstatusTecnico Exitoso");
        }

        [HttpPost()]
        [Route("PRONAT_ValidarTecnico")]
        public async Task<IActionResult> PRONAT_ValidarTecnico([FromBody] PRONAT_TecnicoDTO item)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_ValidarTecnico(item), "Tecnicos/PRONAT_ValidarTecnico Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_InsertTecnicoCultivoSecundario")]
        public async Task<IActionResult> PRONAT_InsertTecnicoCultivoSecundario([FromBody] PRONAT_TecnicoCultivoSecundarioDTO dto)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_InsertTecnicoCultivoSecundario(dto), "PRONAT_InsertTecnicoCultivoSecundario Exitoso");
        }

        [HttpGet]
        [Route("PRONAT_GetTecnicoCultivosSecundarios/{iCveTecnico}")]
        public async Task<IActionResult> PRONAT_GetTecnicoCultivosSecundarios(int iCveTecnico)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_GetTecnicoCultivosSecundarios(iCveTecnico), "PRONAT_GetTecnicoCultivosSecundarios Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_UpdateTecnicoCultivoSecundario")]
        public async Task<IActionResult> PRONAT_UpdateTecnicoCultivoSecundario([FromBody] PRONAT_TecnicoCultivoSecundarioDTO dto)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_UpdateTecnicoCultivoSecundario(dto), "PRONAT_UpdateTecnicoCultivoSecundario Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_DeleteTecnicoCultivoSecundario")]
        public async Task<IActionResult> PRONAT_DeleteTecnicoCultivoSecundario([FromBody] PRONAT_TecnicoCultivoSecundarioDTO dto)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_DeleteTecnicoCultivoSecundario(dto), "PRONAT_DeleteTecnicoCultivoSecundario Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_InsertTecnicoEntidadMunicipioSecundario")]
        public async Task<IActionResult> PRONAT_InsertTecnicoEntidadMunicipioSecundario([FromBody] PRONAT_TecnicoEntidadMunicipioSecundarioDTO dto)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_InsertTecnicoEntidadMunicipioSecundario(dto), "PRONAT_InsertTecnicoEntidadMunicipioSecundario Exitoso");
        }

        [HttpGet]
        [Route("PRONAT_GetTecnicoEntidadesMunicipiosSecundarios/{iCveTecnico}")]
        public async Task<IActionResult> PRONAT_GetTecnicoEntidadesMunicipiosSecundarios(int iCveTecnico)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_GetTecnicoEntidadesMunicipiosSecundarios(iCveTecnico), "PRONAT_GetTecnicoEntidadesMunicipiosSecundarios Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_UpdateTecnicoEntidadMunicipioSecundario")]
        public async Task<IActionResult> PRONAT_UpdateTecnicoEntidadMunicipioSecundario([FromBody] PRONAT_TecnicoEntidadMunicipioSecundarioDTO dto)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_UpdateTecnicoEntidadMunicipioSecundario(dto), "PRONAT_UpdateTecnicoEntidadMunicipioSecundario Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_DeleteTecnicoEntidadMunicipioSecundario")]
        public async Task<IActionResult> PRONAT_DeleteTecnicoEntidadMunicipioSecundario([FromBody] PRONAT_TecnicoEntidadMunicipioSecundarioDTO dto)
        {
            return await HandleAsync(async () => await _tecnicosService.PRONAT_DeleteTecnicoEntidadMunicipioSecundario(dto), "PRONAT_DeleteTecnicoEntidadMunicipioSecundario Exitoso");
        }
    }
}
