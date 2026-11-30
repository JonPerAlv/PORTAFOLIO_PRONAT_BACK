using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Win32;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using PRONAT.DTO.Instrumentos;
using PRONAT.Model;
using System.Data;
using System.Globalization;
using System.Security.Cryptography;

namespace PRONAT.BLL.Servicios
{
    public class PRONATService : IPRONATService
    {
        private readonly IGenericRepository<PRONAT_CatCargoTecnico> _cargoTecnicoRepo;
        private readonly IGenericRepository<PRONAT_CatCategoriaCultivo> _categoriaCultivoRepo;
        private readonly IGenericRepository<PRONAT_CatCicloAsignacion> _cicloAsignacionRepo;
        private readonly IGenericRepository<PRONAT_CatCicloProductivo> _cicloProductivoRepo;
        private readonly IGenericRepository<PRONAT_CatCultivoSistema> _cultivoSistemaRepo;
        private readonly IGenericRepository<V_DatosProductor> _datosProductorRepo;
        private readonly IGenericRepository<V_DatosTecnico> _datosTecnicoRepo;
        private readonly IGenericRepository<PRONAT_CatEstatusOperacion> _estatusOperacionRepo;
        private readonly IGenericRepository<PRONAT_Productor_Verificacion> _iPRONAT_Productor_Verificacion;
        private readonly IPRONAT_Repository _iPRONAT_Repository;
        private readonly IMapper _mapper;
        private readonly IGenericRepository<PRONAT_CatProgramaPertenencia> _programaPertenenciaRepo;
        private readonly IGenericRepository<PRONAT_Productor_Transicion> _PRONAT_Productor_Transicion;
        private readonly IGenericRepository<PRONAT_Productor_Programas> _productorProgramasRepo;
        private readonly IGenericRepository<PRONAT_CatRegimenHidrico> _regimenHidricoRepo;
        private readonly IGenericRepository<PRONAT_CatRegionEntidad> _regionEntidadRepo;
        private readonly IGenericRepository<PRONAT_CatRegion> _regionRepo;

        private readonly IGenericRepository<PRONAT_CatGrupoIndigena> _iPRONAT_CatGrupoIndigena;
        private readonly IGenericRepository<PRONAT_CatLenguaIndigena> _iPRONAT_CatLenguaIndigena;
        private readonly IGenericRepository<PRONAT_CatRegimenAgrario> _iPRONAT_CatRegimenAgrario;
        private readonly IGenericRepository<V_DatosECA> _iV_DatosECA;
        private readonly IGenericRepository<PRONAT_Tecnico_ECA> _iPRONAT_Tecnico_ECA;

        private readonly IGenericRepository<PRONAT_ECA> _iPRONAT_ECA;
        private readonly IGenericRepository<CatMunicipio> _iCatMunicipio;

        private readonly IGenericRepository<PRONAT_ReporteProductor> _iPRONAT_ReporteProductor;
        

