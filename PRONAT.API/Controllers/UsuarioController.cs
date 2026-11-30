using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRONAT.BLL.Servicios;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DTO;
using PRONAT.Utility;

namespace PRONAT.API.Controllers
{
    [Route("api/[controller]")]
    public class UsuarioController : BaseApiController
    {
        private readonly IConfiguration _config;
        private readonly IUsuarioService _iUsuarioService;
        private readonly string? _secretKey;

        public UsuarioController(IUsuarioService iUsuarioService,
                                 IConfiguration config)
        {
            _iUsuarioService = iUsuarioService;
            _secretKey = config.GetSection("settings").GetSection("secretkey").ToString();
            _config = config;
        }

        //[Authorize]
        [HttpGet]
        [Route("Detalle/{iCveUsuario:int}")]
        public async Task<IActionResult> Detalle(int iCveUsuario)
        {
            return await HandleAsync(async () => await _iUsuarioService.Detalle(iCveUsuario), "Usuario/Detalle Exitoso");
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("IniciarSesion")]
        public async Task<IActionResult> IniciarSesion([FromBody] MIG_UsuariosLoginDTO login)
        {
            try
            {
                var usuarioLogeado = await _iUsuarioService._IniciarSesion(login, _config);

                if (usuarioLogeado != null)
                {
                    return ResponseHelper.GetSuccessResponse(usuarioLogeado, "Login exitoso");
                }
                else
                {
                    return ResponseHelper.GetErrorValidacion("Usuario o contraseña incorrecto");
                }
            }
            catch (Exception ex)
            {
                return ResponseHelper.GetErrorResponse(ex);
            }
        }

        //[Authorize]
        [HttpGet]
        [Route("LeerPermisos/{iCveUsuario:int}")]
        public async Task<IActionResult> LeerPermisos(int iCveUsuario)
        {
            return await HandleAsync(async () => await _iUsuarioService.Detalle(iCveUsuario), "Usuario/LeerPermisos Exitoso");
        }

        //[Authorize]
        [HttpGet]
        [Route("LeerRolPermisos/{iCveRol:int}")]
        public async Task<IActionResult> LeerRolPermisos(int iCveRol)
        {
            return await HandleAsync(async () => await _iUsuarioService.LeerRolPermisos(iCveRol), "SIMS/LeerRolPermisos Exitoso");
        }

        //[Authorize]
        [HttpPost]
        [Route("RenewToken")]
        public async Task<IActionResult> RenewToken([FromBody] MIG_UsuariosAccesoDTO sesion)
        {
            try
            {
                var tokenRenew = await _iUsuarioService._RenewToken(sesion, _config);

                if (tokenRenew != null)
                {
                    return ResponseHelper.GetSuccessResponse(tokenRenew, "_RenewToken exitoso");
                }
                else
                {
                    return ResponseHelper.GetErrorValidacion("tokenRenew incorrecto");
                }
            }
            catch (Exception ex)
            {
                return ResponseHelper.GetErrorResponse(ex);
            }
        }

        // //[Authorize]
        [HttpPut]
        [Route("RestartUsuariosPass")]
        public async Task<IActionResult> RestartUsuariosPass()
        {
            return await HandleAsync(async () =>
            {
                await _iUsuarioService.RestartUsuariosPass();
                return (object)true;
            }, "Usuario/RestartUsuariosPass Exitoso");
        }

        [HttpGet]
        [Route("ValidarToken")]
        public async Task<IActionResult> ValidarToken([FromQuery] string token)
        {
            return await HandleAsync(async () => await this._iUsuarioService.ValidarToken(token, _config), "Usuario/ValidarToken Exitoso");
        }


        [Authorize]
        [HttpPut]
        [Route("cambiarPassword")]
        public async Task<IActionResult> cambiarPassword([FromBody] CambioPasswordDTO usuario)
        {
            return await HandleAsync(async () =>
            {
                await _iUsuarioService.cambiarPassword(usuario);
                return (object)true;
            }, "Usuario/cambiarPassword Exitoso");
        }


        [HttpPost]
        [Route("MIG_Usuario_EditarEmail")]
        public async Task<IActionResult> MIG_Usuario_EditarEmail([FromBody] MIG_UsuariosDTO item)
        {
            return await HandleAsync(async () => await _iUsuarioService.MIG_Usuario_EditarEmail(item), "Usuario/MIG_Usuario_EditarEmail Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_RestaurarPassword")]
        public async Task<IActionResult> PRONAT_RestaurarPassword([FromBody] PRONAT_LeerListaUsuariosDTO item)
        {
            return await HandleAsync(async () => await _iUsuarioService.PRONAT_RestaurarPassword(item), "Usuario/PRONAT_RestaurarPassword Exitoso");
        }

        [HttpPost]
        [Route("PRONAT_RestaurarUsuarioEstatus")]
        public async Task<IActionResult> PRONAT_RestaurarUsuarioEstatus([FromBody] PRONAT_LeerListaUsuariosDTO item)
        {
            return await HandleAsync(async () => await _iUsuarioService.PRONAT_RestaurarUsuarioEstatus(item), "Usuario/PRONAT_RestaurarUsuarioEstatus Exitoso");
        }



        [HttpGet]
        [Route("PRONAT_LeerListaUsuarios/{iCveEntidadFederativa:int}")]
        public async Task<IActionResult> PRONAT_LeerListaUsuarios(int? iCveEntidadFederativa)
        {
            return await HandleAsync(async () => await _iUsuarioService.PRONAT_LeerListaUsuarios(iCveEntidadFederativa), "SIMS/PRONAT_LeerListaUsuarios Exitoso");
        }


    }

}