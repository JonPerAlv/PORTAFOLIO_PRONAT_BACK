using PRONAT.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PRONAT.DAL.Repositorios.Contrato
{
    public interface IMigracionesRepository
    {
        // Diagnóstico
        Task<List<DiagnosticoProductorRelacionDTO>> SP_PRONAT_DiagnosticoProductores_Paginado(DiagnosticoProductorRequestDTO request);
        Task<DiagnosticoProductorKPIsDTO> SP_PRONAT_DiagnosticoProductores_KPIs(int? iCveEntidadFederativa);

        // Validación y baja de técnico
        Task<ValidacionBajaTecnicoDTO> SP_PRONAT_ValidarBajaTecnico(int iCveTecnico);
        Task<ResultadoMigracionDTO> SP_PRONAT_DarDeBajaTecnico(DarDeBajaTecnicoDTO request);

        // Migraciones
        Task<ResultadoMigracionDTO> SP_PRONAT_MigrarECA(MigrarECADTO request);
        Task<ResultadoMigracionDTO> SP_PRONAT_MigrarProductor(MigrarProductorDTO request);
        Task<ResultadoMigracionDTO> SP_PRONAT_MigrarProductoresSinECA_Masivo(MigrarProductoresMasivoDTO request);

        // Utilidades
        Task<List<TecnicoActivoDTO>> SP_PRONAT_ListarTecnicosActivos(int? iCveEntidadFederativa, string? cFiltroNombre);
        Task<List<ECADelTecnicoDTO>> SP_PRONAT_ListarECAsDelTecnico(int iCveTecnico);
        Task<List<ProductorSinECADTO>> SP_PRONAT_ProductoresSinECA_DelTecnico(int iCveTecnico, int iStartRow, int iPageSize);
        Task<DetalleECADTO> SP_PRONAT_DetalleECA(int iCveECA);

        // Bitácora
        Task<List<BitacoraMigracionDTO>> SP_PRONAT_ConsultarBitacoraMigraciones(
            int? iCveTecnico,
            string? cTipoMigracion,
            string? dFechaInicio,
            string? dFechaFin,
            int iStartRow,
            int iPageSize
        );

        // Correcciones rápidas
        Task<ResultadoMigracionDTO> SP_PRONAT_CorregirProductorSinTecnico(CorregirProductorSinTecnicoDTO request);
        Task<ResultadoMigracionDTO> SP_PRONAT_CorregirProductorDesvinculado(CorregirProductorDesvinculadoDTO request);
        Task<ResultadoBajaECADTO> SP_PRONAT_ValidarYDarDeBajaECA(ValidarYDarDeBajaECADTO request);
        Task<ValidacionBajaProductorDTO> SP_PRONAT_ValidarBajaProductor(int iCveProductor);
        Task<ResultadoMigracionDTO> SP_PRONAT_DarDeBajaProductor(DarDeBajaProductorDTO request);
    }
}
