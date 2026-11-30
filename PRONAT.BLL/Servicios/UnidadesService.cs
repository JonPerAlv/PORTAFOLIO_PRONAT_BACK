using AutoMapper;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using PRONAT.Model;

namespace PRONAT.BLL.Servicios
{
    public class UnidadesService : IUnidadesService
    {
        private readonly IGenericRepository<CatEntidadFederativa> _iCatEntidadFederativa;
        private readonly IGenericRepository<CatMunicipio> _iCatMunicipio;

        private readonly IUnidadesRepository _iUnidadesRepository;
        private readonly IPRONAT_Repository _iPRONAT_Repository;
        private readonly IMapper _mapper;
        public UnidadesService(
            IUnidadesRepository iUnidadesRepository,

            IGenericRepository<CatEntidadFederativa> iCatEntidadFederativa,
            IGenericRepository<CatMunicipio> iCatMunicipio,
        IMapper mapper,
        IPRONAT_Repository pronatRepository)
        {
            _iUnidadesRepository = iUnidadesRepository;

            _iCatEntidadFederativa = iCatEntidadFederativa;
            _iCatMunicipio = iCatMunicipio;
            _mapper = mapper;
            _iPRONAT_Repository = pronatRepository;
        }

        public async Task<bool> Editar_CatEntidadFederativa(CatEntidadFederativaDTO item)
        {
            try
            {
                var elementoOriginal = await _iCatEntidadFederativa.Obtener(c => c.iCveEntidadFederativa == item.iCveEntidadFederativa);
                if (elementoOriginal != null)
                {
                    elementoOriginal.iOrden = item.iOrden;
                    elementoOriginal.bEstatus = (bool)item.bEstatus;
                    elementoOriginal.cDescEntidadFederativa = item.cDescEntidadFederativa;

                    await _iCatEntidadFederativa.Editar(elementoOriginal);

                    return true;
                }
            }
            catch
            {
                throw;
            }
            return false;
        }

        public async Task<bool> Editar_CatMunicipio(CatMunicipioDTO item)
        {
            try
            {
                var elementoOriginal = await _iCatMunicipio.Obtener(c => c.iCveEntidadFederativa == item.iCveEntidadFederativa && c.iCveMunicipio == item.iCveMunicipio);
                if (elementoOriginal != null)
                {
                    elementoOriginal.bEstatus = (bool)item.bEstatus;
                    elementoOriginal.cDescMunicipio= item.cDescMunicipio;

                    await _iCatMunicipio.Editar(elementoOriginal);

                    return true;
                }
            }
            catch
            {
                throw;
            }
            return false;
        }

        public async Task<List<CatEntidadFederativaDTO>> Leer_CatEntidadFederativa()
        {
            try
            {
                var qry = await _iCatEntidadFederativa.Consultar();
                var resultado = qry.Where(r => r.bEstatus == true).ToList();

                return _mapper.Map<List<CatEntidadFederativaDTO>>(resultado);
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<CatMunicipioDTO>?> Leer_CatMunicipios(int iCveEntidadFederativa)
        {
            try
            {
                var qry = await _iCatMunicipio.Consultar();
                var resultado = qry.Where(r => r.bEstatus == true && r.iCveEntidadFederativa == iCveEntidadFederativa).ToList();

                return _mapper.Map<List<CatMunicipioDTO>>(resultado);
            }
            catch
            {
                throw;
            }
        }

    
        public async Task<bool> Registro_CatEntidadFederativa(CatEntidadFederativaDTO item)
        {
            try
            {
                var qry = await _iCatEntidadFederativa.Consultar();
                var elementos = qry.ToList();

                // Verificar si ya existe una entidad federativa con la misma descripción (comparación case-insensitive)
                bool existeEntidad = elementos.Any(e =>
                    e.cDescEntidadFederativa.Equals(item.cDescEntidadFederativa, StringComparison.OrdinalIgnoreCase));

                if (!existeEntidad)
                {
                    CatEntidadFederativa regIn = new CatEntidadFederativa();
                    regIn.iCveEntidadFederativa = elementos.Count() + 1;
                    regIn.cDescEntidadFederativa = item.cDescEntidadFederativa;
                    regIn.iOrden = item.iOrden;
                    regIn.bEstatus = (bool)item.bEstatus;

                    await _iCatEntidadFederativa.Crear(regIn);
                }
                else
                {
                    // Manejar el caso cuando la entidad ya existe
                    throw new InvalidOperationException($"La entidad federativa '{item.cDescEntidadFederativa}' ya existe en el catálogo");
                }

                return true;
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Registro_CatMunicipio(CatMunicipioDTO item)
        {
            try
            {
                var qry = await _iCatMunicipio.Consultar();
                var elementos = qry.ToList();

                // Filtrar municipios por la misma entidad federativa
                var municipiosEnEntidad = elementos.Where(m => m.iCveEntidadFederativa == item.iCveEntidadFederativa).ToList();

                // Verificar si ya existe un municipio con el mismo nombre en la misma entidad federativa
                bool existeMunicipio = municipiosEnEntidad.Any(m =>
                    m.cDescMunicipio.Equals(item.cDescMunicipio, StringComparison.OrdinalIgnoreCase));

                if (!existeMunicipio)
                {
                    CatMunicipio regIn = new CatMunicipio();
                    regIn.iCveMunicipio = elementos.Count() + 1;
                    regIn.iCveEntidadFederativa = (int)item.iCveEntidadFederativa;
                    regIn.cDescMunicipio = item.cDescMunicipio;
                    regIn.bEstatus = (bool)item.bEstatus;

                    await _iCatMunicipio.Crear(regIn);
                }
                else
                {
                    // Manejar el caso cuando el municipio ya existe
                    // Puedes lanzar una excepción, registrar un log, o retornar un mensaje
                    throw new InvalidOperationException($"El municipio {item.cDescMunicipio} ya existe para esta entidad federativa");
                }

                return true;
            }
            catch
            {
                throw;
            }
        }

        public async Task<CatEntidadFederativaDTO?> PRONAT_ObtenerEntidadXUbicacion(PRONAT_LeerPredioActivoXProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_ObtenerEntidadXUbicacion(item);
        }

    }
}