using PRONAT.DTO;

namespace PRONAT.BLL.Servicios.Contrato
{
    public interface IECASService
    {
        Task<object?> PRONAT_ObteneDetallesECA(V_DatosECADTO item);
        Task<List<V_DatosECADTO>?> Leer_Lista_PRONAT_ECAS();
        Task<List<V_DatosECADTO>?> Leer_Lista_PRONAT_ECASxPRODUCTOR(int iCveProductor);
        Task<List<V_DatosECADTO>?> Leer_Lista_PRONAT_ECASxTECNICO(int? iCveTecnico);
        Task<List<V_DatosECADTO>?> Leer_Lista_PRONAT_ECASxCVESADER(string cCveECA_SADER);
        Task<List<V_DatosECADTO>?> Leer_Lista_PRONAT_ECAS_Disponibles(V_DatosTecnicoDTO item);
        Task<bool> PRONAT_AgregarRelacionECA(PRONAT_Tecnico_ECADTO item);
        Task<bool> PRONAT_EliminarRelacionECA(PRONAT_Tecnico_ECADTO item);
        Task<bool> PRONAT_EliminarECA(PRONAT_ECADTO item);
        Task<bool> PRONAT_CrearECA(V_DatosECADTO item);
        Task<bool> PRONAT_EditarECA(V_DatosECADTO item);
    }
}