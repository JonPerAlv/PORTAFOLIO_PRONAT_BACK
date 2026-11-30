using Microsoft.AspNetCore.Mvc;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DTO;

namespace PRONAT.API.Controllers
{
    [Route("api/[controller]")]
    public class PRONATController : BaseApiController
    {
        private readonly IPRONATService _iPRONATService;

        public PRONATController(IPRONATService iPRONATService)
        {
            _iPRONATService = iPRONATService;
        }

        // Este controlador se mantiene para compatibilidad con versiones anteriores
        // Todos los endpoints han sido movidos a controladores especializados:
        // - Catálogos: CatalogosController
        // - Técnicos: TecnicosController
        // - Productores: ProductoresController
        // - Predios: PrediosController
        // - Programas: ProgramasController
        // - ECAS: ECASController
        // - Unidades: UnidadesController
        // - Dashboard: DASHController
        // - Instrumentos: InstrumentosController

        [HttpGet]
        [Route("PRONAT_ValidarTecnicoConDatos/{iCveTecnico}")]
        public async Task<IActionResult> PRONAT_ValidarTecnicoConDatos(int iCveTecnico)
        {
            return await HandleAsync(async () => await _iPRONATService.PRONAT_ValidarTecnicoConDatos(iCveTecnico), "PRONAT/PRONAT_ValidarTecnicoConDatos Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_ReactivarAsignacionInstrumento")]
        public async Task<IActionResult> PRONAT_ReactivarAsignacionInstrumento([FromBody] ReactivarAsignacionDTO item)
        {
            return await HandleAsync(async () => await _iPRONATService.PRONAT_ReactivarAsignacionInstrumento(item), "PRONAT/PRONAT_ReactivarAsignacionInstrumento Exitoso");
        }
    }

}
