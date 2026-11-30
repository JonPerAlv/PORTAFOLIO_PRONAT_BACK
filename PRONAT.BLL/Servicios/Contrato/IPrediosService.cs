using PRONAT.DTO;
using PRONAT.DTO.Instrumentos;

namespace PRONAT.BLL.Servicios.Contrato
{
    public interface IPrediosService
    {
        Task<bool> PRONAT_CrearPredioXProductor(PRONAT_LeerPredioActivoXProductorDTO item);
        Task<bool> PRONAT_EditarPredioXProductor(PRONAT_LeerPredioActivoXProductorDTO item);
        Task<bool> PRONAT_EliminarPredioXProductor(PRONAT_LeerPredioActivoXProductorDTO item);
        Task<List<PRONAT_LeerPredioActivoXProductorDTO>?> PRONAT_LeerPredioActivoXProductor(PRONAT_LeerPredioActivoXProductorDTO item);
        Task<bool> PRONAT_CrearTransicionXProductor(PRONAT_LeerTransicionActivoXProductorDTO item);
        Task<bool> PRONAT_EditarTransicionXProductor(PRONAT_LeerTransicionActivoXProductorDTO item);
        Task<bool> PRONAT_EliminarTransicionXProductor(PRONAT_LeerTransicionActivoXProductorDTO item);
        Task<List<PRONAT_LeerTransicionActivoXProductorDTO>?> PRONAT_LeerTransicionActivoXProductor(PRONAT_LeerTransicionActivoXProductorDTO item);
        Task<DatosGenerales> DatosGeneralesInstrumento(int iCveTecnico, int iCveProductor, int iCveEca, int iCvePredio);
        Task<CatEntidadFederativaDTO?> PRONAT_ObtenerEntidadXUbicacion(PRONAT_LeerPredioActivoXProductorDTO item);
    }
}
