using PRONAT.DTO;

namespace PRONAT.DAL.Repositorios.Contrato
{
    /// <summary>
    /// Repositorio para diagnóstico del sistema PRONAT
    /// Usa los 9 nuevos stored procedures optimizados (2025)
    /// </summary>
    public interface IDiagnosticoRepository
    {
        // ========================================
        // SP1: PRONAT_DIAGNOSTICO_General
        // ========================================
        /// <summary>
        /// Ejecuta PRONAT_DIAGNOSTICO_General
        /// Retorna métricas generales del sistema
        /// </summary>
        Task<DiagnosticoGeneralDTO?> ObtenerDiagnosticoGeneral();

        // ========================================
        // SP2-3: PRONAT_DIAGNOSTICO_Productores
        // ========================================
        /// <summary>
        /// Ejecuta PRONAT_DIAGNOSTICO_Productores
        /// Retorna lista de todos los productores con problemas
        /// </summary>
        Task<List<DiagnosticoProductorDTO>> ObtenerDiagnosticoProductores();

        /// <summary>
        /// Ejecuta PRONAT_DIAGNOSTICO_Productores_Paginado
        /// Retorna lista paginada de productores con problemas
        /// </summary>
        Task<PaginacionResponseDTO<DiagnosticoProductorDTO>> ObtenerDiagnosticoProductoresPaginado(
            int pageNumber, int pageSize, string? sortBy, string? sortDirection, string? searchTerm, string? filtroProblemas);

        /// <summary>
        /// Ejecuta PRONAT_DIAGNOSTICO_Productores_CVE
        /// Retorna detalle de un productor específico
        /// </summary>
        Task<DiagnosticoProductorDetalleDTO?> ObtenerDiagnosticoProductor(int iCveProductor);

        // ========================================
        // SP4-6: PRONAT_DIAGNOSTICO_Tecnicos
        // ========================================
        /// <summary>
        /// Ejecuta PRONAT_DIAGNOSTICO_Tecnicos
        /// Retorna lista de todos los técnicos con problemas
        /// </summary>
        Task<List<DiagnosticoTecnicoDTO>> ObtenerDiagnosticoTecnicos();

        /// <summary>
        /// Ejecuta PRONAT_DIAGNOSTICO_Tecnicos_CVE
        /// Retorna detalle de un técnico específico
        /// </summary>
        Task<DiagnosticoTecnicoDetalleDTO?> ObtenerDiagnosticoTecnico(int iCveTecnico);

        /// <summary>
        /// Ejecuta PRONAT_DIAGNOSTICO_Tecnicos_Detalle
        /// Retorna productores con problemas de un técnico específico
        /// Devuelve columnas: NombreCompleto, cCURP, ECAProductor, ECAsTecnico, TipoProblema
        /// </summary>
        Task<List<ProductorTecnicoProblemaDTO>> ObtenerDiagnosticoTecnicoProductores(int iCveTecnico);

        // ========================================
        // SP7-9: PRONAT_DIAGNOSTICO_ECAs
        // ========================================
        /// <summary>
        /// Ejecuta PRONAT_DIAGNOSTICO_ECAs
        /// Retorna lista de todas las ECAs con problemas
        /// </summary>
        Task<List<DiagnosticoECADTO>> ObtenerDiagnosticoECAs();

        /// <summary>
        /// Ejecuta PRONAT_DIAGNOSTICO_ECAs_Paginado
        /// Retorna lista paginada de ECAs con problemas
        /// </summary>
        Task<PaginacionResponseDTO<DiagnosticoECADTO>> ObtenerDiagnosticoECAsPaginado(
            int pageNumber, int pageSize, string? sortBy, string? sortDirection, string? searchTerm);

        /// <summary>
        /// Ejecuta PRONAT_DIAGNOSTICO_ECAs_CVE
        /// Retorna detalle de una ECA específica
        /// </summary>
        Task<DiagnosticoECADetalleDTO?> ObtenerDiagnosticoECA(int iCveECA);

        /// <summary>
        /// Ejecuta PRONAT_DIAGNOSTICO_ECAs_Detalle
        /// Retorna productores con problemas de una ECA específica
        /// </summary>
        Task<List<DiagnosticoECAProductorDTO>> ObtenerDiagnosticoECAProductores(int iCveECA);
    }
}
