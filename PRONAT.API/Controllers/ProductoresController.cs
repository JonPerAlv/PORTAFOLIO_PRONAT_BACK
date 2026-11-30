using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DTO;
using PRONAT.Utility;
using System.Text.Json;

namespace PRONAT.API.Controllers
{
    [Route("api/[controller]")]
    public class ProductoresController : BaseApiController
    {
        private readonly IProductoresService _productoresService;

        public ProductoresController(IProductoresService productoresService)
        {
            _productoresService = productoresService;
        }

        [HttpGet]
        [Route("Leer_V_DatosProductor/{iCveProductor:int}")]
        public async Task<IActionResult> Leer_V_DatosProductor([FromRoute] int iCveProductor)
        {
            return await HandleAsync(async () => await _productoresService.Leer_V_DatosProductor(iCveProductor), "Productores/Leer_V_DatosProductor Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_ADD_V_DatosProductor")]
        public async Task<IActionResult> PRONAT_ADD_V_DatosProductor([FromBody] V_DatosProductorDTO item)
        {
            return await HandleAsync(async () => await _productoresService.PRONAT_ADD_V_DatosProductor(item), "Productores/PRONAT_ADD_V_DatosProductor Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_Editar_V_DatosProductor")]
        public async Task<IActionResult> PRONAT_Editar_V_DatosProductor([FromBody] V_DatosProductorDTO item)
        {
            return await HandleAsync(async () => await _productoresService.PRONAT_Editar_V_DatosProductor(item), "Productores/PRONAT_Editar_V_DatosProductor Exitoso");
        }

        [HttpPost()]
        [Route("PRONAT_VerificarProductor")]
        public async Task<IActionResult> PRONAT_VerificarProductor([FromBody] PRONAT_ProductorDTO item)
        {
            return await HandleAsync(async () => await _productoresService.PRONAT_VerificarProductor(item), "Productores/PRONAT_VerificarProductor Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_PRODUCTOR_CambioEstatus")]
        public async Task<IActionResult> PRONAT_PRODUCTOR_CambioEstatus([FromBody] V_DatosProductorDTO item)
        {
            return await HandleAsync(async () => await _productoresService.PRONAT_Editar_V_DatosProductor(item), "PRONAT/PRONAT_PRODUCTOR_CambioEstatus Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_AsignarProductorATecnico")]
        public async Task<IActionResult> PRONAT_AsignarProductorATecnico([FromBody] PRONAT_Tecnico_ProductorDTO item)
        {
            return await HandleAsync(async () => await _productoresService.PRONAT_AsignarProductorATecnico(item), "Productores/PRONAT_AsignarProductorATecnico Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_DesasignarProductorATecnico")]
        public async Task<IActionResult> PRONAT_DesasignarProductorATecnico([FromBody] PRONAT_Tecnico_ProductorDTO item)
        {
            return await HandleAsync(async () => await _productoresService.PRONAT_DesasignarProductorATecnico(item), "Productores/PRONAT_DesasignarProductorATecnico Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_LeerProductoresAsignadosATecnico")]
        public async Task<IActionResult> PRONAT_LeerProductoresAsignadosATecnico([FromBody] PRONAT_TecnicoDTO item)
        {
            return await HandleAsync(async () => await _productoresService.PRONAT_LeerProductoresAsignadosATecnico(item), "Productores/PRONAT_LeerProductoresAsignadosATecnico Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_LeerProductoresNOAsignadosATecnico")]
        public async Task<IActionResult> PRONAT_LeerProductoresNOAsignadosATecnico([FromBody] PRONAT_TecnicoDTO item)
        {
            return await HandleAsync(async () => await _productoresService.PRONAT_LeerProductoresNOAsignadosATecnico(item), "Productores/PRONAT_LeerProductoresNOAsignadosATecnico Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_AsignarProductorInstrumento")]
        public async Task<IActionResult> PRONAT_AsignarProductorInstrumento([FromBody] PRONAT_LeerProductoresXTecnicoXAsignacionDTO item)
        {
            try
            {
                Console.WriteLine($"[API] PRONAT_AsignarProductorInstrumento payload: {JsonSerializer.Serialize(item)}");
            }
            catch { }
            return await HandleAsync(async () => await _productoresService.PRONAT_AsignarProductorInstrumento(item), "Productores/PRONAT_AsignarProductorInstrumento Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_QuitarAsignacionProductorInstrumento")]
        public async Task<IActionResult> PRONAT_QuitarAsignacionProductorInstrumento([FromBody] PRONAT_LeerProductoresXTecnicoXAsignacionDTO item)
        {
            return await HandleAsync(async () => await _productoresService.PRONAT_QuitarAsignacionProductorInstrumento(item), "Productores/PRONAT_QuitarAsignacionProductorInstrumento Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_ReactivarAsignacionInstrumento")]
        public async Task<IActionResult> PRONAT_ReactivarAsignacionInstrumento([FromBody] ReactivarAsignacionDTO dto)
        {
            return await HandleAsync(async () => await _productoresService.PRONAT_ReactivarAsignacionInstrumento(dto), "Productores/PRONAT_ReactivarAsignacionInstrumento Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_EliminarFisicoAsignacionInstrumento")]
        public async Task<IActionResult> PRONAT_EliminarFisicoAsignacionInstrumento([FromBody] dynamic dto)
        {
            return await HandleAsync(async () => await _productoresService.PRONAT_EliminarFisicoAsignacionInstrumento(dto), "Productores/PRONAT_EliminarFisicoAsignacionInstrumento Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_AgregarRelacionECA_Productor")]
        public async Task<IActionResult> PRONAT_AgregarRelacionECA_Productor([FromBody] PRONAT_ECA_PRODUCTORDTO item)
        {
            return await HandleAsync(async () => await _productoresService.PRONAT_AgregarRelacionECA_Productor(item), "Productores/PRONAT_AgregarRelacionECA_Productor Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_AsignarProductorAECA")]
        public async Task<IActionResult> PRONAT_AsignarProductorAECA([FromBody] PRONAT_ECA_PRODUCTORDTO item)
        {
            return await HandleAsync(async () => await _productoresService.PRONAT_AsignarProductorAECA(item), "Productores/PRONAT_AsignarProductorAECA Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_EliminarRelacionECAxPRODUCTOR")]
        public async Task<IActionResult> PRONAT_EliminarRelacionECAxPRODUCTOR([FromBody] PRONAT_ECA_PRODUCTORDTO item)
        {
            return await HandleAsync(async () => await _productoresService.PRONAT_EliminarRelacionECAxPRODUCTOR(item), "Productores/PRONAT_EliminarRelacionECAxPRODUCTOR Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_CrearTransicionXProductor")]
        public async Task<IActionResult> PRONAT_CrearTransicionXProductor([FromBody] PRONAT_LeerTransicionActivoXProductorDTO item)
        {
            return await HandleAsync(async () => await _productoresService.PRONAT_CrearTransicionXProductor(item), "Productores/PRONAT_CrearTransicionXProductor Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_EditarTransicionXProductor")]
        public async Task<IActionResult> PRONAT_EditarTransicionXProductor([FromBody] PRONAT_LeerTransicionActivoXProductorDTO item)
        {
            return await HandleAsync(async () => await _productoresService.PRONAT_EditarTransicionXProductor(item), "Productores/PRONAT_EditarTransicionXProductor Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_LeerTransicionActivoXProductor")]
        public async Task<IActionResult> PRONAT_LeerTransicionActivoXProductor([FromBody] PRONAT_LeerTransicionActivoXProductorDTO item)
        {
            return await HandleAsync(async () => await _productoresService.PRONAT_LeerTransicionActivoXProductor(item), "Productores/PRONAT_LeerTransicionActivoXProductor Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_EliminarTransicionXProductor")]
        public async Task<IActionResult> PRONAT_EliminarTransicionXProductor([FromBody] PRONAT_LeerTransicionActivoXProductorDTO item)
        {
            return await HandleAsync(async () => await _productoresService.PRONAT_EliminarTransicionXProductor(item), "Productores/PRONAT_EliminarTransicionXProductor Exitoso");
        }

