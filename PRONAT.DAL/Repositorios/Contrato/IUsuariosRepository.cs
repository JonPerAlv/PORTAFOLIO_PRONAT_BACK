using PRONAT.DTO;
using PRONAT.Model;

namespace PRONAT.DAL.Repositorios.Contrato
{
    public interface IUsuariosRepository : IGenericRepository<MIG_Usuarios>
    {
        Task<bool> _Acceso_Registro(int iCveUsuario);

        Task<bool> _Registro(V_UsuarioRolDetalleDTO modelo);

        Task<bool> Editar_HabilitarUsuarioGuarderia2MIG(MIG_UsuariosDTO item);

        Task<List<MIG_UsuariosListaDTO>> ListaUsuarios(MIG_UsuariosListaDTO filtro);
        Task<List<PRONAT_LeerListaUsuariosDTO>?> PRONAT_LeerListaUsuarios(int? iCveEntidadFederativa);
        Task<bool> PRONAT_RestaurarPassword(PRONAT_LeerListaUsuariosDTO item);
        Task<DateTime> LeerFechaLimiteDRAKKAR();
        Task<bool> PRONAT_RestaurarUsuarioEstatus(int? iCveUsuario);
    }
}