        public PRONATService(
            IMapper mapper,
            IPRONAT_Repository pronatRepository,
            IGenericRepository<PRONAT_CatCargoTecnico> cargoTecnicoRepo,
            IGenericRepository<PRONAT_CatCategoriaCultivo> categoriaCultivoRepo,
            
            IGenericRepository<PRONAT_CatCicloAsignacion> cicloAsignacionRepo,
            IGenericRepository<PRONAT_CatCicloProductivo> cicloProductivoRepo,
            IGenericRepository<PRONAT_CatCultivoSistema> cultivoSistemaRepo,
            IGenericRepository<PRONAT_CatEstatusOperacion> estatusOperacionRepo,
            IGenericRepository<PRONAT_CatProgramaPertenencia> programaPertenenciaRepo,
            IGenericRepository<PRONAT_CatRegimenHidrico> regimenHidricoRepo,
            IGenericRepository<V_DatosTecnico> datosTecnicoRepo,
            IGenericRepository<PRONAT_CatRegion> regionRepo,
            IGenericRepository<PRONAT_CatRegionEntidad> regionEntidadRepo,
            IGenericRepository<V_DatosProductor> datosProductorRepo,
            IGenericRepository<PRONAT_Productor_Transicion> pRONAT_Productor_Transicion,
            IGenericRepository<PRONAT_Productor_Programas> productorProgramasRepo,
            IGenericRepository<PRONAT_Productor_Verificacion> PRONAT_Productor_Verificacion,
            IGenericRepository<PRONAT_CatGrupoIndigena> iPRONAT_CatGrupoIndigena,
            IGenericRepository<PRONAT_CatLenguaIndigena> iPRONAT_CatLenguaIndigena,
                        IGenericRepository<PRONAT_CatRegimenAgrario> iPRONAT_CatRegimenAgrario,
                         IGenericRepository<V_DatosECA> iV_DatosECA,
                         IGenericRepository<PRONAT_Tecnico_ECA> iPRONAT_Tecnico_ECA
,
                         IGenericRepository<PRONAT_ECA> iPRONAT_ECA,
                         IGenericRepository<CatMunicipio> iCatMunicipio,
                         IGenericRepository<PRONAT_ReporteProductor> iPRONAT_ReporteProductor)
        {
            _mapper = mapper;
            _iPRONAT_Repository = pronatRepository;
            
            _cargoTecnicoRepo = cargoTecnicoRepo;
            _categoriaCultivoRepo = categoriaCultivoRepo;
            _cicloAsignacionRepo = cicloAsignacionRepo;
            _cicloProductivoRepo = cicloProductivoRepo;
            _cultivoSistemaRepo = cultivoSistemaRepo;
            _estatusOperacionRepo = estatusOperacionRepo;
            _programaPertenenciaRepo = programaPertenenciaRepo;
            _regimenHidricoRepo = regimenHidricoRepo;
            _datosTecnicoRepo = datosTecnicoRepo;
            _regionRepo = regionRepo;
            _regionEntidadRepo = regionEntidadRepo;
            _datosProductorRepo = datosProductorRepo;
            _PRONAT_Productor_Transicion = pRONAT_Productor_Transicion;
            _iPRONAT_Productor_Verificacion = PRONAT_Productor_Verificacion;
            _productorProgramasRepo = productorProgramasRepo;
            _iPRONAT_CatGrupoIndigena = iPRONAT_CatGrupoIndigena;
            _iPRONAT_CatLenguaIndigena = iPRONAT_CatLenguaIndigena;
            _iPRONAT_CatRegimenAgrario = iPRONAT_CatRegimenAgrario;
            _iV_DatosECA = iV_DatosECA;
            _iPRONAT_Tecnico_ECA = iPRONAT_Tecnico_ECA;
            _iPRONAT_ECA = iPRONAT_ECA;
            _iCatMunicipio = iCatMunicipio;
            _iPRONAT_ReporteProductor = iPRONAT_ReporteProductor;
        }

        public async Task<List<PRONAT_CatCargoTecnicoDTO>> Leer_Lista_PRONAT_CatCargoTecnico()
        {
            var result = await _cargoTecnicoRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatCargoTecnicoDTO>>(result);
        }

        public async Task<List<PRONAT_CatCicloAsignacionDTO>> Leer_Lista_PRONAT_CatCicloAsignacion()
        {
            var result = await _cicloAsignacionRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatCicloAsignacionDTO>>(result);
        }

        public async Task<List<PRONAT_CatCicloProductivoDTO>> Leer_Lista_PRONAT_CatCicloProductivo()
        {
            var result = await _cicloProductivoRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatCicloProductivoDTO>>(result);
        }

        public async Task<List<PRONAT_CatCultivoSistemaDTO>> Leer_Lista_PRONAT_CatCultivoSistema(int iCveCategoriaCultivo)
        {
            var result = await _cultivoSistemaRepo.Consultar();
            var filtered = result.Where(r => r.iCveCategoriaCultivo == iCveCategoriaCultivo).ToList();
            return _mapper.Map<List<PRONAT_CatCultivoSistemaDTO>>(filtered);
        }

        public async Task<List<PRONAT_CatCultivoSistemaDTO>?> Leer_Lista_PRONAT_CatCultivoSistemaCompleto()
        {
            var result = await _cultivoSistemaRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatCultivoSistemaDTO>>(result);
        }

        public async Task<List<PRONAT_CatEstatusOperacionDTO>> Leer_Lista_PRONAT_CatEstatusOperacion(string cTipoEstatusOperacion)
        {
            var result = await _estatusOperacionRepo.Consultar();
            var filtered = result.Where(r => r.cTipoEstatusOperacion == cTipoEstatusOperacion).ToList();
            return _mapper.Map<List<PRONAT_CatEstatusOperacionDTO>>(filtered);
        }

        public async Task<List<PRONAT_CatEstatusOperacionDTO>?> Leer_Lista_PRONAT_CatEstatusOperacionCompleto()
        {
            var result = await _estatusOperacionRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatEstatusOperacionDTO>>(result);
        }

