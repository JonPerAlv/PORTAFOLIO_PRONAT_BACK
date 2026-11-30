using PRONAT.DTO;

namespace PRONAT.BLL.Servicios.Contrato
{
    public interface IProgramasService
    {
        Task<bool> PRONAT_EliminarProgramaXProductor(PRONAT_LeerProductor_ProgramasDTO item);
        Task<bool> PRONAT_CrearprogramaXProductor(PRONAT_Productor_ProgramasDTO item);
        Task<bool> PRONAT_EditarprogramaXProductor(PRONAT_Productor_ProgramasDTO item);
    }
}
