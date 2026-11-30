using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRONAT.BLL.Servicios;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DTO;
using PRONAT.Model;
using PRONAT.Utility;

namespace PRONAT.API.Controllers
{
    [Route("api/[controller]")]
    public class MIGController : BaseApiController
    {
        private readonly IMIGService _iMIGService;

        public MIGController(IMIGService iMIGService)
        {
            _iMIGService = iMIGService;
        }

        [HttpPut]
        [Route("Editar_MIG_CatEstatusPage")]
        public async Task<IActionResult> Editar_MIG_CatEstatusPage(MIG_CatEstatusPageDTO item)
        {
            return await HandleAsync(async () => await _iMIGService.Editar_MIG_CatEstatusPage(item), "MIG/Editar_MIG_CatEstatusPage Exitoso");
        }

        [HttpGet]
        [Route("Leer_MIG_CatEstatusPage")]
        public async Task<IActionResult> Leer_MIG_CatEstatusPage()
        {
            return await HandleAsync(async () => await _iMIGService.Leer_MIG_CatEstatusPage(), "MIG/Leer_MIG_CatEstatusPage Exitoso");
        }

        [HttpGet]
        [Route("Leer_MIG_CatEstatusRol")]
        public async Task<IActionResult> Leer_MIG_CatEstatusRol()
        {
            return await HandleAsync(async () => await _iMIGService.Leer_MIG_CatEstatusRol(), "MIG/Leer_MIG_CatEstatusRol Exitoso");
        }

        [HttpGet]
        [Route("Leer_MIG_CatEstatusUsuarios")]
        public async Task<IActionResult> Leer_MIG_CatEstatusUsuarios()
        {
            return await HandleAsync(async () => await _iMIGService.Leer_MIG_CatEstatusUsuarios(), "MIG/Leer_MIG_CatEstatusUsuarios Exitoso");
        }

        [HttpGet]
        [Route("Leer_MIG_CatHerramienta")]
        public async Task<IActionResult> Leer_MIG_CatHerramienta()
        {
            return await HandleAsync(async () => await _iMIGService.Leer_MIG_CatHerramienta(), "MIG/Leer_MIG_CatHerramienta Exitoso");
        }

        [HttpGet]
        [Route("Leer_MIG_CatPagina")]
        public async Task<IActionResult> Leer_MIG_CatPagina()
        {
            return await HandleAsync(async () => await _iMIGService.Leer_MIG_CatPagina(), "MIG/Leer_MIG_CatPagina Exitoso");
        }

        [HttpGet]
        [Route("Leer_MIG_CatRol")]
        public async Task<IActionResult> Leer_MIG_CatRol()
        {
            return await HandleAsync(async () => await _iMIGService.Leer_MIG_CatRol(), "MIG/Leer_MIG_CatRol Exitoso");
        }

        [HttpPost]
        [Route("RegistroMIG_CatEstatusPage")]
        public async Task<IActionResult> RegistroMIG_CatEstatusPage([FromBody] MIG_CatEstatusPageDTO item)
        {
            return await HandleAsync(async () => await _iMIGService.RegistroMIG_CatEstatusPage(item), "MIG/RegistroMIG_CatEstatusPage Exitoso");
        }

        [HttpPost]
        [Route("RegistroMIG_CatEstatusRol")]
        public async Task<IActionResult> RegistroMIG_CatEstatusRol([FromBody] MIG_CatEstatusRolDTO item)
        {
            return await HandleAsync(async () => await _iMIGService.RegistroMIG_CatEstatusRol(item), "MIG/RegistroMIG_CatEstatusRol Exitoso");
        }

        [HttpPost]
        [Route("RegistroMIG_CatEstatusUsuarios")]
        public async Task<IActionResult> RegistroMIG_CatEstatusUsuarios([FromBody] MIG_CatEstatusUsuariosDTO item)
        {
            return await HandleAsync(async () => await _iMIGService.RegistroMIG_CatEstatusUsuarios(item), "MIG/RegistroMIG_CatEstatusUsuarios Exitoso");
        }

        [HttpPost]
        [Route("RegistroMIG_CatHerramienta")]
        public async Task<IActionResult> RegistroMIG_CatHerramienta([FromBody] MIG_CatHerramientaDTO item)
        {
            return await HandleAsync(async () => await _iMIGService.RegistroMIG_CatHerramienta(item), "MIG/RegistroMIG_CatHerramienta Exitoso");
        }

        [HttpPost]
        [Route("RegistroMIG_CatPagina")]
        public async Task<IActionResult> RegistroMIG_CatPagina([FromBody] MIG_CatPaginaDTO item)
        {
            return await HandleAsync(async () => await _iMIGService.RegistroMIG_CatPagina(item), "MIG/RegistroMIG_CatPagina Exitoso");
        }

        [HttpPost]
        [Route("RegistroMIG_CatRol")]
        public async Task<IActionResult> RegistroMIG_CatRol([FromBody] MIG_CatRolDTO item)
        {
            return await HandleAsync(async () => await _iMIGService.RegistroMIG_CatRol(item), "MIG/RegistroMIG_CatRol Exitoso");
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("VerificarConexionAPI")]
        public Task<IActionResult> VerificarConexionAPI()
        {
            return Task.FromResult<IActionResult>(Ok(new Response<bool>
            {
                status = true,
                msg = "Conexion API Exitosa",
                value = true
            }));
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("VerificarConexionBD")]
        public async Task<IActionResult> VerificarConexionBD()
        {
            return await HandleAsync(async () =>
            {
                var verificacion = await _iMIGService.VerificarEstatusBD_Page();
                if (verificacion == null)
                {
                    throw new Exception("Sin conexion a BD");
                }
                return verificacion.iCveCatEstatusPage ?? 0;
            }, "MIG/VerificarConexionBD Exitoso");
        }


        [HttpPut]
        [Route("Editar_Cat_PerfilAcademico")]
        public async Task<IActionResult> Editar_Cat_PerfilAcademico([FromBody] Cat_PerfilAcademicoDTO item)
        {
            return await HandleAsync(async () => await _iMIGService.Editar_Cat_PerfilAcademico(item), "MIG/Editar_Cat_PerfilAcademico Exitoso");
        }

        [HttpPost]
        [Route("RegistroCat_PerfilAcademico")]
        public async Task<IActionResult> RegistroCat_PerfilAcademico([FromBody] Cat_PerfilAcademicoDTO item)
        {
            return await HandleAsync(async () => await _iMIGService.RegistroCat_PerfilAcademico(item), "MIG/RegistroCat_PerfilAcademico Exitoso");
        }

        [HttpGet]
        [Route("Leer_Cat_PerfilAcademico")]
        public async Task<IActionResult> Leer_Cat_PerfilAcademico()
        {
            return await HandleAsync(async () => await _iMIGService.Leer_Cat_PerfilAcademico(), "MIG/Leer_Cat_PerfilAcademico Exitoso");
        }


        [HttpPost]
        [Route("PRONAT_LeerGeography")]
        public async Task<IActionResult> PRONAT_LeerGeography([FromBody] PRONAT_CatRegionEntidadDTO? item)
        {
            return await HandleAsync(async () => await _iMIGService.PRONAT_LeerGeography(item), "MIG/PRONAT_LeerGeography Exitoso");
        }

    }
}