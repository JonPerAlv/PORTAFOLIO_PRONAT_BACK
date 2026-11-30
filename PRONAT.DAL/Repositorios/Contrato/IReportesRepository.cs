using PRONAT.DTO;
using PRONAT.DTO.Instrumentos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PRONAT.DAL.Repositorios.Contrato
{
    public interface IReportesRepository
    {
        Task<List<PRONAT_ReporteProductorDTO>> Leer_PRONAT_ReporteProductor();
        Task<object> SP_PRONAT_ProductoresConVerificacion_Detalle(PRONAT_TecnicoDTO item);
        Task<object> SP_PRONAT_ProductoresConVerificacion_Resumen(PRONAT_TecnicoDTO item);
        Task<object> SP_PRONAT_ProductoresConAsignacion_Resumen(PRONAT_TecnicoDTO item);
        Task<object> SP_PRONAT_ProductoresConAsignacion_Detalle(PRONAT_TecnicoDTO item);
        Task<object> SP_PRONAT_ProductoresConAsignacion_KPIs(PRONAT_TecnicoDTO item);

        // Nuevos métodos para reportes de instrumentos
        Task<List<ProductorColmenasGanadoDTO>> ReporteProductoresColmenasGanado(FiltroReporteColmenasGanadoDTO filtro);
        Task<List<ResumenProductorColmenasGanadoDTO>> ResumenProductoresColmenasGanado();
        Task<List<object>> ReporteGeneralInstrumentosCSV();

        // Padrón General
        Task<List<object>> PadronGeneral();

        // Exportación de tablas completas
        Task<List<object>> TablaProductores();
        Task<List<object>> TablaTecnicos();
        Task<List<object>> TablaECAs();
        Task<List<object>> TablaPredios();
        Task<List<object>> RelacionTecnicoProductor();
        Task<List<object>> RelacionECAProductor();
        Task<List<object>> RelacionTecnicoECA();
        Task<List<object>> RelacionProductorPredio();
    }
}
