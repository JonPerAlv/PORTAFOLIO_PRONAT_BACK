using PRONAT.DTO;

namespace PRONAT.BLL.Servicios.Contrato
{
    public interface IAdminService
    {
        // Gestión de Usuarios
        Task<V_UsuarioRolDetalleDTO> ObtenerUsuarioDetallado(int iCveUsuario);
        Task<List<MIG_UsuariosListaDTO>> ObtenerListaUsuarios(MIG_UsuariosListaDTO? filtro);
        Task<bool> EditarUsuario(MIG_UsuariosDTO usuario);
        Task<bool> CambiarPasswordAdmin(int iCveUsuario, string cNuevaPassword, int iCveUsuarioAdmin);
        Task<bool> DeshabilitarUsuario(int iCveUsuario, int iCveUsuarioAdmin);
        Task<bool> HabilitarUsuario(int iCveUsuario, int iCveUsuarioAdmin);
        
        // Gestión de Roles
        Task<List<MIG_CatRolDTO>> ObtenerRoles();
        Task<List<V_MIG_RolPaginaPermisosDTO>> ObtenerPermisosPorRol(int iCveRol);
        Task<bool> ActualizarPermiso(MIG_RolOperacionDTO permiso);
        
        // Estadísticas Admin
        Task<dynamic> ObtenerEstadisticasGenerales();
        Task<List<MIG_UsuariosAccesoDTO>> ObtenerHistorialAccesos(int? iCveUsuario, int top = 50);
    }
}
