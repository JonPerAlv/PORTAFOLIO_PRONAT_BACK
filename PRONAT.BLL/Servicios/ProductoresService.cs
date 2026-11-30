using AutoMapper;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using PRONAT.Model;

namespace PRONAT.BLL.Servicios
{
    public class ProductoresService : IProductoresService
    {
        private readonly IMapper _mapper;
        private readonly IPRONAT_Repository _iPRONAT_Repository;
        private readonly IProductores_Repository _iProductores_Repository;
        private readonly IGenericRepository<V_DatosProductor> _datosProductorRepo;
        private readonly IGenericRepository<PRONAT_Productor_Verificacion> _iPRONAT_Productor_Verificacion;

        public ProductoresService(
            IMapper mapper,
            IPRONAT_Repository pronatRepository,
            IProductores_Repository productoresRepository,
            IGenericRepository<V_DatosProductor> datosProductorRepo,
            IGenericRepository<PRONAT_Productor_Verificacion> PRONAT_Productor_Verificacion)
        {
            _mapper = mapper;
            _iPRONAT_Repository = pronatRepository;
            _iProductores_Repository = productoresRepository;
            _datosProductorRepo = datosProductorRepo;
            _iPRONAT_Productor_Verificacion = PRONAT_Productor_Verificacion;
        }

        public async Task<V_DatosProductorDTO?> Leer_V_DatosProductor(int iCveProductor)
        {
            var result = await _datosProductorRepo.Obtener(r => r.iCveProductor == iCveProductor);
            return _mapper.Map<V_DatosProductorDTO>(result);
        }

        public async Task<bool> PRONAT_ADD_V_DatosProductor(V_DatosProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_ADD_V_DatosProductor(item);
        }

        public async Task<bool> PRONAT_Editar_V_DatosProductor(V_DatosProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_Editar_V_DatosProductor(item);
        }

        public async Task<bool> PRONAT_VerificarProductor(PRONAT_ProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_VerificarProductor(item);
        }

        public async Task<bool> PRONAT_Leer_VerificarProductor(int iCveProductor)
        {
            var entity = await _iPRONAT_Productor_Verificacion.Obtener(c => c.iCveProductor == iCveProductor);
            if (entity == null) return false;
            return true;
        }

        public async Task<bool> PRONAT_AsignarProductorATecnico(PRONAT_Tecnico_ProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_AsignarProductorATecnico(item);
        }

        public async Task<bool> PRONAT_DesasignarProductorATecnico(PRONAT_Tecnico_ProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_DesasignarProductorATecnico(item);
        }

        public async Task<bool> PRONAT_ReasignarProductorXID(CambioPRONATTecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_ReasignarProductorXID(item);
        }

        public async Task<bool> PRONAT_AsignarProductorInstrumento(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_AsignarProductorInstrumento(item);
        }

        public async Task<bool> PRONAT_QuitarAsignacionProductorInstrumento(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item)
        {
            return await _iProductores_Repository.PRONAT_QuitarAsignacionProductorInstrumento(item);
        }

        public async Task<bool> PRONAT_ReactivarAsignacionInstrumento(dynamic dto)
        {
            return await _iProductores_Repository.PRONAT_ReactivarAsignacionInstrumento(dto);
        }

        public async Task<bool> PRONAT_EliminarFisicoAsignacionInstrumento(dynamic dto)
        {
            return await _iProductores_Repository.PRONAT_EliminarFisicoAsignacionInstrumento(dto);
        }

        public async Task<List<V_DatosProductorDTO>?> PRONAT_LeerProductoresAsignadosATecnico(PRONAT_TecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_LeerProductoresAsignadosATecnico(item);
        }

        public async Task<List<V_DatosProductorDTO>?> PRONAT_LeerProductoresNOAsignadosATecnico(PRONAT_TecnicoDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_LeerProductoresNOAsignadosATecnico(item);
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

        public async Task<List<PRONAT_ReporteProductorDTO>> Leer_PRONAT_ReporteProductor()
        {
            return await _iPRONAT_Repository.Leer_PRONAT_ReporteProductor();
        }

        public async Task<List<PRONAT_LeerProductor_ProgramasDTO>?> PRONAT_LeerProductorProgramasXProductor(int iCveProductor)
        {
            return await _iPRONAT_Repository.PRONAT_LeerProductorProgramasXProductor(iCveProductor);
        }

        public async Task<List<V_DatosProductorDTO>?> PRONAT_LeerProductoresXECA(int iCveECA)
        {
            return await _iPRONAT_Repository.PRONAT_LeerProductoresXECA(iCveECA);
        }

        public async Task<List<V_DatosProductorDTO>?> PRONAT_LeerProductoresSinECA(int iCveTecnico)
        {
            return await _iPRONAT_Repository.PRONAT_LeerProductoresSinECA(iCveTecnico);
        }

        public async Task<bool> PRONAT_AgregarRelacionECA_Productor(PRONAT_ECA_PRODUCTORDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_AgregarRelacionECA_Productor(item);
        }

        public async Task<bool> PRONAT_AsignarProductorAECA(PRONAT_ECA_PRODUCTORDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_AsignarProductorAECA(item);
        }

        public async Task<bool> PRONAT_EliminarRelacionECAxPRODUCTOR(PRONAT_ECA_PRODUCTORDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_EliminarRelacionECAxPRODUCTOR(item);
        }

        public async Task<bool> PRONAT_CrearTransicionXProductor(PRONAT_LeerTransicionActivoXProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_CrearTransicionXProductor(item);
        }

        public async Task<bool> PRONAT_EditarTransicionXProductor(PRONAT_LeerTransicionActivoXProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_EditarTransicionXProductor(item);
        }

        public async Task<List<PRONAT_LeerTransicionActivoXProductorDTO>?> PRONAT_LeerTransicionActivoXProductor(PRONAT_LeerTransicionActivoXProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_LeerTransicionActivoXProductor(item);
        }

        public async Task<bool> PRONAT_EliminarTransicionXProductor(PRONAT_LeerTransicionActivoXProductorDTO item)
        {
            return await _iPRONAT_Repository.PRONAT_EliminarTransicionXProductor(item);
        }
    }
}