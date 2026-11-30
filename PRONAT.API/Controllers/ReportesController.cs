using Microsoft.AspNetCore.Mvc;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DTO;
using PRONAT.DTO.Instrumentos;

namespace PRONAT.API.Controllers
{
    [Route("api/[controller]")]
    public class ReportesController : BaseApiController
    {
        private readonly IReportesService _reportesService;

        public ReportesController(IReportesService reportesService)
        {
            _reportesService = reportesService;
        }

        /// <summary>
        /// Obtiene el reporte general de productores
        /// </summary>
        [HttpGet]
        [Route("Leer_PRONAT_ReporteProductor")]
        public async Task<IActionResult> Leer_PRONAT_ReporteProductor()
        {
            return await HandleAsync(async () => await _reportesService.Leer_PRONAT_ReporteProductor(), "Reportes/Leer_PRONAT_ReporteProductor Exitoso");
        }

        /// <summary>
        /// Obtiene el detalle de productores con verificación por técnico
        /// </summary>
        [HttpPost]
        [Route("SP_PRONAT_ProductoresConVerificacion_Detalle")]
        public async Task<IActionResult> SP_PRONAT_ProductoresConVerificacion_Detalle([FromBody] PRONAT_TecnicoDTO item)
        {
            return await HandleAsync(async () => await _reportesService.SP_PRONAT_ProductoresConVerificacion_Detalle(item), "Reportes/SP_PRONAT_ProductoresConVerificacion_Detalle Exitoso");
        }

        /// <summary>
        /// Obtiene el resumen de productores con verificación por técnico
        /// </summary>
        [HttpPost]
        [Route("SP_PRONAT_ProductoresConVerificacion_Resumen")]
        public async Task<IActionResult> SP_PRONAT_ProductoresConVerificacion_Resumen([FromBody] PRONAT_TecnicoDTO item)
        {
            return await HandleAsync(async () => await _reportesService.SP_PRONAT_ProductoresConVerificacion_Resumen(item), "Reportes/SP_PRONAT_ProductoresConVerificacion_Resumen Exitoso");
        }

        /// <summary>
        /// Obtiene el resumen de productores con asignación por técnico
        /// </summary>
        [HttpPost]
        [Route("SP_PRONAT_ProductoresConAsignacion_Resumen")]
        public async Task<IActionResult> SP_PRONAT_ProductoresConAsignacion_Resumen([FromBody] PRONAT_TecnicoDTO item)
        {
            return await HandleAsync(async () => await _reportesService.SP_PRONAT_ProductoresConAsignacion_Resumen(item), "Reportes/SP_PRONAT_ProductoresConAsignacion_Resumen Exitoso");
        }

        /// <summary>
        /// Obtiene el detalle de productores con asignación por técnico
        /// </summary>
        [HttpPost]
        [Route("SP_PRONAT_ProductoresConAsignacion_Detalle")]
        public async Task<IActionResult> SP_PRONAT_ProductoresConAsignacion_Detalle([FromBody] PRONAT_TecnicoDTO item)
        {
            return await HandleAsync(async () => await _reportesService.SP_PRONAT_ProductoresConAsignacion_Detalle(item), "Reportes/SP_PRONAT_ProductoresConAsignacion_Detalle Exitoso");
        }

        /// <summary>
        /// Obtiene los KPIs (contadores) de productores con asignación - OPTIMIZADO
        /// </summary>
        [HttpPost]
        [Route("SP_PRONAT_ProductoresConAsignacion_KPIs")]
        public async Task<IActionResult> SP_PRONAT_ProductoresConAsignacion_KPIs([FromBody] PRONAT_TecnicoDTO item)
        {
            return await HandleAsync(async () => await _reportesService.SP_PRONAT_ProductoresConAsignacion_KPIs(item), "Reportes/SP_PRONAT_ProductoresConAsignacion_KPIs Exitoso");
        }

        // ========== NUEVOS ENDPOINTS PARA REPORTES DE INSTRUMENTOS ==========

        /// <summary>
        /// Obtener reporte de productores con colmenas/ganado (detalle)
        /// </summary>
        [HttpPost]
        [Route("ReporteProductoresColmenasGanado")]
        public async Task<IActionResult> ReporteProductoresColmenasGanado([FromBody] FiltroReporteColmenasGanadoDTO filtro)
        {
            return await HandleAsync(async () => await _reportesService.ReporteProductoresColmenasGanado(filtro), "Reportes/ReporteProductoresColmenasGanado Exitoso");
        }

