using Microsoft.AspNetCore.Mvc;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DTO;

namespace PRONAT.API.Controllers
{
    /// <summary>
    /// Controlador para migraciones y gestión de relaciones Técnico-ECA-Productor
    /// Elimina el estado "limbo" de productores sin ECAs
    /// </summary>
    [Route("api/[controller]")]
    public class MigracionesController : BaseApiController
    {
        private readonly IMigracionesService _migracionesService;

        public MigracionesController(IMigracionesService migracionesService)
        {
            _migracionesService = migracionesService;
        }

        // ========================================
        // DIAGNÓSTICO
        // ========================================

        /// <summary>
        /// Obtiene lista paginada de productores con problemas de relaciones
        /// POST: api/Migraciones/DiagnosticoProductores
        /// </summary>
        [HttpPost]
        [Route("DiagnosticoProductores")]
        public async Task<IActionResult> DiagnosticoProductores([FromBody] DiagnosticoProductorRequestDTO request)
        {
            return await HandleAsync(
                async () => await _migracionesService.SP_PRONAT_DiagnosticoProductores_Paginado(request),
                "Diagnóstico de productores obtenido exitosamente"
            );
        }

        /// <summary>
        /// Obtiene KPIs de problemas en productores
        /// GET: api/Migraciones/DiagnosticoKPIs?iCveEntidadFederativa=5
        /// </summary>
        [HttpGet]
        [Route("DiagnosticoKPIs")]
        public async Task<IActionResult> DiagnosticoKPIs([FromQuery] int? iCveEntidadFederativa)
        {
            return await HandleAsync(
                async () => await _migracionesService.SP_PRONAT_DiagnosticoProductores_KPIs(iCveEntidadFederativa),
                "KPIs de diagnóstico obtenidos exitosamente"
            );
        }

        // ========================================
        // VALIDACIÓN Y BAJA DE TÉCNICO
        // ========================================

        /// <summary>
        /// Valida si un técnico puede darse de baja (sin ECAs ni productores)
        /// GET: api/Migraciones/ValidarBajaTecnico/123
        /// </summary>
        [HttpGet]
        [Route("ValidarBajaTecnico/{iCveTecnico}")]
        public async Task<IActionResult> ValidarBajaTecnico(int iCveTecnico)
        {
            return await HandleAsync(
                async () => await _migracionesService.SP_PRONAT_ValidarBajaTecnico(iCveTecnico),
                "Validación de baja realizada exitosamente"
            );
        }

        /// <summary>
        /// Da de baja a un técnico (solo si no tiene asignaciones o fueron migradas)
        /// POST: api/Migraciones/DarDeBajaTecnico
        /// </summary>
        [HttpPost]
        [Route("DarDeBajaTecnico")]
        public async Task<IActionResult> DarDeBajaTecnico([FromBody] DarDeBajaTecnicoDTO request)
        {
            return await HandleAsync(
                async () => await _migracionesService.SP_PRONAT_DarDeBajaTecnico(request),
                "Operación de baja procesada"
            );
        }

        // ========================================
        // MIGRACIONES
        // ========================================

        /// <summary>
        /// Migra una ECA completa con todos sus productores a otro técnico
        /// POST: api/Migraciones/MigrarECA
        /// </summary>
        [HttpPost]
        [Route("MigrarECA")]
        public async Task<IActionResult> MigrarECA([FromBody] MigrarECADTO request)
        {
            return await HandleAsync(
                async () => await _migracionesService.SP_PRONAT_MigrarECA(request),
                "Operación de migración procesada"
            );
        }

        /// <summary>
        /// Migra un productor individual a otro técnico y ECA
        /// POST: api/Migraciones/MigrarProductor
        /// </summary>
        [HttpPost]
        [Route("MigrarProductor")]
        public async Task<IActionResult> MigrarProductor([FromBody] MigrarProductorDTO request)
        {
            return await HandleAsync(
                async () => await _migracionesService.SP_PRONAT_MigrarProductor(request),
                "Operación de migración procesada"
            );
        }

        /// <summary>
        /// Migra masivamente todos los productores sin ECA de un técnico a una ECA específica
        /// POST: api/Migraciones/MigrarProductoresSinECA
        /// </summary>
        [HttpPost]
        [Route("MigrarProductoresSinECA")]
        public async Task<IActionResult> MigrarProductoresSinECA([FromBody] MigrarProductoresMasivoDTO request)
        {
            return await HandleAsync(
                async () => await _migracionesService.SP_PRONAT_MigrarProductoresSinECA_Masivo(request),
                "Operación de migración masiva procesada"
            );
        }

        // ========================================
        // UTILIDADES
        // ========================================

        /// <summary>
        /// Lista técnicos activos disponibles para migración
        /// GET: api/Migraciones/ListarTecnicosActivos?iCveEntidadFederativa=5&cFiltroNombre=Juan
        /// </summary>
        [HttpGet]
        [Route("ListarTecnicosActivos")]
        public async Task<IActionResult> ListarTecnicosActivos([FromQuery] int? iCveEntidadFederativa, [FromQuery] string? cFiltroNombre)
        {
            return await HandleAsync(
                async () => await _migracionesService.SP_PRONAT_ListarTecnicosActivos(iCveEntidadFederativa, cFiltroNombre),
                "Lista de técnicos activos obtenida exitosamente"
            );
        }

