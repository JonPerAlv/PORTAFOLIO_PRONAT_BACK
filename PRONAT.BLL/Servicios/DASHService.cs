using AutoMapper;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using PRONAT.Model;
using System.Data;

namespace PRONAT.BLL.Servicios
{
    public class DASHService : IDASHService
    {
        private readonly IMapper _mapper;
        private readonly IDASH_Repository _iDASH_Repository;
        private readonly IPRONAT_Repository _iPRONAT_Repository;

        
        public DASHService(
            IMapper mapper,
            IDASH_Repository dashRepository,
            IPRONAT_Repository pronatRepository
           )
        {
            _mapper = mapper;
            _iDASH_Repository = dashRepository;
            _iPRONAT_Repository = pronatRepository;
        }

        public async Task<PRONAT_DASH_TotalesDTO?> PRONAT_DASH_ObtenTotales(PRONAT_DASH_FiltrosDTO item)
        {
            var result = await _iDASH_Repository.PRONAT_DASH_ObtenTotales(item);
            return result;
        }

        public async Task<List<PRONAT_DASH_DetalleCultivosDTO>?> PRONAT_DASH_DetalleCultivos(PRONAT_DASH_FiltrosDTO item)
        {
            var result = await _iDASH_Repository.PRONAT_DASH_DetalleCultivos(item);
            return result;
        }

        public async Task<List<PRONAT_DASH_GetProductoresInAreaPorSexoDTO>?> PRONAT_GetProductoresInAreaPorSexo(PRONAT_DASH_FiltroCuadranteDTO item)
        {
            var result = await _iDASH_Repository.PRONAT_GetProductoresInAreaPorSexo(item);
            return result;
        }

        public async Task<List<PRONAT_DASH_GetECAsInAreaDTO>?> PRONAT_DASH_GetECAsInArea(PRONAT_DASH_FiltroCuadranteDTO item)
        {
            var result = await _iDASH_Repository.PRONAT_DASH_GetECAsInArea(item);
            return result;
        }

        public async Task<object?> PRONAT_ObtenerTopCultivosPorEntidadActivos(PRONAT_DASH_FiltrosDTO item)
        {
            var result = await _iDASH_Repository.PRONAT_ObtenerTopCultivosPorEntidadActivos(item);
            return result;
        }

        public async Task<object?> PRONAT_ObtenerConteosPorEntidadActivos(PRONAT_DASH_FiltrosDTO item)
        {
            var result = await _iDASH_Repository.PRONAT_ObtenerConteosPorEntidadActivos(item);
            return result;
        }

        public async Task<object?> PRONAT_ObtenerConteosEntidadCultivoActivos()
        {
            var result = await _iDASH_Repository.PRONAT_ObtenerConteosEntidadCultivoActivos();
            return result;
        }

        public async Task<object?> PRONAT_ObteneTecnicosActivos(PRONAT_DASH_FiltrosDTO item)
        {
            var result = await _iDASH_Repository.PRONAT_ObteneTecnicosActivos(item);
            return result;
        }

        public async Task<object?> PRONAT_ObteneECASActivos(PRONAT_DASH_FiltrosDTO item)
        {
            var result = await _iDASH_Repository.PRONAT_ObteneECASActivos(item);
            return result;
        }

        public async Task<object?> PRONAT_ObteneProductoresActivos(PRONAT_DASH_FiltrosDTO item)
        {
            var result = await _iDASH_Repository.PRONAT_ObteneProductoresActivos(item);
            return result;
        }

        public async Task<object?> PRONAT_ConteoDashInicio(PRONAT_TecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_ConteoDashInicio(item);
        }
    }
}