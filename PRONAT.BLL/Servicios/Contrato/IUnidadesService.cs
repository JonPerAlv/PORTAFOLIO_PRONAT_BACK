using PRONAT.DTO;

namespace PRONAT.BLL.Servicios.Contrato
{
    public interface IUnidadesService
    {
        Task<bool> Editar_CatEntidadFederativa(CatEntidadFederativaDTO item);
        Task<bool> Editar_CatMunicipio(CatMunicipioDTO item);
        Task<List<CatEntidadFederativaDTO>?> Leer_CatEntidadFederativa();
        Task<List<CatMunicipioDTO>?> Leer_CatMunicipios(int iCveEntidadFederativa);
        Task<bool> Registro_CatEntidadFederativa(CatEntidadFederativaDTO item);
        Task<bool> Registro_CatMunicipio(CatMunicipioDTO item);
        Task<CatEntidadFederativaDTO?> PRONAT_ObtenerEntidadXUbicacion(PRONAT_LeerPredioActivoXProductorDTO item);
    }
}