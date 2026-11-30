using Microsoft.AspNetCore.Mvc;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DTO;
using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace PRONAT.API.Controllers
{
    /// <summary>
    /// Controlador para diagnóstico del sistema PRONAT
    /// Usa los 9 nuevos stored procedures optimizados (2025)
    /// OPTIMIZADO PARA VELOCIDAD - ojo debe ser rapido
    /// </summary>
    [Route("api/[controller]")]
    public class DiagnosticoController : BaseApiController
    {
        private readonly IDiagnosticoService _diagnosticoService;

        public DiagnosticoController(IDiagnosticoService diagnosticoService)
        {
            _diagnosticoService = diagnosticoService;
        }

        // ========================================
        // SP1: PRONAT_DIAGNOSTICO_General
        // ========================================
        /// <summary>
        /// Obtiene el diagnóstico general del sistema con métricas
        /// GET: api/Diagnostico/General
        /// </summary>
        [HttpGet]
        [Route("General")]
        public async Task<IActionResult> ObtenerDiagnosticoGeneral()
        {
            return await HandleAsync(
                async () => await _diagnosticoService.ObtenerDiagnosticoGeneral(),
                "Diagnóstico general obtenido exitosamente"
            );
        }

        // ========================================
        // SP2: PRONAT_DIAGNOSTICO_Productores
        // OPTIMIZADO PARA DATASETS GRANDES (20K+ registros)
        // ========================================
        /// <summary>
        /// Obtiene lista de todos los productores con problemas
        /// GET: api/Diagnostico/Productores
        /// OPTIMIZADO: Usa respuesta directa sin wrapper para mejor velocidad
        /// </summary>
        [HttpGet]
        [Route("Productores")]
        public async Task<IActionResult> ObtenerDiagnosticoProductores()
        {
            // Use standard wrapper so frontend expecting ResponseApi receives consistent shape
            return await HandleAsync(
                async () => await _diagnosticoService.ObtenerDiagnosticoProductores(),
                "Lista de productores obtenida"
            );
        }

        /// <summary>
        /// Obtiene lista paginada de productores con problemas
        /// GET: api/Diagnostico/Productores/Paginado?pageNumber=1&pageSize=50&filtroProblemas=SinECA,SinTecnico
        /// </summary>
        [HttpGet]
        [Route("Productores/Paginado")]
        public async Task<IActionResult> ObtenerDiagnosticoProductoresPaginado(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 50,
            [FromQuery] string? sortBy = null,
            [FromQuery] string? sortDirection = "ASC",
            [FromQuery] string? searchTerm = null,
            [FromQuery] string? filtroProblemas = null)
        {
            return await HandleAsync(
                async () => await _diagnosticoService.ObtenerDiagnosticoProductoresPaginado(
                    pageNumber, pageSize, sortBy, sortDirection, searchTerm, filtroProblemas),
                "Lista paginada de productores obtenida"
            );
        }

        // ========================================
        // SP3: PRONAT_DIAGNOSTICO_Productores_CVE
        // ========================================
        /// <summary>
        /// Obtiene detalle de un productor específico
        /// GET: api/Diagnostico/Productores/{iCveProductor}
        /// </summary>
        [HttpGet]
        [Route("Productores/{iCveProductor}")]
        public async Task<IActionResult> ObtenerDiagnosticoProductor(int iCveProductor)
        {
            return await HandleAsync(
                async () => await _diagnosticoService.ObtenerDiagnosticoProductor(iCveProductor),
                "Detalle de productor obtenido exitosamente"
            );
        }

        // ========================================
        // SP4: PRONAT_DIAGNOSTICO_Tecnicos
        // ========================================
        /// <summary>
        /// Obtiene lista de todos los técnicos con problemas
        /// GET: api/Diagnostico/Tecnicos
        /// </summary>
        [HttpGet]
        [Route("Tecnicos")]
        public async Task<IActionResult> ObtenerDiagnosticoTecnicos()
        {
            return await HandleAsync(
                async () => await _diagnosticoService.ObtenerDiagnosticoTecnicos(),
                "Diagnóstico de técnicos obtenido exitosamente"
            );
        }

        // ========================================
        // SP5: PRONAT_DIAGNOSTICO_Tecnicos_CVE
        // ========================================
        /// <summary>
        /// Obtiene detalle de un técnico específico
        /// GET: api/Diagnostico/Tecnicos/{iCveTecnico}
        /// </summary>
        [HttpGet]
        [Route("Tecnicos/{iCveTecnico}")]
        public async Task<IActionResult> ObtenerDiagnosticoTecnico(int iCveTecnico)
        {
            return await HandleAsync(
                async () => await _diagnosticoService.ObtenerDiagnosticoTecnico(iCveTecnico),
                "Detalle de técnico obtenido exitosamente"
            );
        }

        // ========================================
        // SP6: PRONAT_DIAGNOSTICO_Tecnicos_Detalle
        // ========================================
        /// <summary>
        /// Obtiene productores con problemas de un técnico específico
        /// GET: api/Diagnostico/Tecnicos/{iCveTecnico}/Productores
        /// </summary>
        [HttpGet]
        [Route("Tecnicos/{iCveTecnico}/Productores")]
        public async Task<IActionResult> ObtenerDiagnosticoTecnicoProductores(int iCveTecnico)
        {
            return await HandleAsync(
                async () => await _diagnosticoService.ObtenerDiagnosticoTecnicoProductores(iCveTecnico),
                "Productores del técnico obtenidos exitosamente"
            );
        }

        // ========================================
        // SP7: PRONAT_DIAGNOSTICO_ECAs
        // ========================================
        /// <summary>
        /// Obtiene lista de todas las ECAs con problemas
        /// GET: api/Diagnostico/ECAs
        /// </summary>
        [HttpGet]
        [Route("ECAs")]
        public async Task<IActionResult> ObtenerDiagnosticoECAs()
        {
            return await HandleAsync(
                async () => await _diagnosticoService.ObtenerDiagnosticoECAs(),
                "Diagnóstico de ECAs obtenido exitosamente"
            );
        }

        /// <summary>
        /// Obtiene lista paginada de ECAs con problemas
        /// GET: api/Diagnostico/ECAs/Paginado?pageNumber=1&pageSize=50
        /// </summary>
        [HttpGet]
        [Route("ECAs/Paginado")]
        public async Task<IActionResult> ObtenerDiagnosticoECAsPaginado(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 50,
            [FromQuery] string? sortBy = null,
            [FromQuery] string? sortDirection = "ASC",
            [FromQuery] string? searchTerm = null)
        {
            return await HandleAsync(
                async () => await _diagnosticoService.ObtenerDiagnosticoECAsPaginado(
                    pageNumber, pageSize, sortBy, sortDirection, searchTerm),
                "Lista paginada de ECAs obtenida"
            );
        }

        // ========================================
        // SP8: PRONAT_DIAGNOSTICO_ECAs_CVE
        // ========================================
        /// <summary>
        /// Obtiene detalle de una ECA específica
        /// GET: api/Diagnostico/ECAs/{iCveECA}
        /// </summary>
        [HttpGet]
        [Route("ECAs/{iCveECA}")]
        public async Task<IActionResult> ObtenerDiagnosticoECA(int iCveECA)
        {
            return await HandleAsync(
                async () => await _diagnosticoService.ObtenerDiagnosticoECA(iCveECA),
                "Detalle de ECA obtenido exitosamente"
            );
        }

        // ========================================
        // SP9: PRONAT_DIAGNOSTICO_ECAs_Detalle
        // ========================================
        /// <summary>
        /// Obtiene productores con problemas de una ECA específica
        /// GET: api/Diagnostico/ECAs/{iCveECA}/Productores
        /// </summary>
        [HttpGet]
        [Route("ECAs/{iCveECA}/Productores")]
        public async Task<IActionResult> ObtenerDiagnosticoECAProductores(int iCveECA)
        {
            return await HandleAsync(
                async () => await _diagnosticoService.ObtenerDiagnosticoECAProductores(iCveECA),
                "Productores de la ECA obtenidos exitosamente"
            );
        }
    }
}
