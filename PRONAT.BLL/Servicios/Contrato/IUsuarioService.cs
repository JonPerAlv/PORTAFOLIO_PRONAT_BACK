using Microsoft.Extensions.Configuration;
using PRONAT.DTO;

namespace PRONAT.BLL.Servicios.Contrato
{
    public interface IUsuarioService
    {
        Task<List<MIG_UsuariosListaDTO>> ListaUsuarios(MIG_UsuariosListaDTO filtro);

        Task<V_UsuarioRolDetalleDTO> Detalle(int iCveUsuario);

        Task<bool> _Registro(V_UsuarioRolDetalleDTO modelo);

        Task<bool> _Acceso_Registro(int iCveUsuario);

        Task<bool> Editar(MIG_UsuariosDTO modelo);

        Task<MIG_UsuariosAccesoDTO> _IniciarSesion(MIG_UsuariosLoginDTO modelo, IConfiguration _config);

        Task<MIG_UsuariosAccesoDTO> _RenewToken(MIG_UsuariosAccesoDTO sesion, IConfiguration _config);
        Task<List<V_MIG_RolPaginaPermisosDTO>> LeerRolPermisos(int iCveRol);
        Task<bool> RestartUsuariosPass();
        Task<bool> ValidarToken(string token,IConfiguration config);
        Task<bool> Editar_RestartUsuarioPass(MIG_UsuariosDTO item);
        Task<bool> Editar_HabilitarUsuarioGuarderia2MIG(MIG_UsuariosDTO item);
        Task<bool> cambiarPassword(CambioPasswordDTO usuario);
        Task<bool> MIG_Usuario_EditarEmail(MIG_UsuariosDTO item);
        Task<List<PRONAT_LeerListaUsuariosDTO>?> PRONAT_LeerListaUsuarios(int? iCveEntidadFederativa);
        Task<bool> PRONAT_RestaurarPassword(PRONAT_LeerListaUsuariosDTO item);

        Task<bool> PRONAT_RestaurarUsuarioEstatus(PRONAT_LeerListaUsuariosDTO item);

        
    }
}