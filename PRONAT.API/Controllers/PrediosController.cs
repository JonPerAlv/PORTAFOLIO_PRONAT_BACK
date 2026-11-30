using Microsoft.AspNetCore.Mvc;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DTO;
using PRONAT.Utility;

namespace PRONAT.API.Controllers.Predios
{
    [Route("api/Predios")]
    [ApiController]
        public class PrediosController : BaseApiController
    {
        private readonly IPrediosService _prediosService;

        public PrediosController(IPrediosService prediosService)
        {
            _prediosService = prediosService;
        }

        [HttpPost()]
        [Route("PRONAT_CrearPredioXProductor")]
        public async Task<IActionResult> PRONAT_CrearPredioXProductor([FromBody] PRONAT_LeerPredioActivoXProductorDTO item)
        {
            return await HandleAsync(async () => await _prediosService.PRONAT_CrearPredioXProductor(item), "Predios/PRONAT_CrearPredioXProductor Exitoso");
        }

        [HttpPut()]
        [Route("PRONAT_EditarPredioXProductor")]
        public async Task<IActionResult> PRONAT_EditarPredioXProductor([FromBody] PRONAT_LeerPredioActivoXProductorDTO item)
        {
            return await HandleAsync(async () => await _prediosService.PRONAT_EditarPredioXProductor(item), "Predios/PRONAT_EditarPredioXProductor Exitoso");
        }

        [HttpPost()]
        [Route("PRONAT_LeerPredioActivoXProductor")]
        public async Task<IActionResult> PRONAT_LeerPredioActivoXProductor([FromBody] PRONAT_LeerPredioActivoXProductorDTO item)
        {
            return await HandleAsync(async () => await _prediosService.PRONAT_LeerPredioActivoXProductor(item), "Predios/PRONAT_LeerPredioActivoXProductor Exitoso");
        }

        [HttpPost()]
        [Route("PRONAT_EliminarPredioXProductor")]
        public async Task<IActionResult> PRONAT_EliminarPredioXProductor([FromBody] PRONAT_LeerPredioActivoXProductorDTO item)
        {
            return await HandleAsync(async () => await _prediosService.PRONAT_EliminarPredioXProductor(item), "Predios/PRONAT_EliminarPredioXProductor Exitoso");
        }
    }
}
