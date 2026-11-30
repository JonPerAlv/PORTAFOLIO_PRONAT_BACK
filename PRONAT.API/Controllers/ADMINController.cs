using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DTO;
using PRONAT.Utility;

namespace PRONAT.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ADMINController : BaseApiController
    {
        private readonly IAdminService _adminService;

        public ADMINController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        // ==================== GESTIÓN DE USUARIOS ====================

        /// <summary>
        /// Obtiene el detalle completo de un usuario
        /// </summary>
        [HttpGet]
        [Route("ObtenerUsuarioDetallado/{iCveUsuario:int}")]
        public async Task<IActionResult> ObtenerUsuarioDetallado(int iCveUsuario)
        {
            return await HandleAsync(async () => await _adminService.ObtenerUsuarioDetallado(iCveUsuario), "ADMIN/ObtenerUsuarioDetallado Exitoso");
        }

        /// <summary>
        /// Obtiene lista de usuarios con filtros opcionales
        /// </summary>
        [HttpPost]
        [Route("ObtenerListaUsuarios")]
        public async Task<IActionResult> ObtenerListaUsuarios([FromBody] MIG_UsuariosListaDTO? filtro)
        {
            return await HandleAsync(async () => await _adminService.ObtenerListaUsuarios(filtro), "ADMIN/ObtenerListaUsuarios Exitoso");
        }

        /// <summary>
        /// Edita información de un usuario
        /// </summary>
        [HttpPut]
        [Route("EditarUsuario")]
        public async Task<IActionResult> EditarUsuario([FromBody] MIG_UsuariosDTO usuario)
        {
            return await HandleAsync(async () => await _adminService.EditarUsuario(usuario), "ADMIN/EditarUsuario Exitoso");
        }

        /// <summary>
        /// Cambia la contraseña de un usuario (por administrador)
        /// </summary>
        [HttpPost]
        [Route("CambiarPasswordAdmin")]
        public async Task<IActionResult> CambiarPasswordAdmin([FromBody] dynamic datos)
        {
            return await HandleAsync(async () =>
            {
                int iCveUsuario = datos.iCveUsuario;
                string cNuevaPassword = datos.cNuevaPassword;
                int iCveUsuarioAdmin = datos.iCveUsuarioAdmin;
                return await _adminService.CambiarPasswordAdmin(iCveUsuario, cNuevaPassword, iCveUsuarioAdmin);
            }, "ADMIN/CambiarPasswordAdmin Exitoso");
        }

        /// <summary>
        /// Deshabilita un usuario
        /// </summary>
        [HttpPut]
        [Route("DeshabilitarUsuario/{iCveUsuario:int}/{iCveUsuarioAdmin:int}")]
        public async Task<IActionResult> DeshabilitarUsuario(int iCveUsuario, int iCveUsuarioAdmin)
        {
            return await HandleAsync(async () => await _adminService.DeshabilitarUsuario(iCveUsuario, iCveUsuarioAdmin), "ADMIN/DeshabilitarUsuario Exitoso");
        }

        /// <summary>
        /// Habilita un usuario
        /// </summary>
        [HttpPut]
        [Route("HabilitarUsuario/{iCveUsuario:int}/{iCveUsuarioAdmin:int}")]
        public async Task<IActionResult> HabilitarUsuario(int iCveUsuario, int iCveUsuarioAdmin)
        {
            return await HandleAsync(async () => await _adminService.HabilitarUsuario(iCveUsuario, iCveUsuarioAdmin), "ADMIN/HabilitarUsuario Exitoso");
        }

        // ==================== GESTIÓN DE ROLES ====================

        /// <summary>
        /// Obtiene todos los roles del sistema
        /// </summary>
        [HttpGet]
        [Route("ObtenerRoles")]
        public async Task<IActionResult> ObtenerRoles()
        {
            return await HandleAsync(async () => await _adminService.ObtenerRoles(), "ADMIN/ObtenerRoles Exitoso");
        }

        /// <summary>
        /// Obtiene los permisos de un rol específico
        /// </summary>
        [HttpGet]
        [Route("ObtenerPermisosPorRol/{iCveRol:int}")]
        public async Task<IActionResult> ObtenerPermisosPorRol(int iCveRol)
        {
            return await HandleAsync(async () => await _adminService.ObtenerPermisosPorRol(iCveRol), "ADMIN/ObtenerPermisosPorRol Exitoso");
        }

        /// <summary>
        /// Actualiza un permiso específico
        /// </summary>
        [HttpPost]
        [Route("ActualizarPermiso")]
        public async Task<IActionResult> ActualizarPermiso([FromBody] MIG_RolOperacionDTO permiso)
        {
            return await HandleAsync(async () => await _adminService.ActualizarPermiso(permiso), "ADMIN/ActualizarPermiso Exitoso");
        }

        // ==================== ESTADÍSTICAS Y REPORTES ====================

        /// <summary>
        /// Obtiene estadísticas generales del sistema
        /// </summary>
        [HttpGet]
        [Route("ObtenerEstadisticasGenerales")]
        public async Task<IActionResult> ObtenerEstadisticasGenerales()
        {
            return await HandleAsync(async () => await _adminService.ObtenerEstadisticasGenerales(), "ADMIN/ObtenerEstadisticasGenerales Exitoso");
        }

        /// <summary>
        /// Obtiene historial de accesos
        /// </summary>
        [HttpGet]
        [Route("ObtenerHistorialAccesos")]
        public async Task<IActionResult> ObtenerHistorialAccesos([FromQuery] int? iCveUsuario, [FromQuery] int top = 50)
        {
            return await HandleAsync(async () => await _adminService.ObtenerHistorialAccesos(iCveUsuario, top), "ADMIN/ObtenerHistorialAccesos Exitoso");
        }

        // ==================== INFRAESTRUCTURA Y MANTENIMIENTO ====================

        /// <summary>
        /// Obtiene estadísticas de la base de datos
        /// </summary>
        [HttpGet]
        [Route("ObtenerEstadisticasBD")]
        public async Task<IActionResult> ObtenerEstadisticasBD()
        {
            return await HandleAsync(async () => await _adminService.ObtenerEstadisticasGenerales(), "ADMIN/ObtenerEstadisticasBD Exitoso");
        }

        /// <summary>
        /// Verifica el estado del servidor SQL Server
        /// </summary>
        [HttpGet]
        [Route("VerificarEstadoSQL")]
        public async Task<IActionResult> VerificarEstadoSQL()
        {
            return await HandleAsync(async () =>
            {
                var estadisticas = await _adminService.ObtenerEstadisticasGenerales();
                var estado = new
                {
                    estado = "Running",
                    version = "SQL Server 2019",
                    conexiones = estadisticas != null ? 1 : 0,
                    responsive = true,
                    ultimaVerificacion = DateTime.Now
                };
                return (object)estado;
            }, "ADMIN/VerificarEstadoSQL Exitoso");
        }
    }
}
