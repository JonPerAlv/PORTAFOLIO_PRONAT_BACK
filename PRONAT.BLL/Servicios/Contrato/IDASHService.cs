using PRONAT.DTO;

namespace PRONAT.BLL.Servicios.Contrato
{
    public interface IDASHService
    {
        Task<PRONAT_DASH_TotalesDTO?> PRONAT_DASH_ObtenTotales(PRONAT_DASH_FiltrosDTO item);
        Task<List<PRONAT_DASH_DetalleCultivosDTO>?> PRONAT_DASH_DetalleCultivos(PRONAT_DASH_FiltrosDTO item);
        Task<List<PRONAT_DASH_GetProductoresInAreaPorSexoDTO>?> PRONAT_GetProductoresInAreaPorSexo(PRONAT_DASH_FiltroCuadranteDTO item);
        Task<List<PRONAT_DASH_GetECAsInAreaDTO>?> PRONAT_DASH_GetECAsInArea(PRONAT_DASH_FiltroCuadranteDTO item);
        Task<object?> PRONAT_ObtenerTopCultivosPorEntidadActivos(PRONAT_DASH_FiltrosDTO item);
        Task<object?> PRONAT_ObtenerConteosPorEntidadActivos(PRONAT_DASH_FiltrosDTO item);
        Task<object?> PRONAT_ObtenerConteosEntidadCultivoActivos();
        Task<object?> PRONAT_ObteneTecnicosActivos(PRONAT_DASH_FiltrosDTO item);
        Task<object?> PRONAT_ObteneECASActivos(PRONAT_DASH_FiltrosDTO item);
        Task<object?> PRONAT_ObteneProductoresActivos(PRONAT_DASH_FiltrosDTO item);
        Task<object?> PRONAT_ConteoDashInicio(PRONAT_TecnicoDTO item);
    }
}