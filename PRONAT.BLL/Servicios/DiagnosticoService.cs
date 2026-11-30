using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DAL.DBContext;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using PRONAT.Model;

namespace PRONAT.BLL.Servicios
{
    /// <summary>
    /// Servicio de diagnóstico - Ahora delega al repositorio optimizado
    /// Mantiene compatibilidad con implementaciones existentes
    /// </summary>
    public class DiagnosticoService : IDiagnosticoService
    {
        private readonly IDiagnosticoRepository _diagnosticoRepository;

        public DiagnosticoService(IDiagnosticoRepository diagnosticoRepository)
        {
            _diagnosticoRepository = diagnosticoRepository;
        }

        public async Task<DiagnosticoGeneralDTO?> ObtenerDiagnosticoGeneral()
        {
            return await _diagnosticoRepository.ObtenerDiagnosticoGeneral();
        }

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
