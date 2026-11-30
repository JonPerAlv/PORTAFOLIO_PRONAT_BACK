using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using PRONAT.DTO.Instrumentos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PRONAT.BLL.Servicios
{
    public class ReportesService : IReportesService
    {
        private readonly IReportesRepository _reportesRepository;

        public ReportesService(IReportesRepository reportesRepository)
        {
            _reportesRepository = reportesRepository;
        }

        public async Task<List<PRONAT_ReporteProductorDTO>> Leer_PRONAT_ReporteProductor()
        {
            return await _reportesRepository.Leer_PRONAT_ReporteProductor();
        }

        public async Task<object> SP_PRONAT_ProductoresConVerificacion_Detalle(PRONAT_TecnicoDTO item)
        {
            return await _reportesRepository.SP_PRONAT_ProductoresConVerificacion_Detalle(item);
        }

        public async Task<object> SP_PRONAT_ProductoresConVerificacion_Resumen(PRONAT_TecnicoDTO item)
        {
            return await _reportesRepository.SP_PRONAT_ProductoresConVerificacion_Resumen(item);
        }

        public async Task<object> SP_PRONAT_ProductoresConAsignacion_Resumen(PRONAT_TecnicoDTO item)
        {
            return await _reportesRepository.SP_PRONAT_ProductoresConAsignacion_Resumen(item);
        }

        public async Task<object> SP_PRONAT_ProductoresConAsignacion_Detalle(PRONAT_TecnicoDTO item)
        {
            return await _reportesRepository.SP_PRONAT_ProductoresConAsignacion_Detalle(item);
        }

        public async Task<object> SP_PRONAT_ProductoresConAsignacion_KPIs(PRONAT_TecnicoDTO item)
        {
            return await _reportesRepository.SP_PRONAT_ProductoresConAsignacion_KPIs(item);
        }

        // ========== NUEVOS MÉTODOS PARA REPORTES DE INSTRUMENTOS ==========

        public async Task<List<ProductorColmenasGanadoDTO>> ReporteProductoresColmenasGanado(FiltroReporteColmenasGanadoDTO filtro)
        {
            return await _reportesRepository.ReporteProductoresColmenasGanado(filtro);
        }

        public async Task<List<ResumenProductorColmenasGanadoDTO>> ResumenProductoresColmenasGanado()
        {
            return await _reportesRepository.ResumenProductoresColmenasGanado();
        }

        public async Task<List<object>> ReporteGeneralInstrumentosCSV()
        {
            return await _reportesRepository.ReporteGeneralInstrumentosCSV();
        }

        public async Task<List<object>> PadronGeneral()
        {
            return await _reportesRepository.PadronGeneral();
        }

        // ========== EXPORTACIÓN DE TABLAS COMPLETAS ==========

        public async Task<List<object>> TablaProductores()
        {
            return await _reportesRepository.TablaProductores();
        }

        public async Task<List<object>> TablaTecnicos()
        {
            return await _reportesRepository.TablaTecnicos();
        }

        public async Task<List<object>> TablaECAs()
        {
            return await _reportesRepository.TablaECAs();
        }

        public async Task<List<object>> TablaPredios()
        {
            return await _reportesRepository.TablaPredios();
        }

        public async Task<List<object>> RelacionTecnicoProductor()
        {
            return await _reportesRepository.RelacionTecnicoProductor();
        }

        public async Task<List<object>> RelacionECAProductor()
        {
            return await _reportesRepository.RelacionECAProductor();
        }

        public async Task<List<object>> RelacionTecnicoECA()
        {
            return await _reportesRepository.RelacionTecnicoECA();
        }

        public async Task<List<object>> RelacionProductorPredio()
        {
            return await _reportesRepository.RelacionProductorPredio();
        }
    }
}
