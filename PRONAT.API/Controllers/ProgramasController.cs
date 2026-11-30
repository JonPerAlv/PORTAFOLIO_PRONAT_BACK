using Microsoft.AspNetCore.Mvc;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DTO;
using PRONAT.Utility;

namespace PRONAT.API.Controllers
{
    [Route("api/Programas")]
    [ApiController]
        public class ProgramasController : BaseApiController
    {
        private readonly IProgramasService _programasService;

        public ProgramasController(IProgramasService programasService)
        {
            _programasService = programasService;
        }

        [HttpPost]
        [Route("PRONAT_CrearprogramaXProductor")]
        public async Task<IActionResult> PRONAT_CrearprogramaXProductor([FromBody] PRONAT_Productor_ProgramasDTO item)
        {
            return await HandleAsync(async () => await _programasService.PRONAT_CrearprogramaXProductor(item), "Programas/PRONAT_CrearprogramaXProductor Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_Borrarproducto_ProgramaXProductor")]
        public async Task<IActionResult> PRONAT_Borrarproducto_ProgramaXProductor([FromBody] PRONAT_LeerProductor_ProgramasDTO item)
        {
            return await HandleAsync(async () => await _programasService.PRONAT_EliminarProgramaXProductor(item), "Programas/PRONAT_Borrarproducto_ProgramaXProductor Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_EditarProductoProgramaXProductor")]
        public async Task<IActionResult> PRONAT_EditarProductoProgramaXProductor([FromBody] PRONAT_Productor_ProgramasDTO item)
        {
            return await HandleAsync(async () => await _programasService.PRONAT_EditarprogramaXProductor(item), "Programas/PRONAT_EditarProductoProgramaXProductor Exitoso");
        }
    }
}
