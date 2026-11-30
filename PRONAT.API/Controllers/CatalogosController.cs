using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DTO;
using PRONAT.DTO.Instrumentos;
using PRONAT.Model;
using PRONAT.Utility;

namespace PRONAT.API.Controllers
{
    [Route("api/[controller]")]
    public class CatalogosController : BaseApiController
    {
        private readonly ICatalogosService _iCatalogosService;

        public CatalogosController(ICatalogosService iCatalogosService)
        {
            _iCatalogosService = iCatalogosService;
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatCargoTecnico")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatCargoTecnico()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatCargoTecnico(), "PRONAT/Leer_Lista_PRONAT_CatCargoTecnico Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatCategoriaCultivo")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatCategoriaCultivo()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatCategoriaCultivo(), "PRONAT/Leer_Lista_PRONAT_CatCategoriaCultivo Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatCicloAsignacion")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatCicloAsignacion()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatCicloAsignacion(), "PRONAT/Leer_Lista_PRONAT_CatCicloAsignacion Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatCicloProductivo")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatCicloProductivo()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatCicloProductivo(), "PRONAT/Leer_Lista_PRONAT_CatCicloProductivo Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatCultivoSistema/{iCveCategoriaCultivo:int}")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatCultivoSistema([FromRoute] int iCveCategoriaCultivo)
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatCultivoSistema(iCveCategoriaCultivo), "PRONAT/Leer_Lista_PRONAT_CatCultivoSistema Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatCultivoSistemaCompleto")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatCultivoSistemaCompleto()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatCultivoSistemaCompleto(), "PRONAT/Leer_Lista_PRONAT_CatCultivoSistemaCompleto Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatEstatusOperacion/{cTipoEstatusOperacion}")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatEstatusOperacion([FromRoute] string cTipoEstatusOperacion)
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatEstatusOperacion(cTipoEstatusOperacion), "PRONAT/Leer_Lista_PRONAT_CatEstatusOperacion Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatEstatusOperacionCompleto")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatEstatusOperacionCompleto()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatEstatusOperacionCompleto(), "PRONAT/Leer_Lista_PRONAT_CatEstatusOperacionCompleto Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatGrupoIndigena")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatGrupoIndigena()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatGrupoIndigena(), "PRONAT/Leer_Lista_PRONAT_CatGrupoIndigena Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatLenguaIndigena")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatLenguaIndigena()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatLenguaIndigena(), "PRONAT/Leer_Lista_PRONAT_CatLenguaIndigena Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatProgramaPertenencia")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatProgramaPertenencia()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatProgramaPertenencia(), "PRONAT/Leer_Lista_PRONAT_CatProgramaPertenencia Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatRegimenAgrario")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatRegimenAgrario()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatRegimenAgrario(), "PRONAT/Leer_Lista_PRONAT_CatRegimenAgrario Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatRegimenHidrico")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatRegimenHidrico()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatRegimenHidrico(), "PRONAT/Leer_Lista_PRONAT_CatRegimenHidrico Exitoso");
        }

        //#region PRONAT_CatRegion
        [HttpGet()]
        [Route("Leer_Lista_PRONAT_CatRegion")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatRegion()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatRegion(), "PRONAT/Leer_Lista_PRONAT_CatRegion Exitoso");
        }

        //#region PRONAT_CatRegionEntidad
        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatRegionEntidad/{iCveEntidadFederativa:int}")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatRegionEntidad(int iCveEntidadFederativa)
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatRegionEntidad(iCveEntidadFederativa), "PRONAT/Leer_Lista_PRONAT_CatRegionEntidad Exitoso");
        }








        [HttpPut]
        [Route("PRONAT_Editar_CatCargoTecnico")]
        public async Task<IActionResult> PRONAT_Editar_CatCargoTecnico([FromBody] PRONAT_CatCargoTecnicoDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Editar_CatCargoTecnico(item), "PRONAT/PRONAT_Editar_CatCargoTecnico Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_Editar_CatCategoriaCultivo")]
        public async Task<IActionResult> PRONAT_Editar_CatCategoriaCultivo([FromBody] PRONAT_CatCategoriaCultivoDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Editar_CatCategoriaCultivo(item), "PRONAT/PRONAT_Editar_CatCategoriaCultivo Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_Editar_CatCicloAsignacion")]
        public async Task<IActionResult> PRONAT_Editar_CatCicloAsignacion([FromBody] PRONAT_CatCicloAsignacionDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Editar_CatCicloAsignacion(item), "PRONAT/PRONAT_Editar_CatCicloAsignacion Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_Editar_CatCicloProductivo")]
        public async Task<IActionResult> PRONAT_Editar_CatCicloProductivo([FromBody] PRONAT_CatCicloProductivoDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Editar_CatCicloProductivo(item), "PRONAT/PRONAT_Editar_CatCicloProductivo Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_Editar_CatCultivoSistema")]
        public async Task<IActionResult> PRONAT_Editar_CatCultivoSistema([FromBody] PRONAT_CatCultivoSistemaDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Editar_CatCultivoSistema(item), "PRONAT/PRONAT_Editar_CatCultivoSistema Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_Editar_CatEstatusOperacion")]
        public async Task<IActionResult> PRONAT_Editar_CatEstatusOperacion([FromBody] PRONAT_CatEstatusOperacionDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Editar_CatEstatusOperacion(item), "PRONAT/PRONAT_Editar_CatEstatusOperacion Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_Editar_CatGrupoIndigena")]
        public async Task<IActionResult> PRONAT_Editar_CatGrupoIndigena([FromBody] PRONAT_CatGrupoIndigenaDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Editar_CatGrupoIndigena(item), "PRONAT/PRONAT_Editar_CatGrupoIndigena Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_Editar_CatLenguaIndigena")]
        public async Task<IActionResult> PRONAT_Editar_CatLenguaIndigena([FromBody] PRONAT_CatLenguaIndigenaDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Editar_CatLenguaIndigena(item), "PRONAT/PRONAT_Editar_CatLenguaIndigena Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_Editar_CatProgramaPertenencia")]
        public async Task<IActionResult> PRONAT_Editar_CatProgramaPertenencia([FromBody] PRONAT_CatProgramaPertenenciaDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Editar_CatProgramaPertenencia(item), "PRONAT/PRONAT_Editar_CatProgramaPertenencia Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_Editar_CatRegimenAgrario")]
        public async Task<IActionResult> PRONAT_Editar_CatRegimenAgrario([FromBody] PRONAT_CatRegimenAgrarioDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Editar_CatRegimenAgrario(item), "PRONAT/PRONAT_Editar_CatRegimenAgrario Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_Editar_CatRegimenHidrico")]
        public async Task<IActionResult> PRONAT_Editar_CatRegimenHidrico([FromBody] PRONAT_CatRegimenHidricoDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Editar_CatRegimenHidrico(item), "PRONAT/PRONAT_Editar_CatRegimenHidrico Exitoso");
        }

        //#endregion
        [HttpPut()]
        [Route("PRONAT_Editar_CatRegion")]
        public async Task<IActionResult> PRONAT_Editar_CatRegion([FromBody] PRONAT_CatRegionDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Editar_CatRegion(item), "PRONAT/PRONAT_Editar_CatRegion Exitoso");
        }

        //#endregion
        [HttpPut()]
        [Route("PRONAT_Editar_CatRegionEntidad")]
        public async Task<IActionResult> PRONAT_Editar_CatRegionEntidad([FromBody] PRONAT_CatRegionEntidadDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Editar_CatRegionEntidad(item), "PRONAT/PRONAT_Editar_CatRegionEntidad Exitoso");
        }


        [HttpPost]
        [Route("PRONAT_Registro_CatCargoTecnico")]
        public async Task<IActionResult> PRONAT_Registro_CatCargoTecnico([FromBody] PRONAT_CatCargoTecnicoDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Registro_CatCargoTecnico(item), "PRONAT/RegistroPRONAT_CatCargoTecnico Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_Registro_CatCategoriaCultivo")]
        public async Task<IActionResult> PRONAT_Registro_CatCategoriaCultivo([FromBody] PRONAT_CatCategoriaCultivoDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Registro_CatCategoriaCultivo(item), "PRONAT/RegistroPRONAT_CatCategoriaCultivo Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_Registro_CatCicloAsignacion")]
        public async Task<IActionResult> PRONAT_Registro_CatCicloAsignacion([FromBody] PRONAT_CatCicloAsignacionDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Registro_CatCicloAsignacion(item), "PRONAT/RegistroPRONAT_CatCicloAsignacion Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_Registro_CatCicloProductivo")]
        public async Task<IActionResult> PRONAT_Registro_CatCicloProductivo([FromBody] PRONAT_CatCicloProductivoDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Registro_CatCicloProductivo(item), "PRONAT/RegistroPRONAT_CatCicloProductivo Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_Registro_CatCultivoSistema")]
        public async Task<IActionResult> PRONAT_Registro_CatCultivoSistema([FromBody] PRONAT_CatCultivoSistemaDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Registro_CatCultivoSistema(item), "PRONAT/RegistroPRONAT_CatCultivoSistema Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_Registro_CatEstatusOperacion")]
        public async Task<IActionResult> PRONAT_Registro_CatEstatusOperacion([FromBody] PRONAT_CatEstatusOperacionDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Registro_CatEstatusOperacion(item), "PRONAT/RegistroPRONAT_CatEstatusOperacion Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_Registro_CatGrupoIndigena")]
        public async Task<IActionResult> PRONAT_Registro_CatGrupoIndigena([FromBody] PRONAT_CatGrupoIndigenaDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Registro_CatGrupoIndigena(item), "PRONAT/RegistroPRONAT_CatGrupoIndigena Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_Registro_CatLenguaIndigena")]
        public async Task<IActionResult> PRONAT_Registro_CatLenguaIndigena([FromBody] PRONAT_CatLenguaIndigenaDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Registro_CatLenguaIndigena(item), "PRONAT/RegistroPRONAT_CatLenguaIndigena Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_Registro_CatProgramaPertenencia")]
        public async Task<IActionResult> PRONAT_Registro_CatProgramaPertenencia([FromBody] PRONAT_CatProgramaPertenenciaDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Registro_CatProgramaPertenencia(item), "PRONAT/RegistroPRONAT_CatProgramaPertenencia Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_Registro_CatRegimenAgrario")]
        public async Task<IActionResult> PRONAT_Registro_CatRegimenAgrario([FromBody] PRONAT_CatRegimenAgrarioDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Registro_CatRegimenAgrario(item), "PRONAT/RegistroPRONAT_CatRegimenAgrario Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_Registro_CatRegimenHidrico")]
        public async Task<IActionResult> PRONAT_Registro_CatRegimenHidrico([FromBody] PRONAT_CatRegimenHidricoDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Registro_CatRegimenHidrico(item), "PRONAT/RegistroPRONAT_CatRegimenHidrico Exitoso");
        }

        [HttpPost()]
        [Route("PRONAT_Registro_CatRegion")]
        public async Task<IActionResult> PRONAT_Registro_CatRegion([FromBody] PRONAT_CatRegionDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Registro_CatRegion(item), "PRONAT/PRONAT_Registro_CatRegion Exitoso");
        }

        [HttpPost()]
        [Route("PRONAT_Registro_CatRegionEntidad")]
        public async Task<IActionResult> PRONAT_Registro_CatRegionEntidad([FromBody] PRONAT_CatRegionEntidadDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Registro_CatRegionEntidad(item), "PRONAT/PRONAT_Registro_CatRegionEntidad Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_LaboresMaiz")]
        public async Task<IActionResult> Leer_Lista_PRONAT_LaboresMaiz()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_LaboresMaiz(), "PRONAT/Leer_Lista_PRONAT_LaboresMaiz Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_LaboresFrijol")]
        public async Task<IActionResult> Leer_Lista_PRONAT_LaboresFrijol()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_LaboresFrijol(), "PRONAT/Leer_Lista_PRONAT_LaboresFrijol Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatTextura")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatTextura()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatTextura(), "PRONAT/Leer_Lista_PRONAT_CatTextura Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatPendiente")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatPendiente()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatPendiente(), "PRONAT/Leer_Lista_PRONAT_CatPendiente Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatPh")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatPh()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatPh(), "PRONAT/Leer_Lista_PRONAT_CatPh Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatCe")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatCe()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatCe(), "PRONAT/Leer_Lista_PRONAT_CatCe Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatOrp")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatOrp()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatOrp(), "PRONAT/Leer_Lista_PRONAT_CatOrp Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatMateriaOrganica")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatMateriaOrganica()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatMateriaOrganica(), "PRONAT/Leer_Lista_PRONAT_CatMateriaOrganica Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatSuelo")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatSuelo()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatSuelo(), "PRONAT/Leer_Lista_PRONAT_CatSuelo Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatSubSuelo")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatSubSuelo()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatSubSuelo(), "PRONAT/Leer_Lista_PRONAT_CatSubSuelo Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatJornal")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatJornal()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatJornal(), "PRONAT/Leer_Lista_PRONAT_CatJornal Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatClima")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatClima()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatClima(), "PRONAT/Leer_Lista_PRONAT_CatClima Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatSemilla")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatSemilla()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatSemilla(), "PRONAT/Leer_Lista_PRONAT_CatSemilla Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatSistemaProductivo")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatSistemaProductivo()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatSistemaProductivo(), "PRONAT/Leer_Lista_PRONAT_CatSistemaProductivo Exitoso");
        }




        [HttpPut]
        [Route("PRONAT_Editar_CatTextura")]
        public async Task<IActionResult> PRONAT_Editar_CatTextura([FromBody] PRONAT_CatTexturaDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Editar_CatTextura(item), "PRONAT/PRONAT_Editar_CatTextura Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_Editar_CatPendiente")]
        public async Task<IActionResult> PRONAT_Editar_CatPendiente([FromBody] PRONAT_CatPendienteDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Editar_CatPendiente(item), "PRONAT/PRONAT_Editar_CatPendiente Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_Editar_CatPh")]
        public async Task<IActionResult> PRONAT_Editar_CatPh([FromBody] PRONAT_CatPhDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Editar_CatPh(item), "PRONAT/PRONAT_Editar_CatPh Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_Editar_CatCe")]
        public async Task<IActionResult> PRONAT_Editar_CatCe([FromBody] PRONAT_CatCeDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Editar_CatCe(item), "PRONAT/PRONAT_Editar_CatCe Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_Editar_CatOrp")]
        public async Task<IActionResult> PRONAT_Editar_CatOrp([FromBody] PRONAT_CatOrpDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Editar_CatOrp(item), "PRONAT/PRONAT_Editar_CatOrp Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_Editar_CatMateriaOrganica")]
        public async Task<IActionResult> PRONAT_Editar_CatMateriaOrganica([FromBody] PRONAT_CatMateriaOrganicaDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Editar_CatMateriaOrganica(item), "PRONAT/PRONAT_Editar_CatMateriaOrganica Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_Editar_CatSuelo")]
        public async Task<IActionResult> PRONAT_Editar_CatSuelo([FromBody] PRONAT_CatSueloDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Editar_CatSuelo(item), "PRONAT/PRONAT_Editar_CatSuelo Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_Editar_CatSubSuelo")]
        public async Task<IActionResult> PRONAT_Editar_CatSubSuelo([FromBody] PRONAT_CatSubSueloDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Editar_CatSubSuelo(item), "PRONAT/PRONAT_Editar_CatSubSuelo Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_Editar_CatJornal")]
        public async Task<IActionResult> PRONAT_Editar_CatJornal([FromBody] PRONAT_CatJornalDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Editar_CatJornal(item), "PRONAT/PRONAT_Editar_CatJornal Exitoso");
        }

        [HttpPut]
        [Route("PRONAT_Editar_CatClima")]
        public async Task<IActionResult> PRONAT_Editar_CatClima([FromBody] PRONAT_CatClimaDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Editar_CatClima(item), "PRONAT/PRONAT_Editar_CatClima Exitoso");
        }
        [HttpPut]
        [Route("PRONAT_Editar_CatSistemaProductivo")]
        public async Task<IActionResult> PRONAT_Editar_CatSistemaProductivo([FromBody] PRONAT_CatSistemaProductivoDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Editar_CatSistemaProductivo(item), "PRONAT/PRONAT_Editar_CatSistemaProductivo Exitoso");
        }





        [HttpPost]
        [Route("PRONAT_Registro_CatTextura")]
        public async Task<IActionResult> PRONAT_Registro_CatTextura([FromBody] PRONAT_CatTexturaDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Registro_CatTextura(item), "PRONAT/RegistroPRONAT_CatTextura Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_Registro_CatPendiente")]
        public async Task<IActionResult> PRONAT_Registro_CatPendiente([FromBody] PRONAT_CatPendienteDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Registro_CatPendiente(item), "PRONAT/RegistroPRONAT_CatPendiente Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_Registro_CatPh")]
        public async Task<IActionResult> PRONAT_Registro_CatPh([FromBody] PRONAT_CatPhDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Registro_CatPh(item), "PRONAT/RegistroPRONAT_CatPh Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_Registro_CatCe")]
        public async Task<IActionResult> PRONAT_Registro_CatCe([FromBody] PRONAT_CatCeDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Registro_CatCe(item), "PRONAT/RegistroPRONAT_CatCe Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_Registro_CatOrp")]
        public async Task<IActionResult> PRONAT_Registro_CatOrp([FromBody] PRONAT_CatOrpDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Registro_CatOrp(item), "PRONAT/RegistroPRONAT_CatOrp Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_Registro_CatMateriaOrganica")]
        public async Task<IActionResult> PRONAT_Registro_CatMateriaOrganica([FromBody] PRONAT_CatMateriaOrganicaDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Registro_CatMateriaOrganica(item), "PRONAT/RegistroPRONAT_CatMateriaOrganica Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_Registro_CatSuelo")]
        public async Task<IActionResult> PRONAT_Registro_CatSuelo([FromBody] PRONAT_CatSueloDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Registro_CatSuelo(item), "PRONAT/RegistroPRONAT_CatSuelo Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_Registro_CatSubSuelo")]
        public async Task<IActionResult> PRONAT_Registro_CatSubSuelo([FromBody] PRONAT_CatSubSueloDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Registro_CatSubSuelo(item), "PRONAT/RegistroPRONAT_CatSubSuelo Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_Registro_CatJornal")]
        public async Task<IActionResult> PRONAT_Registro_CatJornal([FromBody] PRONAT_CatJornalDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Registro_CatJornal(item), "PRONAT/RegistroPRONAT_CatJornal Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_Registro_CatClima")]
        public async Task<IActionResult> PRONAT_Registro_CatClima([FromBody] PRONAT_CatClimaDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Registro_CatClima(item), "PRONAT/RegistroPRONAT_CatClima Exitoso");
        }
        [HttpPost]
        [Route("PRONAT_Registro_CatSistemaProductivo")]
        public async Task<IActionResult> PRONAT_Registro_CatSistemaProductivo([FromBody] PRONAT_CatSistemaProductivoDTO item)
        {
            return await HandleAsync(async () => await _iCatalogosService.PRONAT_Registro_CatSistemaProductivo(item), "PRONAT/RegistroPRONAT_CatSistemaProductivo Exitoso");
        }
    


        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatTipoComercializacion")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatTipoComercializacion()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatTipoComercializacion(), "PRONAT/Leer_Lista_PRONAT_CatTipoComercializacion Exitoso");
        }


        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatEtapa")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatEtapa()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatEtapa(), "PRONAT/Leer_Lista_PRONAT_CatEtapa Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatPractica")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatPractica()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatPractica(), "PRONAT/Leer_Lista_PRONAT_CatPractica Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatTipoManejo")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatTipoManejo()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatTipoManejo(), "PRONAT/Leer_Lista_PRONAT_CatTipoManejo Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatInsumo")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatInsumo()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatInsumo(), "PRONAT/Leer_Lista_PRONAT_CatInsumo Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatCicloAgricola")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatCicloAgricola()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatCicloAgricola(), "PRONAT/Leer_Lista_PRONAT_CatCicloAgricola Exitoso");
        }


        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatRegimenHidricoInst")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatRegimenHidricoInst()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatRegimenHidricoInst(), "PRONAT/Leer_Lista_PRONAT_CatRegimenHidricoInst Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatColorSemilla")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatColorSemilla()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatColorSemilla(), "PRONAT/Leer_Lista_PRONAT_CatColorSemilla Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatRazaCultivo")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatRazaCultivo()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatRazaCultivo(), "PRONAT/Leer_Lista_PRONAT_CatRazaCultivo Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatTipoSiniestro")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatTipoSiniestro()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatTipoSiniestro(), "PRONAT/Leer_Lista_PRONAT_CatTipoSiniestro Exitoso");
        }


        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatPorcentajeSiniestro")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatPorcentajeSiniestro()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatPorcentajeSiniestro(), "PRONAT/Leer_Lista_PRONAT_CatPorcentajeSiniestro Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatDestinoProduccion")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatDestinoProduccion()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatDestinoProduccion(), "PRONAT/Leer_Lista_PRONAT_CatDestinoProduccion Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatMeses")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatMeses()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatPRONAT_CatMeses(), "PRONAT/Leer_Lista_PRONAT_CatMeses Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatUnidad")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatUnidad()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatPRONAT_CatUnidad(), "PRONAT/Leer_Lista_PRONAT_CatUnidad Exitoso");
        }

        [HttpGet]
        [Route("Leer_Lista_PRONAT_CatLimiteRendimientoEntidad")]
        public async Task<IActionResult> Leer_Lista_PRONAT_CatLimiteRendimientoEntidad()
        {
            return await HandleAsync(async () => await _iCatalogosService.Leer_Lista_PRONAT_CatLimiteRendimientoEntidad(), "PRONAT/Leer_Lista_PRONAT_CatLimiteRendimientoEntidad Exitoso");
        }

        [HttpGet]
        [Route("Leer_Catalogos_Instrumento_Leche")]
        public async Task<IActionResult> Leer_Catalogos_Instrumento_Leche()
        {
            return await HandleAsync(async () =>
            {
                CatalogosInstrumentoLeche catalogos = new CatalogosInstrumentoLeche();
                catalogos.TipoOrdena = await _iCatalogosService.Leer_Lista_PRONAT_CatTipoOrdena();
                catalogos.Meses = await _iCatalogosService.Leer_Lista_PRONAT_CatPRONAT_CatMeses();
                catalogos.Climas = await _iCatalogosService.Leer_Lista_PRONAT_CatClima();
                catalogos.SistemaProductivo = await _iCatalogosService.Leer_Lista_PRONAT_CatSistemaProductivo();
                catalogos.CampanasZoosanitarias = await _iCatalogosService.Leer_Lista_PRONAT_CatCampanasZoosanitarias();
                catalogos.CanalComercializacion = await _iCatalogosService.Leer_Lista_PRONAT_CatCanalComercializacion();
                catalogos.MetodoReproduccion = await _iCatalogosService.Leer_Lista_PRONAT_CatMetodoReproduccion();
                catalogos.PracticasLeche = await _iCatalogosService.Leer_Lista_PRONAT_CatPracticasLeche();
                catalogos.RazasHato = await _iCatalogosService.Leer_Lista_PRONAT_CatRazasHato();
                catalogos.RegimenAgrarioLeche = await _iCatalogosService.Leer_Lista_PRONAT_CatRegimenAgrarioLeche();
                catalogos.RegimenPropiedad = await _iCatalogosService.Leer_Lista_PRONAT_CatRegimenPropiedad();
                catalogos.SistemaAlimentacion = await _iCatalogosService.Leer_Lista_PRONAT_CatSistemaAlimentacion();
                catalogos.TipoLeche = await _iCatalogosService.Leer_Lista_PRONAT_CatTipoLeche();

                catalogos.ActividadExtra = await _iCatalogosService.Leer_Lista_PRONAT_CatActividadExtra();
                catalogos.Asociacion = await _iCatalogosService.Leer_Lista_PRONAT_CatAsociacion();
                catalogos.Bioinsumos = await _iCatalogosService.Leer_Lista_PRONAT_CatBioinsumos();
                catalogos.CausaDesecho = await _iCatalogosService.Leer_Lista_PRONAT_CatCausaDesecho();
                catalogos.DiagnosticoMastitis = await _iCatalogosService.Leer_Lista_PRONAT_CatDiagnosticoMastitis();
                catalogos.EnfermedadTrastorno = await _iCatalogosService.Leer_Lista_PRONAT_CatEnfermedadTrastorno();
                catalogos.FuenteAguaAgr = await _iCatalogosService.Leer_Lista_PRONAT_CatFuenteAguaAgr();
                catalogos.FuenteAguaGan = await _iCatalogosService.Leer_Lista_PRONAT_CatFuenteAguaGan();
                catalogos.Genero = await _iCatalogosService.Leer_Lista_PRONAT_CatGenero();
                catalogos.IdentificacionAnimales = await _iCatalogosService.Leer_Lista_PRONAT_CatIdentificacionAnimales();
                catalogos.Infraestructura = await _iCatalogosService.Leer_Lista_PRONAT_CatInfraestructura();
                catalogos.PracticaOrdena = await _iCatalogosService.Leer_Lista_PRONAT_CatPracticaOrdena();
                catalogos.Producto = await _iCatalogosService.Leer_Lista_PRONAT_CatProducto();
                catalogos.QuienInsemina = await _iCatalogosService.Leer_Lista_PRONAT_CatQuienInsemina();
                catalogos.RealizaEmpadre = await _iCatalogosService.Leer_Lista_PRONAT_CatRealizaEmpadre();
                catalogos.SistemaPastoreo = await _iCatalogosService.Leer_Lista_PRONAT_CatSistemaPastoreo();
                catalogos.TenenciaTanque = await _iCatalogosService.Leer_Lista_PRONAT_CatTenenciaTanque();
                catalogos.TipoOrdenadora = await _iCatalogosService.Leer_Lista_PRONAT_CatTipoOrdenadora();
                catalogos.TipoRegistro = await _iCatalogosService.Leer_Lista_PRONAT_CatTipoRegistro();
                catalogos.TipoSuplementacion = await _iCatalogosService.Leer_Lista_PRONAT_CatTipoSuplementacion();
                catalogos.OtrosIngresos = await _iCatalogosService.Leer_Lista_PRONAT_CatOtrosIngresos();

                return catalogos;
            }, "PRONAT/Leer_Catalogos_Instrumento_Leche Exitoso");
        }


        [HttpGet]
        [Route("Leer_Catalogos_Instrumento_Frijol")]
        public async Task<IActionResult> Leer_Catalogos_Instrumento_Frijol()
        {
            return await HandleAsync(async () =>
            {
                CatalogosInstrumentoFrijol catalogos = new CatalogosInstrumentoFrijol();
                catalogos.ArregloSiembra = await _iCatalogosService.Leer_Lista_PRONAT_CatArregloSiembra();
                catalogos.CategoriaSemilla = await _iCatalogosService.Leer_Lista_PRONAT_CatCategoriaSemilla();
                catalogos.ColorSemilla = await _iCatalogosService.Leer_Lista_PRONAT_CatColorSemillaFrijol();
                catalogos.ColorVariedadSemilla = await _iCatalogosService.Leer_Lista_PRONAT_CatColorVariedadSemilla();
                catalogos.Especies = await _iCatalogosService.Leer_Lista_PRONAT_CatEspecie();
                catalogos.Etapas = await _iCatalogosService.Leer_Lista_PRONAT_CatEtapaFrijol();
                catalogos.HabitoCrecimiento = await _iCatalogosService.Leer_Lista_PRONAT_CatHabitoCrecimiento();
                catalogos.Meses = await _iCatalogosService.Leer_Lista_PRONAT_CatPRONAT_CatMeses();
                catalogos.Manejos = await _iCatalogosService.Leer_Lista_PRONAT_CatManejo();
                catalogos.Insumos = await _iCatalogosService.Leer_Lista_PRONAT_CatInsumoFrijol();
                catalogos.Practicas = await _iCatalogosService.Leer_Lista_PRONAT_CatPracticaFrijol();
                catalogos.RegimenHidrico = await _iCatalogosService.Leer_Lista_PRONAT_CatRegimenHidricoFrijol();
                catalogos.CicloAgricola = await _iCatalogosService.Leer_Lista_PRONAT_CatCicloAgricola();
                catalogos.Texturas = await _iCatalogosService.Leer_Lista_PRONAT_CatTextura();
                catalogos.PorcentajeSiniestro = await _iCatalogosService.Leer_Lista_PRONAT_CatPorcentajeSiniestro();
                catalogos.TipoSiniestro = await _iCatalogosService.Leer_Lista_PRONAT_CatTipoSiniestro();
                catalogos.Labores = await _iCatalogosService.Leer_Lista_PRONAT_LaboresFrijol();
                return catalogos;
            }, "PRONAT/Leer_Catalogos_Instrumento_Frijol Exitoso");
        }

        [HttpGet]
        [Route("Leer_Catalogos_Instrumento_Miel")]
        public async Task<IActionResult> Leer_Catalogos_Instrumento_Miel()
        {
            CatalogosInstrumentoMiel catalogos = new CatalogosInstrumentoMiel();
            var rsp = new Response<CatalogosInstrumentoMiel>();
            try
            {
                catalogos.EspeciesMeliponinos = await _iCatalogosService.Leer_Lista_PRONAT_CatEspeciesMeliponinos();
                catalogos.IncrementoColonia = await _iCatalogosService.Leer_Lista_PRONAT_CatIncrementoColonia();
                catalogos.IncrementoColoniaMeliponina= await _iCatalogosService.Leer_Lista_PRONAT_CatIncrementoColoniaMeliponina();
                catalogos.Limites = await _iCatalogosService.Leer_Lista_PRONAT_CatLimites();
                catalogos.TiposLimite = await _iCatalogosService.Leer_Lista_PRONAT_CatTipoLimite();
                catalogos.TiposSistema = await _iCatalogosService.Leer_Lista_PRONAT_CatTipoSistema();
                catalogos.MaterialAhumador = await _iCatalogosService.Leer_Lista_PRONAT_CatMaterialAhumador();
                catalogos.PresenciaAgroquimicos = await _iCatalogosService.Leer_Lista_PRONAT_CatPresenciaAgroquimicos();
                catalogos.PrimerColonia = await _iCatalogosService.Leer_Lista_PRONAT_CatPrimerColonia();
                catalogos.Productos = await _iCatalogosService.Leer_Lista_PRONAT_CatProductos();
                catalogos.RazaApis = await _iCatalogosService.Leer_Lista_PRONAT_CatRazaApis();
                catalogos.Servicios = await _iCatalogosService.Leer_Lista_PRONAT_CatServicios();
                catalogos.TipoCaja = await _iCatalogosService.Leer_Lista_PRONAT_CatTipoCaja();
                catalogos.TipoMeliponario = await _iCatalogosService.Leer_Lista_PRONAT_CatTipoMeliponario();
                catalogos.TratamientosDentro = await _iCatalogosService.Leer_Lista_PRONAT_CatTratamientosDentro();
                catalogos.TratamientosFuera = await _iCatalogosService.Leer_Lista_PRONAT_CatTratamientosFuera();
                catalogos.UbicacionMeliponario = await _iCatalogosService.Leer_Lista_PRONAT_CatUbicacionMeliponario();
                catalogos.PracticasAgroecologicas = await _iCatalogosService.Leer_Lista_PRONAT_CatPracticasAgroecologicas();
                catalogos.Plagas= await _iCatalogosService.Leer_Lista_PRONAT_CatPlagas();
                catalogos.TratamientosDentroCaja = await _iCatalogosService.Leer_Lista_PRONAT_CatTratamientosDentroCaja();
                catalogos.TratamientosFueraCaja = await _iCatalogosService.Leer_Lista_PRONAT_CatTratamientosFueraCaja();

                rsp.status = true;
                rsp.msg = "PRONAT/Leer_Catalogos_Instrumento_Miel Exitoso";
                rsp.value = catalogos;
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

    }
}