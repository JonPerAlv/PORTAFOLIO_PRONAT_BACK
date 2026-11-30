using PRONAT.DTO;

namespace PRONAT.BLL.Servicios.Contrato
{
    public interface IProductoresService
    {
        Task<V_DatosProductorDTO?> Leer_V_DatosProductor(int iCveProductor);
        Task<bool> PRONAT_ADD_V_DatosProductor(V_DatosProductorDTO item);
        Task<bool> PRONAT_Editar_V_DatosProductor(V_DatosProductorDTO item);
        Task<bool> PRONAT_VerificarProductor(PRONAT_ProductorDTO item);
        Task<bool> PRONAT_Leer_VerificarProductor(int iCveProductor);
        Task<bool> PRONAT_AsignarProductorATecnico(PRONAT_Tecnico_ProductorDTO item);
        Task<bool> PRONAT_DesasignarProductorATecnico(PRONAT_Tecnico_ProductorDTO item);
        Task<bool> PRONAT_ReasignarProductorXID(CambioPRONATTecnicoDTO item);
        Task<bool> PRONAT_AsignarProductorInstrumento(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item);
        Task<bool> PRONAT_QuitarAsignacionProductorInstrumento(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item);
        Task<bool> PRONAT_ReactivarAsignacionInstrumento(dynamic dto);
        Task<bool> PRONAT_EliminarFisicoAsignacionInstrumento(dynamic dto);
        Task<List<V_DatosProductorDTO>?> PRONAT_LeerProductoresAsignadosATecnico(PRONAT_TecnicoDTO item);
        Task<List<V_DatosProductorDTO>?> PRONAT_LeerProductoresNOAsignadosATecnico(PRONAT_TecnicoDTO item);
        Task<List<SP_PRONAT_ProductoresConVerificacion_DetalleDTO>?> SP_PRONAT_ProductoresConVerificacion_Detalle(PRONAT_TecnicoDTO item);
        Task<SP_PRONAT_ProductoresConVerificacion_ResumenDTO?> SP_PRONAT_ProductoresConVerificacion_Resumen(PRONAT_TecnicoDTO item);
        Task<List<SP_PRONAT_ProductoresConAsignacion_DetalleDTO>?> SP_PRONAT_ProductoresConAsignacion_Detalle(PRONAT_TecnicoDTO item);
        Task<SP_PRONAT_ProductoresConAsignacion_ResumenDTO?> SP_PRONAT_ProductoresConAsignacion_Resumen(PRONAT_TecnicoDTO item);
        Task<List<PRONAT_ReporteProductorDTO>> Leer_PRONAT_ReporteProductor();
        Task<List<PRONAT_LeerProductor_ProgramasDTO>?> PRONAT_LeerProductorProgramasXProductor(int iCveProductor);
        Task<List<V_DatosProductorDTO>?> PRONAT_LeerProductoresXECA(int iCveECA);
        Task<List<V_DatosProductorDTO>?> PRONAT_LeerProductoresSinECA(int iCveTecnico);
        Task<bool> PRONAT_AgregarRelacionECA_Productor(PRONAT_ECA_PRODUCTORDTO item);
        Task<bool> PRONAT_AsignarProductorAECA(PRONAT_ECA_PRODUCTORDTO item);
        Task<bool> PRONAT_EliminarRelacionECAxPRODUCTOR(PRONAT_ECA_PRODUCTORDTO item);
        Task<bool> PRONAT_CrearTransicionXProductor(PRONAT_LeerTransicionActivoXProductorDTO item);
        Task<bool> PRONAT_EditarTransicionXProductor(PRONAT_LeerTransicionActivoXProductorDTO item);
        Task<List<PRONAT_LeerTransicionActivoXProductorDTO>?> PRONAT_LeerTransicionActivoXProductor(PRONAT_LeerTransicionActivoXProductorDTO item);
        Task<bool> PRONAT_EliminarTransicionXProductor(PRONAT_LeerTransicionActivoXProductorDTO item);
    }
}
