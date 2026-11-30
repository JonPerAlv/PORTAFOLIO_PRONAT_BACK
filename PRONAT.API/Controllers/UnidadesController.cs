using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRONAT.BLL.Servicios;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DTO;
using PRONAT.Utility;

namespace PRONAT.API.Controllers
{
    [Route("api/[controller]")]
    public class UnidadesController : BaseApiController
    {
      
        private readonly IUnidadesService _iUnidadesService;

        public UnidadesController(IUnidadesService iUnidadesService)
        {
            _iUnidadesService = iUnidadesService;
        }

    

        [HttpGet]
        [Route("Leer_CatEntidadFederativa")]
        public async Task<IActionResult> Leer_CatEntidadFederativa()
        {
            return await HandleAsync(async () => await _iUnidadesService.Leer_CatEntidadFederativa(), "Unidades/Leer_CatEntidadFederativa Exitoso");
        }

        [HttpGet]
        [Route("Leer_CatMunicipios/{iCveEntidadFederativa:int}")]
        public async Task<IActionResult> Leer_CatMunicipios(int iCveEntidadFederativa)
        {
            return await HandleAsync(async () => await _iUnidadesService.Leer_CatMunicipios(iCveEntidadFederativa), "Unidades/Leer_CatMunicipios Exitoso");
        }


        [HttpPost]
        [Route("Registro_CatEntidadFederativa")]
        public async Task<IActionResult> Registro_CatEntidadFederativa([FromBody] CatEntidadFederativaDTO item)
        {
            return await HandleAsync(async () => await _iUnidadesService.Registro_CatEntidadFederativa(item), "Unidades/Registro_CatEntidadFederativa Exitoso");
        }


        [HttpPut]
        [Route("Editar_CatEntidadFederativa")]
        public async Task<IActionResult> Editar_CatEntidadFederativa([FromBody] CatEntidadFederativaDTO item)
        {
            return await HandleAsync(async () => await _iUnidadesService.Editar_CatEntidadFederativa(item), "Unidades/Editar_CatEntidadFederativa Exitoso");
        }



        [HttpPost]
        [Route("Registro_CatMunicipio")]
        public async Task<IActionResult> Registro_CatMunicipio([FromBody] CatMunicipioDTO item)
        {
            return await HandleAsync(async () => await _iUnidadesService.Registro_CatMunicipio(item), "Unidades/Registro_CatMunicipio Exitoso");
        }

        [HttpPost]
        [Route("Editar_CatMunicipio")]
        public async Task<IActionResult> Editar_CatMunicipio([FromBody] CatMunicipioDTO item)
        {
            return await HandleAsync(async () => await _iUnidadesService.Editar_CatMunicipio(item), "Unidades/Editar_CatMunicipio Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_ObtenerEntidadXUbicacion")]
        public async Task<IActionResult> PRONAT_ObtenerEntidadXUbicacion([FromBody] PRONAT_LeerPredioActivoXProductorDTO item)
        {
            return await HandleAsync(async () => await _iUnidadesService.PRONAT_ObtenerEntidadXUbicacion(item), "Unidades/PRONAT_ObtenerEntidadXUbicacion Exitoso");
        }

    }
}