        public async Task<List<PRONAT_CatProgramaPertenenciaDTO>> Leer_Lista_PRONAT_CatProgramaPertenencia()
        {
            var result = await _programaPertenenciaRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatProgramaPertenenciaDTO>>(result);
        }

        public async Task<List<PRONAT_CatRegimenHidricoDTO>> Leer_Lista_PRONAT_CatRegimenHidrico()
        {
            var result = await _regimenHidricoRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatRegimenHidricoDTO>>(result);
        }

        public async Task<List<PRONAT_CatRegionDTO>> Leer_Lista_PRONAT_CatRegion()
        {
            var result = await _regionRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatRegionDTO>>(result);
        }

        public async Task<List<PRONAT_CatRegionEntidadDTO>> Leer_Lista_PRONAT_CatRegionEntidad(int iCveEntidadFederativa)
        {
            var result = await _regionEntidadRepo.Consultar();
            var filtered = result.Where(r => r.iCveEntidadFederativa == iCveEntidadFederativa).ToList();
            return _mapper.Map<List<PRONAT_CatRegionEntidadDTO>>(filtered);
        }

        public async Task<V_DatosProductorDTO?> Leer_V_DatosProductor(int iCveProductor)
        {
            var result = await _datosProductorRepo.Obtener(r => r.iCveProductor == iCveProductor);
            return _mapper.Map<V_DatosProductorDTO>(result);
        }

        public async Task<V_DatosTecnicoDTO?> Leer_V_DatosTecnico(int iCveTecnico)
        {
            var result = await _datosTecnicoRepo.Obtener(r => r.iCveTecnico == iCveTecnico);
            return _mapper.Map<V_DatosTecnicoDTO>(result);
        }

        public async Task<bool> PRONAT_ADD_V_DatosProductor(V_DatosProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_ADD_V_DatosProductor(item);
        }

        

        public async Task<bool> PRONAT_AsignarProductorInstrumento(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_AsignarProductorInstrumento(item);
        }

        public async Task<bool> PRONAT_CrearPredioXProductor(PRONAT_LeerPredioActivoXProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_CrearPredioXProductor(item);
        }

        public async Task<bool> PRONAT_CrearTransicionXProductor(PRONAT_LeerTransicionActivoXProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_CrearTransicionXProductor(item);
        }

        public async Task<bool> PRONAT_DesasignarProductorATecnico(PRONAT_Tecnico_ProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_DesasignarProductorATecnico(item);
        }

        

