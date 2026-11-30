using PRONAT.DTO;

namespace PRONAT.BLL.Servicios.Contrato
{
    public interface IMIGService
    {
        Task<bool> Editar_Cat_PerfilAcademico(Cat_PerfilAcademicoDTO item);
        Task<bool> Editar_MIG_CatEstatusPage(MIG_CatEstatusPageDTO item);

        Task<bool> Editar_MIG_CatEstatusRol(MIG_CatEstatusRolDTO item);

        Task<bool> Editar_MIG_CatEstatusUsuarios(MIG_CatEstatusUsuariosDTO item);

        Task<bool> Editar_MIG_CatHerramienta(MIG_CatHerramientaDTO item);

        Task<bool> Editar_MIG_CatPagina(MIG_CatPaginaDTO item);

        Task<bool> Editar_MIG_CatRol(MIG_CatRolDTO item);
        Task<List<Cat_PerfilAcademicoDTO>?> Leer_Cat_PerfilAcademico();

        Task<List<MIG_CatEstatusPageDTO>> Leer_MIG_CatEstatusPage();

        Task<List<MIG_CatEstatusRolDTO>> Leer_MIG_CatEstatusRol();

        Task<List<MIG_CatEstatusUsuariosDTO>> Leer_MIG_CatEstatusUsuarios();

        Task<List<MIG_CatHerramientaDTO>> Leer_MIG_CatHerramienta();

        Task<List<MIG_CatPaginaDTO>> Leer_MIG_CatPagina();

        Task<List<MIG_CatRolDTO>> Leer_MIG_CatRol();
        Task<List<GeoEstadosDTO>?> PRONAT_LeerGeography(PRONAT_CatRegionEntidadDTO? item);
        Task<bool> RegistroCat_PerfilAcademico(Cat_PerfilAcademicoDTO item);

        Task<bool> RegistroMIG_CatEstatusPage(MIG_CatEstatusPageDTO item);

        Task<bool> RegistroMIG_CatEstatusRol(MIG_CatEstatusRolDTO item);

        Task<bool> RegistroMIG_CatEstatusUsuarios(MIG_CatEstatusUsuariosDTO item);

        Task<bool> RegistroMIG_CatHerramienta(MIG_CatHerramientaDTO item);

        Task<bool> RegistroMIG_CatPagina(MIG_CatPaginaDTO item);

        Task<bool> RegistroMIG_CatRol(MIG_CatRolDTO item);


        Task<MIG_EstatusPageDTO> VerificarEstatusBD_Page();
    }
}