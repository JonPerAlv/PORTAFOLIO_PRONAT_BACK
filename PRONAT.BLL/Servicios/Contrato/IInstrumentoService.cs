using PRONAT.DTO;
using PRONAT.DTO.Instrumentos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.BLL.Servicios.Contrato
{
    public interface IInstrumentoService
    {
        Task<bool> ActualizarInstrumentoMaiz(PRONAT_InstrumentoMaizDTO item, long iCveInstrumentoAsignacion);
        Task<InstrumentoMaizDatosGenerales> ObtenerInstrumentoMaiz(long iIdIntrumentoMaiz, long iCveInstrumentoAsignacion);

        Task<InstrumentoLecheDatosGenerales> ObtenerInstrumentoLeche(long iIdIntrumentoLeche, long iCveInstrumentoAsignacion);
        Task<bool> ActualizarInstrumentoLeche(PRONAT_InstrumentoLecheDTO item, long iCveInstrumentoAsignacion);

        Task<InstrumentoFrijolDatosGenerales> ObtenerInstrumentoFrijol(long iIdIntrumentoFrijol, long iCveInstrumentoAsignacion);
        Task<bool> ActualizarInstrumentoFrijol(PRONAT_InstrumentoFrijolDTO item, long iCveInstrumentoAsignacion);
        Task<object> DatosGeneralesInstrumento(int iCveTecnico, int iCveProductor, int iCveEca, int iCvePredio);

        // Nuevos métodos para gestión de instrumentos de programación
        Task<int> CrearInstrumentoProgramacion(CrearInstrumentoProgramacionDTO item);
        Task<bool> ActualizarInstrumentoProgramacion(ActualizarInstrumentoProgramacionDTO item);
        Task<bool> ActualizarEstadoInstrumento(ActualizarEstadoInstrumentoDTO item);
        Task<object> ListarInstrumentosProgramacion(int? iCveCultivoSistema, int? iAnio, bool bSoloActivos);
        Task<List<InstrumentoAsignadoDTO>> ConsultarInstrumentosAsignados(FiltroInstrumentosAsignadosDTO filtro);
        Task<List<InstrumentoAsignacionDetalleDTO>> ObtenerDetalleAsignacionesInstrumento(int iCveInstrumentoProgramacion, int? iCveCatEstatusAsignacion);

        Task<InstrumentoMielDatosGenerales> ObtenerInstrumentoMielApi(long iIdIntrumentoMiel, long iCveInstrumentoAsignacion);
        Task<InstrumentoMielDatosGenerales> ObtenerInstrumentoMielMeliponina(long iIdIntrumentoMiel, long iCveInstrumentoAsignacion);
        Task<bool> ActualizarInstrumentoMielApis(InstrumentoMielApis item, long iCveInstrumentoAsignacion);
        Task<bool> ActualizarInstrumentoMielMeliponina(InstrumentoMielMeliponinas item, long iCveInstrumentoAsignacion);

        Task<bool> CompletarInstrumentoAsignacionMaiz(PRONAT_InstrumentoMaizDTO item, long iCveInstrumentoAsignacion);
        Task<bool> CompletarInstrumentoAsignacionFrijol(PRONAT_InstrumentoFrijolDTO item, long iCveInstrumentoAsignacion);
        Task<bool> CompletarInstrumentoAsignacionLeche(PRONAT_InstrumentoLecheDTO item, long iCveInstrumentoAsignacion);
        Task<bool> CompletarInstrumentoAsignacionMielApi(InstrumentoMielApis item, long iCveInstrumentoAsignacion);
        Task<bool> CompletarInstrumentoAsignacionMielMeliponinas(InstrumentoMielMeliponinas item, long iCveInstrumentoAsignacion);

        // Métodos para gestión de asignaciones de instrumentos
        Task<ValidarInstrumentoHijosResponseDTO> ValidarInstrumentoTieneHijos(ValidarInstrumentoHijosDTO item);
        Task<bool> EliminarInstrumentoFisico(EliminarInstrumentoDTO item);
        Task<bool> CancelarInstrumento(CancelarInstrumentoDTO item);
    }
}