        /// <summary>
        /// Obtener resumen de productores con colmenas/ganado
        /// </summary>
        [HttpGet]
        [Route("ResumenProductoresColmenasGanado")]
        public async Task<IActionResult> ResumenProductoresColmenasGanado()
        {
            return await HandleAsync(async () => await _reportesService.ResumenProductoresColmenasGanado(), "Reportes/ResumenProductoresColmenasGanado Exitoso");
        }

        /// <summary>
        /// Obtener reporte general de instrumentos para exportar a CSV
        /// </summary>
        [HttpGet]
        [Route("ReporteGeneralInstrumentosCSV")]
        public async Task<IActionResult> ReporteGeneralInstrumentosCSV()
        {
            return await HandleAsync(async () => await _reportesService.ReporteGeneralInstrumentosCSV(), "Reportes/ReporteGeneralInstrumentosCSV Exitoso");
        }

        /// <summary>
        /// Obtener padrón general completo (Técnico/ECA/Productor/Predio) para exportar a CSV
        /// </summary>
        [HttpGet]
        [Route("PadronGeneral")]
        public async Task<IActionResult> PadronGeneral()
        {
            return await HandleAsync(async () => await _reportesService.PadronGeneral(), "Reportes/PadronGeneral Exitoso");
        }

        // ========== ENDPOINTS PARA EXPORTACIÓN DE TABLAS COMPLETAS ==========

        /// <summary>
        /// Obtener tabla completa de productores
        /// </summary>
        [HttpGet]
        [Route("TablaProductores")]
        public async Task<IActionResult> TablaProductores()
        {
            return await HandleAsync(async () => await _reportesService.TablaProductores(), "Reportes/TablaProductores Exitoso");
        }

        /// <summary>
        /// Obtener tabla completa de técnicos
        /// </summary>
        [HttpGet]
        [Route("TablaTecnicos")]
        public async Task<IActionResult> TablaTecnicos()
        {
            return await HandleAsync(async () => await _reportesService.TablaTecnicos(), "Reportes/TablaTecnicos Exitoso");
        }

        /// <summary>
        /// Obtener tabla completa de ECAs
        /// </summary>
        [HttpGet]
        [Route("TablaECAs")]
        public async Task<IActionResult> TablaECAs()
        {
            return await HandleAsync(async () => await _reportesService.TablaECAs(), "Reportes/TablaECAs Exitoso");
        }

        /// <summary>
        /// Obtener tabla completa de predios
        /// </summary>
        [HttpGet]
        [Route("TablaPredios")]
        public async Task<IActionResult> TablaPredios()
        {
            return await HandleAsync(async () => await _reportesService.TablaPredios(), "Reportes/TablaPredios Exitoso");
        }

        /// <summary>
        /// Obtener relación completa de Técnico-Productor
        /// </summary>
        [HttpGet]
        [Route("RelacionTecnicoProductor")]
        public async Task<IActionResult> RelacionTecnicoProductor()
        {
            return await HandleAsync(async () => await _reportesService.RelacionTecnicoProductor(), "Reportes/RelacionTecnicoProductor Exitoso");
        }

        /// <summary>
        /// Obtener relación completa de ECA-Productor
        /// </summary>
        [HttpGet]
        [Route("RelacionECAProductor")]
        public async Task<IActionResult> RelacionECAProductor()
        {
            return await HandleAsync(async () => await _reportesService.RelacionECAProductor(), "Reportes/RelacionECAProductor Exitoso");
        }

        /// <summary>
        /// Obtener relación completa de Técnico-ECA
        /// </summary>
        [HttpGet]
        [Route("RelacionTecnicoECA")]
        public async Task<IActionResult> RelacionTecnicoECA()
        {
            return await HandleAsync(async () => await _reportesService.RelacionTecnicoECA(), "Reportes/RelacionTecnicoECA Exitoso");
        }

        /// <summary>
        /// Obtener relación completa de Productor-Predio
        /// </summary>
        [HttpGet]
        [Route("RelacionProductorPredio")]
        public async Task<IActionResult> RelacionProductorPredio()
        {
            return await HandleAsync(async () => await _reportesService.RelacionProductorPredio(), "Reportes/RelacionProductorPredio Exitoso");
        }
    }
}
