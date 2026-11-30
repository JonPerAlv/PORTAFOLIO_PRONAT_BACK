using PRONAT.DTO;

namespace PRONAT.BLL.Servicios.Contrato
{
    /// <summary>
    /// Servicio para diagnóstico del sistema PRONAT
    /// Usa los 9 nuevos stored procedures optimizados (2025)
    /// </summary>
    public interface IDiagnosticoService
    {
        // ========================================
        // SP1: PRONAT_DIAGNOSTICO_General
        // ========================================
        /// <summary>
        /// Obtiene el diagnóstico general del sistema con métricas
        /// </summary>
        Task<DiagnosticoGeneralDTO?> ObtenerDiagnosticoGeneral();

        // ========================================
        // SP2-3: PRONAT_DIAGNOSTICO_Productores
        // ========================================
        /// <summary>
        /// Obtiene lista de todos los productores con problemas
        /// </summary>
        Task<List<DiagnosticoProductorDTO>> ObtenerDiagnosticoProductores();

        /// <summary>
        /// Obtiene lista paginada de productores con problemas
        /// </summary>
        Task<PaginacionResponseDTO<DiagnosticoProductorDTO>> ObtenerDiagnosticoProductoresPaginado(
            int pageNumber, int pageSize, string? sortBy, string? sortDirection, string? searchTerm, string? filtroProblemas);

        /// <summary>
        /// Obtiene detalle de un productor específico
        /// </summary>
        Task<DiagnosticoProductorDetalleDTO?> ObtenerDiagnosticoProductor(int iCveProductor);

        // ========================================
        // SP4-6: PRONAT_DIAGNOSTICO_Tecnicos
        // ========================================
        /// <summary>
        /// Obtiene lista de todos los técnicos con problemas
        /// </summary>
        Task<List<DiagnosticoTecnicoDTO>> ObtenerDiagnosticoTecnicos();

        /// <summary>
        /// Obtiene detalle de un técnico específico
        /// </summary>
        Task<DiagnosticoTecnicoDetalleDTO?> ObtenerDiagnosticoTecnico(int iCveTecnico);

        /// <summary>
        /// Obtiene productores con problemas de un técnico específico
        /// Devuelve columnas: NombreCompleto, cCURP, ECAProductor, ECAsTecnico, TipoProblema
        /// </summary>
        Task<List<ProductorTecnicoProblemaDTO>> ObtenerDiagnosticoTecnicoProductores(int iCveTecnico);

        // ========================================
        // SP7-9: PRONAT_DIAGNOSTICO_ECAs
        // ========================================
        /// <summary>
        /// Obtiene lista de todas las ECAs con problemas
        /// </summary>
        Task<List<DiagnosticoECADTO>> ObtenerDiagnosticoECAs();

        /// <summary>
        /// Obtiene lista paginada de ECAs con problemas
        /// </summary>
        Task<PaginacionResponseDTO<DiagnosticoECADTO>> ObtenerDiagnosticoECAsPaginado(
            int pageNumber, int pageSize, string? sortBy, string? sortDirection, string? searchTerm);

        /// <summary>
        /// Obtiene detalle de una ECA específica
        /// </summary>
        Task<DiagnosticoECADetalleDTO?> ObtenerDiagnosticoECA(int iCveECA);

        /// <summary>
        /// Obtiene productores con problemas de una ECA específica
        /// </summary>
        Task<List<DiagnosticoECAProductorDTO>> ObtenerDiagnosticoECAProductores(int iCveECA);
    }
}
