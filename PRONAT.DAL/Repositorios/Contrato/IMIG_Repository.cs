using PRONAT.DTO;

namespace PRONAT.DAL.Repositorios.Contrato
{
    public interface IMIG_Repository
    {
        //Task<bool> _Registro(V_UsuarioRolDetalleDTO modelo);
        //Task<bool> _Acceso_Registro(int iCveUsuario);
        //Task<bool> _CambiarEstatus(MIG_UsuariosDTO modelo);
        Task<List<GeoEstadosDTO>?> PRONAT_LeerGeography(PRONAT_CatRegionEntidadDTO? item);

    }
}