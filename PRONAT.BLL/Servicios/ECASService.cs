using AutoMapper;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DAL.Repositorios;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using PRONAT.Model;
using System.Data;

namespace PRONAT.BLL.Servicios
{
    public class ECASService : IECASService
    {
        private readonly IMapper _mapper;
        private readonly IECAS_Repository _iECAS_Repository;
        private readonly IPRONAT_Repository _iPRONAT_Repository;

        
        public ECASService(
            IMapper mapper,
            IECAS_Repository ECASRepository,
            IPRONAT_Repository pronatRepository
           )
        {
            _mapper = mapper;
            _iECAS_Repository = ECASRepository;
            _iPRONAT_Repository = pronatRepository;
        }

        public async Task<object?> PRONAT_ObteneDetallesECA(V_DatosECADTO item)
        {
            return await _iECAS_Repository.PRONAT_ObteneDetallesECA(item);
        }

        public async Task<bool> PRONAT_AgregarRelacionECA(PRONAT_Tecnico_ECADTO item)
        {
            return await _iPRONAT_Repository.PRONAT_AgregarRelacionECA(item);
        }

        public async Task<bool> PRONAT_EliminarRelacionECA(PRONAT_Tecnico_ECADTO item)
        {
            return await _iPRONAT_Repository.PRONAT_EliminarRelacionECA(item);
        }

        public async Task<bool> PRONAT_EliminarECA(PRONAT_ECADTO item)
        {
            return await _iPRONAT_Repository.PRONAT_EliminarECA(item);
        }

        public async Task<bool> PRONAT_CrearECA(V_DatosECADTO item)
        {
            return await _iPRONAT_Repository.PRONAT_CrearECA(item);
        }

        public async Task<bool> PRONAT_EditarECA(V_DatosECADTO item)
        {
            return await _iPRONAT_Repository.PRONAT_EditarECA(item);
        }

        public async Task<List<V_DatosECADTO>?> Leer_Lista_PRONAT_ECAS()
        {
            return await _iPRONAT_Repository.Leer_Lista_PRONAT_ECAS();
        }

        public async Task<List<V_DatosECADTO>?> Leer_Lista_PRONAT_ECASxPRODUCTOR(int iCveProductor)
        {
            return await _iPRONAT_Repository.Leer_Lista_PRONAT_ECASxPRODUCTOR(iCveProductor);
        }

        public async Task<List<V_DatosECADTO>?> Leer_Lista_PRONAT_ECASxTECNICO(int? iCveTecnico)
        {
            return await _iPRONAT_Repository.Leer_Lista_PRONAT_ECASxTECNICO(iCveTecnico);
        }

        public async Task<List<V_DatosECADTO>?> Leer_Lista_PRONAT_ECASxCVESADER(string cCveECA_SADER)
        {
            return await _iPRONAT_Repository.Leer_Lista_PRONAT_ECASxCVESADER(cCveECA_SADER);
        }

        public async Task<List<V_DatosECADTO>?> Leer_Lista_PRONAT_ECAS_Disponibles(V_DatosTecnicoDTO item)
        {
            return await _iPRONAT_Repository.Leer_Lista_PRONAT_ECAS_Disponibles(item);
        }
    }
}