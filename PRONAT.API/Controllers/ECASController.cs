using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DTO;
using PRONAT.Utility;

namespace PRONAT.API.Controllers
{
    [Route("api/[controller]")]
    public class ECASController : BaseApiController
    {
        private readonly IECASService _iECASService;
        private readonly ITecnicosService _iTecnicosService;

        public ECASController(IECASService iECASService, ITecnicosService iTecnicosService)
        {
            _iECASService = iECASService;
            _iTecnicosService = iTecnicosService;
        }

        [HttpPost]
        [Route("PRONAT_ObteneDetallesECA")]
        public async Task<IActionResult> PRONAT_ObteneDetallesECA([FromBody] V_DatosECADTO item)
        {
            return await HandleAsync(async () => await _iECASService.PRONAT_ObteneDetallesECA(item), "PRONAT/PRONAT_ObteneDetallesECA Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_ECAS")]
        public async Task<IActionResult> Leer_Lista_PRONAT_ECAS()
        {
            return await HandleAsync(async () => await _iECASService.Leer_Lista_PRONAT_ECAS(), "PRONAT/Leer_Lista_PRONAT_ECAS Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_ECASxPRODUCTOR/{iCveProductor:int}")]
        public async Task<IActionResult> Leer_Lista_PRONAT_ECASxPRODUCTOR(int iCveProductor)
        {
            return await HandleAsync(async () => await _iECASService.Leer_Lista_PRONAT_ECASxPRODUCTOR(iCveProductor), "PRONAT/Leer_Lista_PRONAT_ECASxPRODUCTOR Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_ECASxTECNICO/{iCveTecnico:int}")]
        public async Task<IActionResult> Leer_Lista_PRONAT_ECASxTECNICO(int? iCveTecnico)
        {
            return await HandleAsync(async () => await _iECASService.Leer_Lista_PRONAT_ECASxTECNICO(iCveTecnico), "PRONAT/Leer_Lista_PRONAT_ECASxTECNICO Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_ECASxCVESADER/{cCveECA_SADER}")]
        public async Task<IActionResult> Leer_Lista_PRONAT_ECASxCVESADER(string cCveECA_SADER)
        {
            return await HandleAsync(async () => await _iECASService.Leer_Lista_PRONAT_ECASxCVESADER(cCveECA_SADER), "PRONAT/Leer_Lista_PRONAT_ECASxCVESADER Exitoso");
        }

        [HttpPost]
        [Route("Leer_Lista_PRONAT_ECAS_Disponibles")]
        public async Task<IActionResult> Leer_Lista_PRONAT_ECAS_Disponibles([FromBody] V_DatosTecnicoDTO item)
        {
            return await HandleAsync(async () => await _iECASService.Leer_Lista_PRONAT_ECAS_Disponibles(item), "PRONAT/Leer_Lista_PRONAT_ECAS_Disponibles Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_ReasignarEcas")]
        public async Task<IActionResult> PRONAT_ReasignarEcas([FromBody] CambioPRONATTecnicoECASDTO item)
        {
            return await HandleAsync(async () => await _iTecnicosService.PRONAT_ReasignarEcas(item), "PRONAT/PRONAT_ReasignarEcas Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_AgregarRelacionECA")]
        public async Task<IActionResult> PRONAT_AgregarRelacionECA([FromBody] PRONAT_Tecnico_ECADTO item)
        {
            return await HandleAsync(async () => await _iECASService.PRONAT_AgregarRelacionECA(item), "ECAS/PRONAT_AgregarRelacionECA Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_EliminarRelacionECA")]
        public async Task<IActionResult> PRONAT_EliminarRelacionECA([FromBody] PRONAT_Tecnico_ECADTO item)
        {
            return await HandleAsync(async () => await _iECASService.PRONAT_EliminarRelacionECA(item), "ECAS/PRONAT_EliminarRelacionECA Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_EliminarECA")]
        public async Task<IActionResult> PRONAT_EliminarECA([FromBody] PRONAT_ECADTO item)
        {
            return await HandleAsync(async () => await _iECASService.PRONAT_EliminarECA(item), "ECAS/PRONAT_EliminarECA Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_CrearECA")]
        public async Task<IActionResult> PRONAT_CrearECA([FromBody] V_DatosECADTO item)
        {
            return await HandleAsync(async () => await _iECASService.PRONAT_CrearECA(item), "ECAS/PRONAT_CrearECA Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_EditarECA")]
        public async Task<IActionResult> PRONAT_EditarECA([FromBody] V_DatosECADTO item)
        {
            return await HandleAsync(async () => await _iECASService.PRONAT_EditarECA(item), "ECAS/PRONAT_EditarECA Exitoso");
        }

    }
}
