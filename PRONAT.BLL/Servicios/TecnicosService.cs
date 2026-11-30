using AutoMapper;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using PRONAT.DTO.Instrumentos;
using PRONAT.Model;

namespace PRONAT.BLL.Servicios
{
    public class TecnicosService : ITecnicosService
    {
        private readonly IMapper _mapper;
        private readonly IPRONAT_Repository _iPRONAT_Repository;
        private readonly IGenericRepository<V_DatosTecnico> _datosTecnicoRepo;
        private readonly IGenericRepository<PRONAT_CatRegionEntidad> _regionEntidadRepo;
        private readonly IGenericRepository<CatMunicipio> _iCatMunicipio;

        public TecnicosService(
            IMapper mapper,
            IPRONAT_Repository pronatRepository,
            IGenericRepository<V_DatosTecnico> datosTecnicoRepo,
            IGenericRepository<PRONAT_CatRegionEntidad> regionEntidadRepo,
            IGenericRepository<CatMunicipio> iCatMunicipio)
        {
            _mapper = mapper;
            _iPRONAT_Repository = pronatRepository;
            _datosTecnicoRepo = datosTecnicoRepo;
            _regionEntidadRepo = regionEntidadRepo;
            _iCatMunicipio = iCatMunicipio;
        }

        public async Task<V_DatosTecnicoDTO?> Leer_V_DatosTecnico(int iCveTecnico)
        {
            var result = await _datosTecnicoRepo.Obtener(r => r.iCveTecnico == iCveTecnico);
            return _mapper.Map<V_DatosTecnicoDTO>(result);
        }

        public async Task<List<V_DatosTecnicoDTO>?> PRONAT_Leer_Lista_V_DatosTecnico(PRONAT_TecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_Leer_Lista_V_DatosTecnico(item);
        }

        public async Task<List<V_DatosTecnico_ConteosDTO>?> PRONAT_Leer_Lista_V_DatosTecnico_Conteos(PRONAT_TecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_Leer_Lista_V_DatosTecnico_Conteos(item);
        }

        public async Task<bool> PRONAT_ADD_V_DatosTecnico(V_DatosTecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_ADD_V_DatosTecnico(item);
        }

        public async Task<bool> PRONAT_Editar_V_DatosTecnico(V_DatosTecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_Editar_V_DatosTecnico(item);
        }

        public async Task<bool> PRONAT_DarDeBajaTecnico(PRONAT_TecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_DarDeBajaTecnico(item);
        }

        public async Task<bool> PRONAT_ReincorporarTecnico(PRONAT_TecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_ReincorporarTecnico(item);
        }

        public async Task<bool> PRONAT_ValidarTecnico(PRONAT_TecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_ValidarTecnico(item);
        }

