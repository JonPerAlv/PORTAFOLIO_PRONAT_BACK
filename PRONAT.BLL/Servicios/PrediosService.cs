using AutoMapper;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using PRONAT.DTO.Instrumentos;

namespace PRONAT.BLL.Servicios
{
    public class PrediosService : IPrediosService
    {
        private readonly IMapper _mapper;
        private readonly IPRONAT_Repository _iPRONAT_Repository;

        public PrediosService(
            IMapper mapper,
            IPRONAT_Repository pronatRepository)
        {
            _mapper = mapper;
            _iPRONAT_Repository = pronatRepository;
        }

        public async Task<bool> PRONAT_CrearPredioXProductor(PRONAT_LeerPredioActivoXProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_CrearPredioXProductor(item);
        }

        public async Task<bool> PRONAT_EditarPredioXProductor(PRONAT_LeerPredioActivoXProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_EditarPredioXProductor(item);
        }

        public async Task<bool> PRONAT_EliminarPredioXProductor(PRONAT_LeerPredioActivoXProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_EliminarPredioXProductor(item);
        }

        public async Task<List<PRONAT_LeerPredioActivoXProductorDTO>?> PRONAT_LeerPredioActivoXProductor(PRONAT_LeerPredioActivoXProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_LeerPredioActivoXProductor(item);
        }

        public async Task<bool> PRONAT_CrearTransicionXProductor(PRONAT_LeerTransicionActivoXProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_CrearTransicionXProductor(item);
        }

        public async Task<bool> PRONAT_EditarTransicionXProductor(PRONAT_LeerTransicionActivoXProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_EditarTransicionXProductor(item);
        }

        public async Task<bool> PRONAT_EliminarTransicionXProductor(PRONAT_LeerTransicionActivoXProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_EliminarTransicionXProductor(item);
        }

        public async Task<List<PRONAT_LeerTransicionActivoXProductorDTO>?> PRONAT_LeerTransicionActivoXProductor(PRONAT_LeerTransicionActivoXProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_LeerTransicionActivoXProductor(item);
        }

        public async Task<DatosGenerales> DatosGeneralesInstrumento(int iCveTecnico, int iCveProductor, int iCveEca, int iCvePredio)
        {
            return await _iPRONAT_Repository.DatosGeneralesInstrumento(iCveTecnico, iCveProductor, iCveEca, iCvePredio);
        }

        public async Task<CatEntidadFederativaDTO?> PRONAT_ObtenerEntidadXUbicacion(PRONAT_LeerPredioActivoXProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_ObtenerEntidadXUbicacion(item);
        }
    }
}