        /// <summary>
        /// Lista ECAs de un técnico específico
        /// GET: api/Migraciones/ListarECAsDelTecnico/123
        /// </summary>
        [HttpGet]
        [Route("ListarECAsDelTecnico/{iCveTecnico}")]
        public async Task<IActionResult> ListarECAsDelTecnico(int iCveTecnico)
        {
            return await HandleAsync(
                async () => await _migracionesService.SP_PRONAT_ListarECAsDelTecnico(iCveTecnico),
                "Lista de ECAs obtenida exitosamente"
            );
        }

        /// <summary>
        /// Obtiene productores sin ECA de un técnico (estado LIMBO)
        /// GET: api/Migraciones/ProductoresSinECA/123?iStartRow=0&iPageSize=50
        /// </summary>
        [HttpGet]
        [Route("ProductoresSinECA/{iCveTecnico}")]
        public async Task<IActionResult> ProductoresSinECA(int iCveTecnico, [FromQuery] int iStartRow = 0, [FromQuery] int iPageSize = 50)
        {
            return await HandleAsync(
                async () => await _migracionesService.SP_PRONAT_ProductoresSinECA_DelTecnico(iCveTecnico, iStartRow, iPageSize),
                "Productores sin ECA obtenidos exitosamente"
            );
        }

        /// <summary>
        /// Obtiene detalles completos de una ECA
        /// GET: api/Migraciones/DetalleECA/456
        /// </summary>
        [HttpGet]
        [Route("DetalleECA/{iCveECA}")]
        public async Task<IActionResult> DetalleECA(int iCveECA)
        {
            return await HandleAsync(
                async () => await _migracionesService.SP_PRONAT_DetalleECA(iCveECA),
                "Detalle de ECA obtenido exitosamente"
            );
        }

        // ========================================
        // BITÁCORA
        // ========================================

        /// <summary>
        /// Consulta bitácora de migraciones con filtros y paginación
        /// GET: api/Migraciones/ConsultarBitacora?iCveTecnico=123&cTipoMigracion=MIGRACION_ECA&iStartRow=0&iPageSize=50
        /// </summary>
        [HttpGet]
        [Route("ConsultarBitacora")]
        public async Task<IActionResult> ConsultarBitacora(
            [FromQuery] int? iCveTecnico,
            [FromQuery] string? cTipoMigracion,
            [FromQuery] string? dFechaInicio,
            [FromQuery] string? dFechaFin,
            [FromQuery] int iStartRow = 0,
            [FromQuery] int iPageSize = 50)
        {
            return await HandleAsync(
                async () => await _migracionesService.SP_PRONAT_ConsultarBitacoraMigraciones(
                    iCveTecnico,
                    cTipoMigracion,
                    dFechaInicio,
                    dFechaFin,
                    iStartRow,
                    iPageSize
                ),
                "Bitácora de migraciones obtenida exitosamente"
            );
        }

        // ========================================
        // CORRECCIONES RÁPIDAS
        // ========================================

        /// <summary>
        /// Corrige productor sin técnico asignándolo automáticamente (desde su ECA o manual)
        /// POST: api/Migraciones/CorregirProductorSinTecnico
        /// </summary>
        [HttpPost]
        [Route("CorregirProductorSinTecnico")]
        public async Task<IActionResult> CorregirProductorSinTecnico([FromBody] CorregirProductorSinTecnicoDTO request)
        {
            return await HandleAsync(
                async () => await _migracionesService.SP_PRONAT_CorregirProductorSinTecnico(request),
                "Migraciones/CorregirProductorSinTecnico"
            );
        }

        /// <summary>
        /// Corrige productor desvinculado asignándolo al técnico de su ECA
        /// POST: api/Migraciones/CorregirProductorDesvinculado
        /// </summary>
        [HttpPost]
        [Route("CorregirProductorDesvinculado")]
        public async Task<IActionResult> CorregirProductorDesvinculado([FromBody] CorregirProductorDesvinculadoDTO request)
        {
            return await HandleAsync(
                async () => await _migracionesService.SP_PRONAT_CorregirProductorDesvinculado(request),
                "Migraciones/CorregirProductorDesvinculado"
            );
        }

        /// <summary>
        /// Valida y da de baja una ECA (con opción de dar de baja o migrar productores)
        /// POST: api/Migraciones/ValidarYDarDeBajaECA
        /// </summary>
        [HttpPost]
        [Route("ValidarYDarDeBajaECA")]
        public async Task<IActionResult> ValidarYDarDeBajaECA([FromBody] ValidarYDarDeBajaECADTO request)
        {
            return await HandleAsync(
                async () => await _migracionesService.SP_PRONAT_ValidarYDarDeBajaECA(request),
                "Migraciones/ValidarYDarDeBajaECA"
            );
        }

        /// <summary>
        /// Valida productor antes de dar de baja (muestra relaciones activas)
        /// GET: api/Migraciones/ValidarBajaProductor/123
        /// </summary>
        [HttpGet]
        [Route("ValidarBajaProductor/{iCveProductor}")]
        public async Task<IActionResult> ValidarBajaProductor(int iCveProductor)
        {
            return await HandleAsync(
                async () => await _migracionesService.SP_PRONAT_ValidarBajaProductor(iCveProductor),
                "Migraciones/ValidarBajaProductor"
            );
        }

        /// <summary>
        /// Da de baja productor y limpia todas sus relaciones
        /// POST: api/Migraciones/DarDeBajaProductor
        /// </summary>
        [HttpPost]
        [Route("DarDeBajaProductor")]
        public async Task<IActionResult> DarDeBajaProductor([FromBody] DarDeBajaProductorDTO request)
        {
            return await HandleAsync(
                async () => await _migracionesService.SP_PRONAT_DarDeBajaProductor(request),
                "Migraciones/DarDeBajaProductor"
            );
        }
    }
}