        public async Task<bool> PRONAT_Editar_CatCicloAsignacion(PRONAT_CatCicloAsignacionDTO item)
        {
            var entity = await _cicloAsignacionRepo.Obtener(c => c.iCveCicloAsignacion == item.iCveCicloAsignacion);
            if (entity == null) return false;

            entity.bActivo = (bool)item.bActivo;

            await _cicloAsignacionRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatCicloProductivo(PRONAT_CatCicloProductivoDTO item)
        {
            var entity = await _cicloProductivoRepo.Obtener(c => c.iCveCicloProductivo == item.iCveCicloProductivo);
            if (entity == null) return false;

            entity.cDescCicloProductivo = item.cDescCicloProductivo;
            entity.bActivo = item.bActivo;

            await _cicloProductivoRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatCultivoSistema(PRONAT_CatCultivoSistemaDTO item)
        {
            var entity = await _cultivoSistemaRepo.Obtener(c => c.iCveCultivoSistema == item.iCveCultivoSistema);
            if (entity == null) return false;

            entity.cDescCultivoSistema = item.cDescCultivoSistema;
            entity.iCveCategoriaCultivo = (int)item.iCveCategoriaCultivo;
            entity.bActivo = (bool)item.bActivo;

            await _cultivoSistemaRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatEstatusOperacion(PRONAT_CatEstatusOperacionDTO item)
        {
            var entity = await _estatusOperacionRepo.Obtener(c => c.iCveEstatusOperacion == item.iCveEstatusOperacion);
            if (entity == null) return false;

            entity.cDescEstatusOperacion = item.cDescEstatusOperacion;
            entity.cTipoEstatusOperacion = item.cTipoEstatusOperacion;
            entity.bActivo = (bool)item.bActivo;

            await _estatusOperacionRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatProgramaPertenencia(PRONAT_CatProgramaPertenenciaDTO item)
        {
            var entity = await _programaPertenenciaRepo.Obtener(c => c.iCveProgramaPertenencia == item.iCveProgramaPertenencia);
            if (entity == null) return false;

            entity.cDescProgramaPertenencia = item.cDescProgramaPertenencia;
            entity.bActivo = item.bActivo;

            await _programaPertenenciaRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatRegimenHidrico(PRONAT_CatRegimenHidricoDTO item)
        {
            var entity = await _regimenHidricoRepo.Obtener(c => c.iCveRegimenHidrico == item.iCveRegimenHidrico);
            if (entity == null) return false;

            entity.cDescRegimenHidrico = item.cDescRegimenHidrico;
            entity.bActivo = (bool)item.bActivo;

            await _regimenHidricoRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatRegion(PRONAT_CatRegionDTO item)
        {
            var entity = await _regionRepo.Obtener(c => c.iCveRegion == item.iCveRegion);
            if (entity == null) return false;

            entity.cDescRegion = item.cDescRegion;
            entity.bActivo = item.bActivo;

            await _regionRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_CatRegionEntidad(PRONAT_CatRegionEntidadDTO item)
        {
            var entity = await _regionEntidadRepo.Obtener(c => c.iCveRegistro == item.iCveRegistro);
            if (entity == null) return false;

            entity.bEstatus = (bool)item.bEstatus;

            await _regionEntidadRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Editar_V_DatosProductor(V_DatosProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_Editar_V_DatosProductor(item);
        }

        

        public async Task<bool> PRONAT_EditarPredioXProductor(PRONAT_LeerPredioActivoXProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_EditarPredioXProductor(item);
        }

        public async Task<bool> PRONAT_EditarTransicionXProductor(PRONAT_LeerTransicionActivoXProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_EditarTransicionXProductor(item);
        }

        public async Task<bool> PRONAT_EliminarPredioXProductor(PRONAT_LeerPredioActivoXProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_EliminarPredioXProductor(item);
        }

        public async Task<bool> PRONAT_EliminarTransicionXProductor(PRONAT_LeerTransicionActivoXProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_EliminarTransicionXProductor(item);
        }

        public async Task<bool> PRONAT_Leer_VerificarProductor(int iCveProductor)
        {
            var entity = await _iPRONAT_Productor_Verificacion.Obtener(c => c.iCveProductor == iCveProductor);
            if (entity == null) return false;

            return true;
        }

        public async Task<List<PRONAT_LeerPredioActivoXProductorDTO>?> PRONAT_LeerPredioActivoXProductor(PRONAT_LeerPredioActivoXProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_LeerPredioActivoXProductor(item);
        }

        public async Task<List<V_DatosProductorDTO>?> PRONAT_LeerProductoresAsignadosATecnico(PRONAT_TecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_LeerProductoresAsignadosATecnico(item);
        }

        public async Task<List<V_DatosProductorDTO>?> PRONAT_LeerProductoresNOAsignadosATecnico(PRONAT_TecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_LeerProductoresNOAsignadosATecnico(item);
        }

        public async Task<List<PRONAT_LeerProductoresXTecnicoXAsignacionDTO>> PRONAT_LeerProductoresXTecnico(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_LeerProductoresXTecnico(item);
        }

        public async Task<List<PRONAT_LeerProductoresXTecnicoXAsignacionDTO>> PRONAT_LeerProductoresXTecnicoXAsignacion(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_LeerProductoresXTecnicoXAsignacion(item);
        }

        public async Task<List<PRONAT_LeerTransicionActivoXProductorDTO>?> PRONAT_LeerTransicionActivoXProductor(PRONAT_LeerTransicionActivoXProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_LeerTransicionActivoXProductor(item);
        }

        public async Task<bool> PRONAT_QuitarAsignacionProductorInstrumento(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_QuitarAsignacionProductorInstrumento(item);
        }

        

        public async Task<bool> PRONAT_Registro_CatCicloAsignacion(PRONAT_CatCicloAsignacionDTO item)
        {
            var exists = await _cicloAsignacionRepo.Consultar(e =>
                e.iMes == item.iMes && e.iAnio == item.iAnio);

            if (exists.Any())
                throw new InvalidOperationException($"El ciclo de asignación '{item.iAnio}'-'{item.iMes}' ya existe");

            var entity = _mapper.Map<PRONAT_CatCicloAsignacion>(item);
            await _cicloAsignacionRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatCicloProductivo(PRONAT_CatCicloProductivoDTO item)
        {
            var exists = await _cicloProductivoRepo.Consultar(e =>
                e.cDescCicloProductivo.Equals(item.cDescCicloProductivo, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"El ciclo productivo '{item.cDescCicloProductivo}' ya existe");

            var entity = _mapper.Map<PRONAT_CatCicloProductivo>(item);
            await _cicloProductivoRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatCultivoSistema(PRONAT_CatCultivoSistemaDTO item)
        {
            var exists = await _cultivoSistemaRepo.Consultar(e =>
                e.cDescCultivoSistema.Equals(item.cDescCultivoSistema, StringComparison.OrdinalIgnoreCase) &&
                e.iCveCategoriaCultivo == item.iCveCategoriaCultivo);

            if (exists.Any())
                throw new InvalidOperationException($"El sistema de cultivo '{item.cDescCultivoSistema}' ya existe para esta categoría");

            var entity = _mapper.Map<PRONAT_CatCultivoSistema>(item);
            await _cultivoSistemaRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatEstatusOperacion(PRONAT_CatEstatusOperacionDTO item)
        {
            var exists = await _estatusOperacionRepo.Consultar(e =>
                e.cDescEstatusOperacion.Equals(item.cDescEstatusOperacion, StringComparison.OrdinalIgnoreCase) &&
                e.cTipoEstatusOperacion == item.cTipoEstatusOperacion);

            if (exists.Any())
                throw new InvalidOperationException($"El estatus de operación '{item.cDescEstatusOperacion}' ya existe para este tipo");

            var entity = _mapper.Map<PRONAT_CatEstatusOperacion>(item);
            await _estatusOperacionRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatProgramaPertenencia(PRONAT_CatProgramaPertenenciaDTO item)
        {
            var exists = await _programaPertenenciaRepo.Consultar(e =>
                e.cDescProgramaPertenencia.Equals(item.cDescProgramaPertenencia, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"El programa de pertenencia '{item.cDescProgramaPertenencia}' ya existe");

            var entity = _mapper.Map<PRONAT_CatProgramaPertenencia>(item);
            await _programaPertenenciaRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatRegimenHidrico(PRONAT_CatRegimenHidricoDTO item)
        {
            var exists = await _regimenHidricoRepo.Consultar(e =>
                e.cDescRegimenHidrico.Equals(item.cDescRegimenHidrico, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"El régimen hídrico '{item.cDescRegimenHidrico}' ya existe");

            var entity = _mapper.Map<PRONAT_CatRegimenHidrico>(item);
            await _regimenHidricoRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatRegion(PRONAT_CatRegionDTO item)
        {
            var exists = await _regionRepo.Consultar(e =>
                e.cDescRegion.Equals(item.cDescRegion, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"La región '{item.cDescRegion}' ya existe");

            var entity = _mapper.Map<PRONAT_CatRegion>(item);
            await _regionRepo.Crear(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatRegionEntidad(PRONAT_CatRegionEntidadDTO item)
        {
            var exists = await _regionEntidadRepo.Consultar(e =>
                e.iCveRegion == item.iCveRegion &&
                e.iCveEntidadFederativa == item.iCveEntidadFederativa);

            if (exists.Any())
                throw new InvalidOperationException($"Esta relación región-entidad ya existe");

            var entity = _mapper.Map<PRONAT_CatRegionEntidad>(item);
            await _regionEntidadRepo.Crear(entity);
            return true;
        }

        public async Task<PRONAT_Tecnico_DASH_AsignacionDTO> PRONAT_Tecnico_DASH_Asignacion(PRONAT_Tecnico_DASH_AsignacionDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_Tecnico_DASH_Asignacion(item);
        }

        public async Task<bool> PRONAT_VerificarProductor(PRONAT_ProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_VerificarProductor(item);
        }

        public async Task<PRONAT_Tecnico_DASH_OverviewDTO?> PRONAT_Tecnico_DASH_Overview(int iCveTecnico)
        {
            return await _iPRONAT_Repository.PRONAT_Tecnico_DASH_Overview(iCveTecnico);
        }

        public async Task<List<PRONAT_CatCategoriaCultivoDTO>> Leer_Lista_PRONAT_CatCategoriaCultivo()
        {
            var result = await _categoriaCultivoRepo.Consultar();
            return _mapper.Map<List<PRONAT_CatCategoriaCultivoDTO>>(result);
        }

        public async Task<bool> PRONAT_Editar_CatCategoriaCultivo(PRONAT_CatCategoriaCultivoDTO item)
        {
            var entity = await _categoriaCultivoRepo.Obtener(c => c.iCveCategoriaCultivo == item.iCveCategoriaCultivo);
            if (entity == null) return false;

            entity.cDescCategoriaCultivo = item.cDescCategoriaCultivo;
            entity.bActivo = (bool)item.bActivo;

            await _categoriaCultivoRepo.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatCategoriaCultivo(PRONAT_CatCategoriaCultivoDTO item)
        {
            var exists = await _categoriaCultivoRepo.Consultar(e =>
                e.cDescCategoriaCultivo.Equals(item.cDescCategoriaCultivo, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"La categoría de cultivo '{item.cDescCategoriaCultivo}' ya existe");

            var entity = _mapper.Map<PRONAT_CatCategoriaCultivo>(item);
            await _categoriaCultivoRepo.Crear(entity);
            return true;
        }

        public async Task<List<PRONAT_CatGrupoIndigenaDTO>> Leer_Lista_PRONAT_CatGrupoIndigena()
        {
            var result = await _iPRONAT_CatGrupoIndigena.Consultar();
            return _mapper.Map<List<PRONAT_CatGrupoIndigenaDTO>>(result);
        }

        public async Task<bool> PRONAT_Editar_CatGrupoIndigena(PRONAT_CatGrupoIndigenaDTO item)
        {
            var entity = await _iPRONAT_CatGrupoIndigena.Obtener(g => g.iCveGrupoIndigena == item.iCveGrupoIndigena);
            if (entity == null) return false;

            entity.cDescGrupoIndigena = item.cDescGrupoIndigena;
            entity.bActivo = item.bActivo;

            await _iPRONAT_CatGrupoIndigena.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatGrupoIndigena(PRONAT_CatGrupoIndigenaDTO item)
        {
            var exists = await _iPRONAT_CatGrupoIndigena.Consultar(e =>
                e.cDescGrupoIndigena.Equals(item.cDescGrupoIndigena, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"El grupo indígena '{item.cDescGrupoIndigena}' ya existe");

            var entity = _mapper.Map<PRONAT_CatGrupoIndigena>(item);
            await _iPRONAT_CatGrupoIndigena.Crear(entity);
            return true;
        }

        public async Task<List<PRONAT_CatLenguaIndigenaDTO>> Leer_Lista_PRONAT_CatLenguaIndigena()
        {
            var result = await _iPRONAT_CatLenguaIndigena.Consultar();
            return _mapper.Map<List<PRONAT_CatLenguaIndigenaDTO>>(result);
        }

        public async Task<bool> PRONAT_Editar_CatLenguaIndigena(PRONAT_CatLenguaIndigenaDTO item)
        {
            var entity = await _iPRONAT_CatLenguaIndigena.Obtener(l => l.iCveLenguaIndigena == item.iCveLenguaIndigena);
            if (entity == null) return false;

            entity.cDescLenguaIndigena = item.cDescLenguaIndigena;
            entity.bActivo = item.bActivo;

            await _iPRONAT_CatLenguaIndigena.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatLenguaIndigena(PRONAT_CatLenguaIndigenaDTO item)
        {
            var exists = await _iPRONAT_CatLenguaIndigena.Consultar(e =>
                e.cDescLenguaIndigena.Equals(item.cDescLenguaIndigena, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"La lengua indígena '{item.cDescLenguaIndigena}' ya existe");

            var entity = _mapper.Map<PRONAT_CatLenguaIndigena>(item);
            await _iPRONAT_CatLenguaIndigena.Crear(entity);
            return true;
        }

        public async Task<List<PRONAT_CatRegimenAgrarioDTO>> Leer_Lista_PRONAT_CatRegimenAgrario()
        {
            var result = await _iPRONAT_CatRegimenAgrario.Consultar();
            return _mapper.Map<List<PRONAT_CatRegimenAgrarioDTO>>(result);
        }

        public async Task<bool> PRONAT_Editar_CatRegimenAgrario(PRONAT_CatRegimenAgrarioDTO item)
        {
            var entity = await _iPRONAT_CatRegimenAgrario.Obtener(l => l.iCveRegimenAgrario == item.iCveRegimenAgrario);
            if (entity == null) return false;

            entity.cDescRegimenAgrario = item.cDescRegimenAgrario;
            entity.bActivo = (bool)item.bActivo;

            await _iPRONAT_CatRegimenAgrario.Editar(entity);
            return true;
        }

        public async Task<bool> PRONAT_Registro_CatRegimenAgrario(PRONAT_CatRegimenAgrarioDTO item)
        {
            var exists = await _iPRONAT_CatRegimenAgrario.Consultar(e =>
                e.cDescRegimenAgrario.Equals(item.cDescRegimenAgrario, StringComparison.OrdinalIgnoreCase));

            if (exists.Any())
                throw new InvalidOperationException($"La lengua indígena '{item.cDescRegimenAgrario}' ya existe");

            var entity = _mapper.Map<PRONAT_CatRegimenAgrario>(item);
            await _iPRONAT_CatRegimenAgrario.Crear(entity);
            return true;
        }


        public async Task<bool> PRONAT_EliminarRelacionECA(PRONAT_Tecnico_ECADTO item)
        {
            return await _iPRONAT_Repository.PRONAT_EliminarRelacionECA(item);
        }

        public async Task<bool> PRONAT_EliminarRelacionECAxPRODUCTOR(PRONAT_ECA_PRODUCTORDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_EliminarRelacionECAxPRODUCTOR(item);
        }

        public async Task<bool> PRONAT_AgregarRelacionECA(PRONAT_Tecnico_ECADTO item)
        {
            return await _iPRONAT_Repository.PRONAT_AgregarRelacionECA(item);
        }

        public async Task<bool> PRONAT_AgregarRelacionECA_Productor(PRONAT_ECA_PRODUCTORDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_AgregarRelacionECA_Productor(item);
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

        public async Task<List<PRONAT_MapeoPredioProductoresXTecnicoDTO>?> PRONAT_MapeoPredioProductoresXTecnico(PRONAT_TecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_MapeoPredioProductoresXTecnico(item);
        }

        public async Task<PRONAT_ConteoDashInicioDTO?> PRONAT_ConteoDashInicio(PRONAT_TecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_ConteoDashInicio(item);
        }

        public async Task<List<SP_PRONAT_ProductoresConVerificacion_DetalleDTO>?> SP_PRONAT_ProductoresConVerificacion_Detalle(PRONAT_TecnicoDTO item)
        {
            return await _iPRONAT_Repository.SP_PRONAT_ProductoresConVerificacion_Detalle(item);
        }

        public async Task<SP_PRONAT_ProductoresConVerificacion_ResumenDTO?> SP_PRONAT_ProductoresConVerificacion_Resumen(PRONAT_TecnicoDTO item)
        {
            return await _iPRONAT_Repository.SP_PRONAT_ProductoresConVerificacion_Resumen(item);
        }

        public async Task<List<SP_PRONAT_ProductoresConAsignacion_DetalleDTO>?> SP_PRONAT_ProductoresConAsignacion_Detalle(PRONAT_TecnicoDTO item)
        {
            return await _iPRONAT_Repository.SP_PRONAT_ProductoresConAsignacion_Detalle(item);
        }

        public async Task<SP_PRONAT_ProductoresConAsignacion_ResumenDTO?> SP_PRONAT_ProductoresConAsignacion_Resumen(PRONAT_TecnicoDTO item)
        {
            return await _iPRONAT_Repository.SP_PRONAT_ProductoresConAsignacion_Resumen(item);
        }

        public async Task<bool> PRONAT_EliminarECA(PRONAT_ECADTO item)
        {
            return await _iPRONAT_Repository.PRONAT_EliminarECA(item);
        }

        public async Task<bool> PRONAT_EditarECA(V_DatosECADTO item)
        {
            return await _iPRONAT_Repository.PRONAT_EditarECA(item);
        }

        public async Task<bool> PRONAT_CrearECA(V_DatosECADTO item)
        {
            return await _iPRONAT_Repository.PRONAT_CrearECA(item);
        }

        public async Task<List<V_DatosTecnicoDTO>?> PRONAT_Leer_Lista_V_DatosTecnico(PRONAT_TecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_Leer_Lista_V_DatosTecnico(item);
        }

        public async Task<List<V_DatosTecnico_ConteosDTO>?> PRONAT_Leer_Lista_V_DatosTecnico_Conteos(PRONAT_TecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_Leer_Lista_V_DatosTecnico_Conteos(item);
        }

        public async Task<bool> PRONAT_DarDeBajaTecnico(PRONAT_TecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_DarDeBajaTecnico(item);
        }

        public async Task<bool> PRONAT_ValidarTecnico(PRONAT_TecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_ValidarTecnico(item);
        }

        public async Task<bool> PRONAT_ReasignarProductores(CambioPRONATTecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_ReasignarProductores(item);
        }

        public async Task<bool> PRONAT_ReasignarEcas(CambioPRONATTecnicoECASDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_ReasignarEcas(item);
        }

        public async Task<bool> PRONAT_ReasignarTodoTecnico(CambioPRONATTecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_ReasignarTodoTecnico(item);
        }

        public async Task<DatosGenerales> DatosGeneralesInstrumento(int iCveTecnico, int iCveProductor, int iCveEca, int iCvePredio)
        {
            return await _iPRONAT_Repository.DatosGeneralesInstrumento(iCveTecnico, iCveProductor, iCveEca, iCvePredio);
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
                //var mun = municipios.FirstOrDefault(r => r.iCveEntidadFederativa == tecnico.iCveEntidadFederativa);
                tecnico.cREGION_SADER = region != null ? region.iCveRegion : 0;
                //tecnico.iCveMunicipio = mun != null ? mun.iCveMunicipio : 0;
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
                // Log error
                throw;
            }
        }

        public async Task<bool> PRONAT_ReincorporarTecnico(PRONAT_TecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_ReincorporarTecnico(item);
        }

        public async Task<CatEntidadFederativaDTO?> PRONAT_ObtenerEntidadXUbicacion(PRONAT_LeerPredioActivoXProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_ObtenerEntidadXUbicacion(item);
        }

        public async Task<List<PRONAT_LeerProductor_ProgramasDTO>?> PRONAT_LeerProductorProgramasXProductor(int iCveProductor)
        {
            return await _iPRONAT_Repository.PRONAT_LeerProductorProgramasXProductor(iCveProductor);
        }

        public async Task<bool> PRONAT_EliminarProgramaXProductor(PRONAT_LeerProductor_ProgramasDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_EliminarProgramaXProductor(item);
        }

        public async Task<bool> PRONAT_CrearprogramaXProductor(PRONAT_Productor_ProgramasDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_CrearprogramaXProductor(item);
        }

        public async Task<bool> PRONAT_EditarprogramaXProductor(PRONAT_Productor_ProgramasDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_EditarprogramaXProductor(item);
        }

        public async Task<bool> PRONAT_ReasignarProductorXID(CambioPRONATTecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_ReasignarProductorXID(item);
        }

        public async Task<List<V_DatosProductorDTO>?> PRONAT_LeerProductoresXECA(int iCveECA)
        {
            return await _iPRONAT_Repository.PRONAT_LeerProductoresXECA(iCveECA);
        }

        public async Task<List<V_DatosProductorDTO>?> PRONAT_LeerProductoresSinECA(int iCveTecnico)
        {
            return await _iPRONAT_Repository.PRONAT_LeerProductoresSinECA(iCveTecnico);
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

        public async Task<bool> PRONAT_DeleteTecnicoCultivoSecundario(PRONAT_TecnicoCultivoSecundarioDTO dto)
        {
            return await _iPRONAT_Repository.PRONAT_DeleteTecnicoCultivoSecundario(dto);
        }

        public async Task<List<PRONAT_TecnicoCultivoSecundarioDTO>?> PRONAT_GetTecnicoCultivosSecundarios(int iCveTecnico)
        {
            return await _iPRONAT_Repository.PRONAT_GetTecnicoCultivosSecundarios(iCveTecnico);
        }

        public async Task<bool> PRONAT_UpdateTecnicoCultivoSecundario(PRONAT_TecnicoCultivoSecundarioDTO dto)
        {
            return await _iPRONAT_Repository.PRONAT_UpdateTecnicoCultivoSecundario(dto);
        }

        public async Task<int> PRONAT_InsertTecnicoCultivoSecundario(PRONAT_TecnicoCultivoSecundarioDTO dto)
        {
            return await _iPRONAT_Repository.PRONAT_InsertTecnicoCultivoSecundario(dto);
        }

        public async Task<List<PRONAT_ReporteProductorDTO>> Leer_PRONAT_ReporteProductor()
        {
            return await _iPRONAT_Repository.Leer_PRONAT_ReporteProductor();
            //return _mapper.Map<List<PRONAT_ReporteProductorDTO>>(result);
        }

        public async Task<ValidarTecnicoConDatosDTO?> PRONAT_ValidarTecnicoConDatos(int iCveTecnico)
        {
            return await _iPRONAT_Repository.PRONAT_ValidarTecnicoConDatos(iCveTecnico);
        }

        public async Task<bool> PRONAT_ReactivarAsignacionInstrumento(ReactivarAsignacionDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_ReactivarAsignacionInstrumento(item);
        }
    }
}