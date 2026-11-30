using AutoMapper;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;

namespace PRONAT.BLL.Servicios
{
    public class ProgramasService : IProgramasService
    {
        private readonly IMapper _mapper;
        private readonly IPRONAT_Repository _iPRONAT_Repository;

        public ProgramasService(
            IMapper mapper,
            IPRONAT_Repository pronatRepository)
        {
            _mapper = mapper;
            _iPRONAT_Repository = pronatRepository;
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
    }
}