        public async Task<bool> PRONAT_Actualizar_EstatusTecnico(List<V_DatosTecnicoDTO> items)
        {
            try
            {
                foreach (V_DatosTecnicoDTO tecnico in items)
                {
                    await _iPRONAT_Repository.PRONAT_Actualizar_EstatusTecnico(tecnico);
                }
                return true;
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<PRONAT_ResultadoCargaTecnicos>> PRONAT_ADD_List_DatosTecnico(List<V_DatosTecnicoDTO> items)
        {
            List<PRONAT_ResultadoCargaTecnicos> listErrors = new List<PRONAT_ResultadoCargaTecnicos>();
            var regiones = (await _regionEntidadRepo.Consultar(r => r.bEstatus == true)).ToList();
            var municipios = (await _iCatMunicipio.Consultar(r => r.bEstatus == true)).ToList();
            PRONAT_ResultadoCargaTecnicos resultado;
            int indice = 1;
            foreach (V_DatosTecnicoDTO tecnico in items)
            {
                resultado = new PRONAT_ResultadoCargaTecnicos();
                var region = regiones.FirstOrDefault(r => r.iCveEntidadFederativa == tecnico.iCveEntidadFederativa);
                tecnico.cREGION_SADER = region != null ? region.iCveRegion : 0;
                try
                {
                    await _iPRONAT_Repository.PRONAT_ADD_Masivo_Tecnico(tecnico);
                    resultado.Error = false;
                    resultado.Mensaje = "El registro " + indice.ToString() + " se creó correctamente.";
                    listErrors.Add(resultado);
                }
                catch (Exception ex)
                {
                    resultado.Error = true;
                    resultado.Mensaje = "El registro " + indice.ToString() + " tuvo errores, favor de validar. " + (ex.Message != null ? ex.Message : "");
                    listErrors.Add(resultado);
                }
                indice++;
            }
            return listErrors;
        }

        public async Task<int> PRONAT_InsertTecnicoCultivoSecundario(PRONAT_TecnicoCultivoSecundarioDTO dto)
        {
            return await _iPRONAT_Repository.PRONAT_InsertTecnicoCultivoSecundario(dto);
        }

        public async Task<List<PRONAT_TecnicoCultivoSecundarioDTO>?> PRONAT_GetTecnicoCultivosSecundarios(int iCveTecnico)
        {
            return await _iPRONAT_Repository.PRONAT_GetTecnicoCultivosSecundarios(iCveTecnico);
        }

        public async Task<bool> PRONAT_UpdateTecnicoCultivoSecundario(PRONAT_TecnicoCultivoSecundarioDTO dto)
        {
            return await _iPRONAT_Repository.PRONAT_UpdateTecnicoCultivoSecundario(dto);
        }

        public async Task<bool> PRONAT_DeleteTecnicoCultivoSecundario(PRONAT_TecnicoCultivoSecundarioDTO dto)
        {
            return await _iPRONAT_Repository.PRONAT_DeleteTecnicoCultivoSecundario(dto);
        }

        public async Task<int> PRONAT_InsertTecnicoEntidadMunicipioSecundario(PRONAT_TecnicoEntidadMunicipioSecundarioDTO dto)
        {
            return await _iPRONAT_Repository.PRONAT_InsertTecnicoEntidadMunicipioSecundario(dto);
        }

        public async Task<List<PRONAT_TecnicoEntidadMunicipioSecundarioDTO>?> PRONAT_GetTecnicoEntidadesMunicipiosSecundarios(int iCveTecnico)
        {
            return await _iPRONAT_Repository.PRONAT_GetTecnicoEntidadesMunicipiosSecundarios(iCveTecnico);
        }

        public async Task<bool> PRONAT_UpdateTecnicoEntidadMunicipioSecundario(PRONAT_TecnicoEntidadMunicipioSecundarioDTO dto)
        {
            return await _iPRONAT_Repository.PRONAT_UpdateTecnicoEntidadMunicipioSecundario(dto);
        }

        public async Task<bool> PRONAT_DeleteTecnicoEntidadMunicipioSecundario(PRONAT_TecnicoEntidadMunicipioSecundarioDTO dto)
        {
            return await _iPRONAT_Repository.PRONAT_DeleteTecnicoEntidadMunicipioSecundario(dto);
        }

        public async Task<PRONAT_Tecnico_DASH_AsignacionDTO> PRONAT_Tecnico_DASH_Asignacion(PRONAT_Tecnico_DASH_AsignacionDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_Tecnico_DASH_Asignacion(item);
        }

        public async Task<PRONAT_Tecnico_DASH_OverviewDTO?> PRONAT_Tecnico_DASH_Overview(int iCveTecnico)
        {
            return await _iPRONAT_Repository.PRONAT_Tecnico_DASH_Overview(iCveTecnico);
        }

        public async Task<List<PRONAT_MapeoPredioProductoresXTecnicoDTO>?> PRONAT_MapeoPredioProductoresXTecnico(PRONAT_TecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_MapeoPredioProductoresXTecnico(item);
        }

        public async Task<PRONAT_ConteoProdcutorEcasXTecnico> PRONAT_ConteoProductoresXTecnico(int iCveTecnico)
        {
            var productores = await _iPRONAT_Repository.PRONAT_ConteoProductoresXTecnico(iCveTecnico);
            var ecas = await _iPRONAT_Repository.PRONAT_ConteoEcasXTecnico(iCveTecnico);
            var predios = await _iPRONAT_Repository.PRONAT_ConteoPrediosXTecnico(iCveTecnico);
            var cultivos = await _iPRONAT_Repository.PRONAT_ConteoCultivosXTecnico(iCveTecnico);

            var productoreResult = _mapper.Map<PRONAT_ConteoProdcutorEcasXTecnico>(productores);
            var ecaResult = _mapper.Map<PRONAT_ConteoProdcutorEcasXTecnico>(ecas);
            var prediosResult = _mapper.Map<PRONAT_ConteoProdcutorEcasXTecnico>(predios);
            var cultivosResult = _mapper.Map<PRONAT_ConteoProdcutorEcasXTecnico>(cultivos);

            if (productoreResult != null)
            {
                if (ecaResult != null)
                {
                    productoreResult.Ecas = ecaResult.Ecas;
                }
                if (prediosResult != null)
                {
                    productoreResult.Predios = prediosResult.Predios;
                }
                if (cultivosResult != null)
                {
                    productoreResult.Cultivos = cultivosResult.Cultivos;
                }
            }
            return productoreResult ?? new PRONAT_ConteoProdcutorEcasXTecnico();
        }

        public async Task<List<PRONAT_LeerProductoresXTecnicoXAsignacionDTO>> PRONAT_LeerProductoresXTecnico(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_LeerProductoresXTecnico(item);
        }

        public async Task<List<PRONAT_LeerProductoresXTecnicoXAsignacionDTO>> PRONAT_LeerProductoresXTecnicoXAsignacion(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_LeerProductoresXTecnicoXAsignacion(item);
        }

        public async Task<PRONAT_VisorDireccionTecnicos> PRONAT_VisorDireccionTecnico(PRONAT_TecnicoDTO item)
        {
            var tecnicosNacional = await _iPRONAT_Repository.PRONAT_ConteoNacionalTecnicos();
            var tecnicosRegion = await _iPRONAT_Repository.PRONAT_ConteoRegionTecnicos(item);
            var tecnicosEntidad = await _iPRONAT_Repository.PRONAT_ConteoEntidadTecnicos(item);

            var tecnicosNacionalResult = _mapper.Map<PRONAT_VisorDireccionTecnicos>(tecnicosNacional);
            var tecnicosRegionResult = _mapper.Map<List<PRONAT_TecnicosRegional_Entidad>>(tecnicosRegion);
            var tecnicosEntidadResult = _mapper.Map<List<PRONAT_TecnicosRegional_Entidad>>(tecnicosEntidad);

            if (tecnicosNacionalResult != null)
            {
                tecnicosNacionalResult.TecnicosRegion = tecnicosRegionResult;
                tecnicosNacionalResult.TecnicosEntidad = tecnicosEntidadResult;
            }

            return tecnicosNacionalResult ?? new PRONAT_VisorDireccionTecnicos();
        }

        public async Task<bool> PRONAT_ReasignarEcas(CambioPRONATTecnicoECASDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_ReasignarEcas(item);
        }

        public async Task<bool> PRONAT_ReasignarProductores(CambioPRONATTecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_ReasignarProductores(item);
        }

        public async Task<bool> PRONAT_ReasignarTodoTecnico(CambioPRONATTecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_ReasignarTodoTecnico(item);
        }
    }
}
