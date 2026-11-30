using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;

namespace PRONAT.BLL.Servicios
{
    /// <summary>
    /// Servicio optimizado para diagnóstico del sistema PRONAT
    /// Implementa los 9 nuevos stored procedures (2025)
    /// OPTIMIZADO PARA VELOCIDAD - Sin lógica de negocio compleja
    /// </summary>
    public class DiagnosticoServiceOptimizado : IDiagnosticoService
    {
        private readonly IDiagnosticoRepository _diagnosticoRepository;

        public DiagnosticoServiceOptimizado(IDiagnosticoRepository diagnosticoRepository)
        {
            _diagnosticoRepository = diagnosticoRepository;
        }

        // ========================================
        // SP1: PRONAT_DIAGNOSTICO_General
        // ========================================
        public async Task<DiagnosticoGeneralDTO?> ObtenerDiagnosticoGeneral()
        {
            return await _diagnosticoRepository.ObtenerDiagnosticoGeneral();
        }

        // ========================================
        // SP2-3: PRONAT_DIAGNOSTICO_Productores
        // ========================================
        public async Task<List<DiagnosticoProductorDTO>> ObtenerDiagnosticoProductores()
        {
            return await _diagnosticoRepository.ObtenerDiagnosticoProductores();
        }

    public async Task<PaginacionResponseDTO<DiagnosticoProductorDTO>> ObtenerDiagnosticoProductoresPaginado(
        int pageNumber, int pageSize, string? sortBy, string? sortDirection, string? searchTerm, string? filtroProblemas)
    {
        return await _diagnosticoRepository.ObtenerDiagnosticoProductoresPaginado(
            pageNumber, pageSize, sortBy, sortDirection, searchTerm, filtroProblemas);
    }

    public async Task<DiagnosticoProductorDetalleDTO?> ObtenerDiagnosticoProductor(int iCveProductor)
    {
        return await _diagnosticoRepository.ObtenerDiagnosticoProductor(iCveProductor);
    }

        // ========================================
        // SP4-6: PRONAT_DIAGNOSTICO_Tecnicos
        // ========================================
        public async Task<List<DiagnosticoTecnicoDTO>> ObtenerDiagnosticoTecnicos()
        {
            return await _diagnosticoRepository.ObtenerDiagnosticoTecnicos();
        }

        public async Task<DiagnosticoTecnicoDetalleDTO?> ObtenerDiagnosticoTecnico(int iCveTecnico)
        {
            return await _diagnosticoRepository.ObtenerDiagnosticoTecnico(iCveTecnico);
        }

        public async Task<List<ProductorTecnicoProblemaDTO>> ObtenerDiagnosticoTecnicoProductores(int iCveTecnico)
        {
            return await _diagnosticoRepository.ObtenerDiagnosticoTecnicoProductores(iCveTecnico);
        }

        // ========================================
        // SP7-9: PRONAT_DIAGNOSTICO_ECAs
        // ========================================
        public async Task<List<DiagnosticoECADTO>> ObtenerDiagnosticoECAs()
        {
            return await _diagnosticoRepository.ObtenerDiagnosticoECAs();
        }

        public async Task<PaginacionResponseDTO<DiagnosticoECADTO>> ObtenerDiagnosticoECAsPaginado(
            int pageNumber, int pageSize, string? sortBy, string? sortDirection, string? searchTerm)
        {
            return await _diagnosticoRepository.ObtenerDiagnosticoECAsPaginado(
                pageNumber, pageSize, sortBy, sortDirection, searchTerm);
        }

        public async Task<DiagnosticoECADetalleDTO?> ObtenerDiagnosticoECA(int iCveECA)
        {
            return await _diagnosticoRepository.ObtenerDiagnosticoECA(iCveECA);
        }

        public async Task<List<DiagnosticoECAProductorDTO>> ObtenerDiagnosticoECAProductores(int iCveECA)
        {
            return await _diagnosticoRepository.ObtenerDiagnosticoECAProductores(iCveECA);
        }
    }
}