        [HttpGet]
        [Route("PRONAT_LeerProductorProgramasXProductor/{iCveProductor:int}")]
        public async Task<IActionResult> PRONAT_LeerProductorProgramasXProductor(int iCveProductor)
        {
            return await HandleAsync(async () => await _productoresService.PRONAT_LeerProductorProgramasXProductor(iCveProductor), "Productores/PRONAT_LeerProductorProgramasXProductor Exitoso");
        }

        [HttpGet]
        [Route("PRONAT_LeerProductoresXECA/{iCveECA:int}")]
        public async Task<IActionResult> PRONAT_LeerProductoresXECA([FromRoute] int iCveECA)
        {
            return await HandleAsync(async () => await _productoresService.PRONAT_LeerProductoresXECA(iCveECA), "Productores/PRONAT_LeerProductoresXECA Exitoso");
        }

        [HttpGet]
        [Route("PRONAT_LeerProductoresSinECA/{iCveTecnico:int}")]
        public async Task<IActionResult> PRONAT_LeerProductoresSinECA([FromRoute] int iCveTecnico)
        {
            return await HandleAsync(async () => await _productoresService.PRONAT_LeerProductoresSinECA(iCveTecnico), "Productores/PRONAT_LeerProductoresSinECA Exitoso");
        }

        [HttpGet]
        [Route("PRONAT_Leer_VerificarProductor/{iCveProductor:int}")]
        public async Task<IActionResult> PRONAT_Leer_VerificarProductor(int iCveProductor)
        {
            return await HandleAsync(async () => await _productoresService.PRONAT_Leer_VerificarProductor(iCveProductor), "Productores/PRONAT_Leer_VerificarProductor Exitoso");
        }

    }
}
