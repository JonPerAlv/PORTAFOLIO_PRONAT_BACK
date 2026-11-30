using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PRONAT.BLL.Servicios
{
    /// <summary>
    /// Servicio de migraciones de técnicos, ECAs y productores
    /// Maneja la lógica de negocio para el sistema de relaciones
    /// </summary>
    public class MigracionesService : IMigracionesService
    {
        private readonly IMigracionesRepository _migracionesRepository;

        public MigracionesService(IMigracionesRepository migracionesRepository)
        {
            _migracionesRepository = migracionesRepository;
        }

        public async Task<List<DiagnosticoProductorRelacionDTO>> SP_PRONAT_DiagnosticoProductores_Paginado(DiagnosticoProductorRequestDTO request)
        {
            return await _migracionesRepository.SP_PRONAT_DiagnosticoProductores_Paginado(request);
        }

        public async Task<DiagnosticoProductorKPIsDTO> SP_PRONAT_DiagnosticoProductores_KPIs(int? iCveEntidadFederativa)
        {
            return await _migracionesRepository.SP_PRONAT_DiagnosticoProductores_KPIs(iCveEntidadFederativa);
        }

        public async Task<ValidacionBajaTecnicoDTO> SP_PRONAT_ValidarBajaTecnico(int iCveTecnico)
        {
            return await _migracionesRepository.SP_PRONAT_ValidarBajaTecnico(iCveTecnico);
        }

        public async Task<ResultadoMigracionDTO> SP_PRONAT_DarDeBajaTecnico(DarDeBajaTecnicoDTO request)
        {
            return await _migracionesRepository.SP_PRONAT_DarDeBajaTecnico(request);
        }

        public async Task<ResultadoMigracionDTO> SP_PRONAT_MigrarECA(MigrarECADTO request)
        {
            return await _migracionesRepository.SP_PRONAT_MigrarECA(request);
        }

        public async Task<ResultadoMigracionDTO> SP_PRONAT_MigrarProductor(MigrarProductorDTO request)
        {
            return await _migracionesRepository.SP_PRONAT_MigrarProductor(request);
        }

        public async Task<ResultadoMigracionDTO> SP_PRONAT_MigrarProductoresSinECA_Masivo(MigrarProductoresMasivoDTO request)
        {
            return await _migracionesRepository.SP_PRONAT_MigrarProductoresSinECA_Masivo(request);
        }

        public async Task<List<TecnicoActivoDTO>> SP_PRONAT_ListarTecnicosActivos(int? iCveEntidadFederativa, string? cFiltroNombre)
        {
            return await _migracionesRepository.SP_PRONAT_ListarTecnicosActivos(iCveEntidadFederativa, cFiltroNombre);
        }

        public async Task<List<ECADelTecnicoDTO>> SP_PRONAT_ListarECAsDelTecnico(int iCveTecnico)
        {
            return await _migracionesRepository.SP_PRONAT_ListarECAsDelTecnico(iCveTecnico);
        }

        public async Task<List<ProductorSinECADTO>> SP_PRONAT_ProductoresSinECA_DelTecnico(int iCveTecnico, int iStartRow, int iPageSize)
        {
            return await _migracionesRepository.SP_PRONAT_ProductoresSinECA_DelTecnico(iCveTecnico, iStartRow, iPageSize);
        }

        public async Task<DetalleECADTO> SP_PRONAT_DetalleECA(int iCveECA)
        {
            return await _migracionesRepository.SP_PRONAT_DetalleECA(iCveECA);
        }

        public async Task<List<BitacoraMigracionDTO>> SP_PRONAT_ConsultarBitacoraMigraciones(
            int? iCveTecnico,
            string? cTipoMigracion,
            string? dFechaInicio,
            string? dFechaFin,
            int iStartRow,
            int iPageSize)
        {
            return await _migracionesRepository.SP_PRONAT_ConsultarBitacoraMigraciones(
                iCveTecnico,
                cTipoMigracion,
                dFechaInicio,
                dFechaFin,
                iStartRow,
                iPageSize
            );
        }

        public async Task<ResultadoMigracionDTO> SP_PRONAT_CorregirProductorSinTecnico(CorregirProductorSinTecnicoDTO request)
        {
            return await _migracionesRepository.SP_PRONAT_CorregirProductorSinTecnico(request);
        }

        public async Task<ResultadoMigracionDTO> SP_PRONAT_CorregirProductorDesvinculado(CorregirProductorDesvinculadoDTO request)
        {
            return await _migracionesRepository.SP_PRONAT_CorregirProductorDesvinculado(request);
        }

        public async Task<ResultadoBajaECADTO> SP_PRONAT_ValidarYDarDeBajaECA(ValidarYDarDeBajaECADTO request)
        {
            return await _migracionesRepository.SP_PRONAT_ValidarYDarDeBajaECA(request);
        }

        public async Task<ValidacionBajaProductorDTO> SP_PRONAT_ValidarBajaProductor(int iCveProductor)
        {
            return await _migracionesRepository.SP_PRONAT_ValidarBajaProductor(iCveProductor);
        }

        public async Task<ResultadoMigracionDTO> SP_PRONAT_DarDeBajaProductor(DarDeBajaProductorDTO request)
        {
            return await _migracionesRepository.SP_PRONAT_DarDeBajaProductor(request);
        }
    }
}
