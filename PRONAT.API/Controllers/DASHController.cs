using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRONAT.BLL.Servicios;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DTO;
using PRONAT.Utility;

namespace PRONAT.API.Controllers
{
    #pragma warning disable CS8603

    [Route("api/[controller]")]
    public class DASHController : BaseApiController
    {

        private readonly IDASHService _iDASHService;

        public DASHController(IDASHService iDASHService)
        {
            _iDASHService = iDASHService;
        }


        [HttpPost]
        [Route("PRONAT_DASH_ObtenTotales")]
        public async Task<IActionResult> PRONAT_DASH_ObtenTotales([FromBody] PRONAT_DASH_FiltrosDTO item)
        {
            return await HandleAsync(async () => await _iDASHService.PRONAT_DASH_ObtenTotales(item), "PRONAT/PRONAT_DASH_ObtenTotales Exitoso");
        }


        [HttpPost]
        [Route("PRONAT_DASH_DetalleCultivos")]
        public async Task<IActionResult> PRONAT_DASH_DetalleCultivos([FromBody] PRONAT_DASH_FiltrosDTO item)
        {
            return await HandleAsync(async () => await _iDASHService.PRONAT_DASH_DetalleCultivos(item), "PRONAT/PRONAT_DASH_DetalleCultivos Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_GetProductoresInAreaPorSexo")]
        public async Task<IActionResult> PRONAT_GetProductoresInAreaPorSexo([FromBody] PRONAT_DASH_FiltroCuadranteDTO item)
        {
            return await HandleAsync(async () => await _iDASHService.PRONAT_GetProductoresInAreaPorSexo(item), "PRONAT/PRONAT_GetProductoresInAreaPorSexo Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_DASH_GetECAsInArea")]
        public async Task<IActionResult> PRONAT_DASH_GetECAsInArea([FromBody] PRONAT_DASH_FiltroCuadranteDTO item)
        {
            return await HandleAsync(async () => await _iDASHService.PRONAT_DASH_GetECAsInArea(item), "PRONAT/PRONAT_DASH_GetECAsInArea Exitoso");
        }


        [HttpPost]
        [Route("PRONAT_ObtenerConteosPorEntidadActivos")]
        public async Task<IActionResult> PRONAT_ObtenerConteosPorEntidadActivos([FromBody] PRONAT_DASH_FiltrosDTO item)
        {
            return await HandleAsync(async () => await _iDASHService.PRONAT_ObtenerConteosPorEntidadActivos(item), "PRONAT/PRONAT_ObtenerConteosPorEntidadActivos Exitoso");
        }


        [HttpPost]
        [Route("PRONAT_ObtenerTopCultivosPorEntidadActivos")]
        public async Task<IActionResult> PRONAT_ObtenerTopCultivosPorEntidadActivos([FromBody] PRONAT_DASH_FiltrosDTO item)
        {
            return await HandleAsync(async () => await _iDASHService.PRONAT_ObtenerTopCultivosPorEntidadActivos(item), "PRONAT/PRONAT_ObtenerTopCultivosPorEntidadActivos Exitoso");
        }


        [HttpGet]
        [Route("PRONAT_ObtenerConteosEntidadCultivoActivos")]

        public async Task<IActionResult> PRONAT_ObtenerConteosEntidadCultivoActivos()
        {
            return await HandleAsync(async () => await _iDASHService.PRONAT_ObtenerConteosEntidadCultivoActivos(), "PRONAT/PRONAT_ObtenerConteosEntidadCultivoActivos Exitoso");
        }


        [HttpPost]
        [Route("PRONAT_ObteneProductoresActivos")]
        public async Task<IActionResult> PRONAT_ObteneProductoresActivos([FromBody] PRONAT_DASH_FiltrosDTO item)
        {
            return await HandleAsync(async () => await _iDASHService.PRONAT_ObteneProductoresActivos(item), "PRONAT/PRONAT_ObteneProductoresActivos Exitoso");
        }


        [HttpPost]
        [Route("PRONAT_ObteneECASActivos")]
        public async Task<IActionResult> PRONAT_ObteneECASActivos([FromBody] PRONAT_DASH_FiltrosDTO item)
        {
            return await HandleAsync(async () => await _iDASHService.PRONAT_ObteneECASActivos(item), "PRONAT/PRONAT_ObteneECASActivos Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_ObteneTecnicosActivos")]
        public async Task<IActionResult> PRONAT_ObteneTecnicosActivos([FromBody] PRONAT_DASH_FiltrosDTO item)
        {
            return await HandleAsync(async () => await _iDASHService.PRONAT_ObteneTecnicosActivos(item), "PRONAT/PRONAT_ObteneTecnicosActivos Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_ConteoDashInicio")]
        public async Task<IActionResult> PRONAT_ConteoDashInicio([FromBody] PRONAT_TecnicoDTO item)
        {
            return await HandleAsync(async () => await _iDASHService.PRONAT_ConteoDashInicio(item), "DASH/PRONAT_ConteoDashInicio Exitoso");
        }

    }
}
    #pragma warning restore CS8603
