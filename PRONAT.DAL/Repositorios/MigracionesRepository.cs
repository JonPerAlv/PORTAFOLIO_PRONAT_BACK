using Dapper;
using Microsoft.Data.SqlClient;
using PRONAT.DAL.DBContext;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using PRONAT.Utility;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace PRONAT.DAL.Repositorios
{
    public class MigracionesRepository : IMigracionesRepository
    {
        public MigracionesRepository(admin_PRONATContext context)
        {
        }

        public async Task<List<DiagnosticoProductorRelacionDTO>> SP_PRONAT_DiagnosticoProductores_Paginado(DiagnosticoProductorRequestDTO request)
        {
            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                var result = await cn.QueryAsync<DiagnosticoProductorRelacionDTO>(
                    "dbo.SP_PRONAT_DiagnosticoProductores_Paginado",
                    new
                    {
                        request.iCveEntidadFederativa,
                        request.iTipoProblema,
                        request.cFiltroProductor,
                        request.cFiltroTecnico,
                        request.cFiltroECA,
                        request.iStartRow,
                        request.iPageSize,
                        request.cCampoOrden,
                        request.bOrdenAscendente
                    },
                    commandType: CommandType.StoredProcedure
                );

                return result.ToList();
            }
        }

        public async Task<DiagnosticoProductorKPIsDTO> SP_PRONAT_DiagnosticoProductores_KPIs(int? iCveEntidadFederativa)
        {
            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                var result = await cn.QueryFirstOrDefaultAsync<DiagnosticoProductorKPIsDTO>(
                    "dbo.SP_PRONAT_DiagnosticoProductores_KPIs",
                    new { iCveEntidadFederativa },
                    commandType: CommandType.StoredProcedure
                );

                return result ?? new DiagnosticoProductorKPIsDTO();
            }
        }

        public async Task<ValidacionBajaTecnicoDTO> SP_PRONAT_ValidarBajaTecnico(int iCveTecnico)
        {
            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                var result = await cn.QueryFirstOrDefaultAsync<ValidacionBajaTecnicoDTO>(
                    "dbo.SP_PRONAT_ValidarBajaTecnico",
                    new { iCveTecnico },
                    commandType: CommandType.StoredProcedure
                );

                return result ?? new ValidacionBajaTecnicoDTO();
            }
        }

        public async Task<ResultadoMigracionDTO> SP_PRONAT_DarDeBajaTecnico(DarDeBajaTecnicoDTO request)
        {
            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                var result = await cn.QueryFirstOrDefaultAsync<ResultadoMigracionDTO>(
                    "dbo.SP_PRONAT_DarDeBajaTecnico",
                    new
                    {
                        request.iCveTecnico,
                        request.iCveUsuarioActualiza,
                        request.cMotivoBaja
                    },
                    commandType: CommandType.StoredProcedure
                );

                return result ?? new ResultadoMigracionDTO { Exitoso = false, Mensaje = "Error desconocido" };
            }
        }

        public async Task<ResultadoMigracionDTO> SP_PRONAT_MigrarECA(MigrarECADTO request)
        {
            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                var result = await cn.QueryFirstOrDefaultAsync<ResultadoMigracionDTO>(
                    "dbo.SP_PRONAT_MigrarECA",
                    new
                    {
                        request.iCveECA,
                        request.iCveTecnicoOrigen,
                        request.iCveTecnicoDestino,
                        request.iCveUsuarioActualiza,
                        request.cComentario
                    },
                    commandType: CommandType.StoredProcedure
                );

                return result ?? new ResultadoMigracionDTO { Exitoso = false, Mensaje = "Error desconocido" };
            }
        }

        public async Task<ResultadoMigracionDTO> SP_PRONAT_MigrarProductor(MigrarProductorDTO request)
        {
            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                var result = await cn.QueryFirstOrDefaultAsync<ResultadoMigracionDTO>(
                    "dbo.SP_PRONAT_MigrarProductor",
                    new
                    {
                        request.iCveProductor,
                        request.iCveTecnicoOrigen,
                        request.iCveTecnicoDestino,
                        request.iCveECADestino,
                        request.iCveUsuarioActualiza,
                        request.cComentario
                    },
                    commandType: CommandType.StoredProcedure
                );

                return result ?? new ResultadoMigracionDTO { Exitoso = false, Mensaje = "Error desconocido" };
            }
        }

        public async Task<ResultadoMigracionDTO> SP_PRONAT_MigrarProductoresSinECA_Masivo(MigrarProductoresMasivoDTO request)
        {
            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                var result = await cn.QueryFirstOrDefaultAsync<ResultadoMigracionDTO>(
                    "dbo.SP_PRONAT_MigrarProductoresSinECA_Masivo",
                    new
                    {
                        request.iCveTecnico,
                        request.iCveECADestino,
                        request.iCveUsuarioActualiza,
                        request.cComentario
                    },
                    commandType: CommandType.StoredProcedure
                );

                return result ?? new ResultadoMigracionDTO { Exitoso = false, Mensaje = "Error desconocido" };
            }
        }

        public async Task<List<TecnicoActivoDTO>> SP_PRONAT_ListarTecnicosActivos(int? iCveEntidadFederativa, string? cFiltroNombre)
        {
            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                var result = await cn.QueryAsync<TecnicoActivoDTO>(
                    "dbo.SP_PRONAT_ListarTecnicosActivos",
                    new { iCveEntidadFederativa, cFiltroNombre },
                    commandType: CommandType.StoredProcedure
                );

                return result.ToList();
            }
        }

        public async Task<List<ECADelTecnicoDTO>> SP_PRONAT_ListarECAsDelTecnico(int iCveTecnico)
        {
            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                var result = await cn.QueryAsync<ECADelTecnicoDTO>(
                    "dbo.SP_PRONAT_ListarECAsDelTecnico",
                    new { iCveTecnico },
                    commandType: CommandType.StoredProcedure
                );

                return result.ToList();
            }
        }

        public async Task<List<ProductorSinECADTO>> SP_PRONAT_ProductoresSinECA_DelTecnico(int iCveTecnico, int iStartRow, int iPageSize)
        {
            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                var result = await cn.QueryAsync<ProductorSinECADTO>(
                    "dbo.SP_PRONAT_ProductoresSinECA_DelTecnico",
                    new { iCveTecnico, iStartRow, iPageSize },
                    commandType: CommandType.StoredProcedure
                );

                return result.ToList();
            }
        }

        public async Task<DetalleECADTO> SP_PRONAT_DetalleECA(int iCveECA)
        {
            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                var result = await cn.QueryFirstOrDefaultAsync<DetalleECADTO>(
                    "dbo.SP_PRONAT_DetalleECA",
                    new { iCveECA },
                    commandType: CommandType.StoredProcedure
                );

                return result ?? new DetalleECADTO();
            }
        }

        public async Task<List<BitacoraMigracionDTO>> SP_PRONAT_ConsultarBitacoraMigraciones(
            int? iCveTecnico,
            string? cTipoMigracion,
            string? dFechaInicio,
            string? dFechaFin,
            int iStartRow,
            int iPageSize)
        {
            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                var result = await cn.QueryAsync<BitacoraMigracionDTO>(
                    "dbo.SP_PRONAT_ConsultarBitacoraMigraciones",
                    new
                    {
                        iCveTecnico,
                        cTipoMigracion,
                        dFechaInicio,
                        dFechaFin,
                        iStartRow,
                        iPageSize
                    },
                    commandType: CommandType.StoredProcedure
                );

                return result.ToList();
            }
        }

        public async Task<ResultadoMigracionDTO> SP_PRONAT_CorregirProductorSinTecnico(CorregirProductorSinTecnicoDTO request)
        {
            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                var result = await cn.QueryFirstOrDefaultAsync<ResultadoMigracionDTO>(
                    "dbo.SP_PRONAT_CorregirProductorSinTecnico",
                    new
                    {
                        request.iCveProductor,
                        request.iCveTecnicoDestino,
                        request.iCveUsuarioActualiza,
                        request.cComentario
                    },
                    commandType: CommandType.StoredProcedure
                );

                return result ?? new ResultadoMigracionDTO { Exitoso = false, Mensaje = "Error desconocido" };
            }
        }

        public async Task<ResultadoMigracionDTO> SP_PRONAT_CorregirProductorDesvinculado(CorregirProductorDesvinculadoDTO request)
        {
            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                var result = await cn.QueryFirstOrDefaultAsync<ResultadoMigracionDTO>(
                    "dbo.SP_PRONAT_CorregirProductorDesvinculado",
                    new
                    {
                        request.iCveProductor,
                        request.iCveUsuarioActualiza,
                        request.cComentario
                    },
                    commandType: CommandType.StoredProcedure
                );

                return result ?? new ResultadoMigracionDTO { Exitoso = false, Mensaje = "Error desconocido" };
            }
        }

        public async Task<ResultadoBajaECADTO> SP_PRONAT_ValidarYDarDeBajaECA(ValidarYDarDeBajaECADTO request)
        {
            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                var result = await cn.QueryFirstOrDefaultAsync<ResultadoBajaECADTO>(
                    "dbo.SP_PRONAT_ValidarYDarDeBajaECA",
                    new
                    {
                        request.iCveECA,
                        request.cAccionProductores,
                        request.iCveTecnicoDestino,
                        request.iCveECADestino,
                        request.iCveUsuarioActualiza,
                        request.cMotivoBaja
                    },
                    commandType: CommandType.StoredProcedure
                );

                return result ?? new ResultadoBajaECADTO { Exitoso = false, Mensaje = "Error desconocido" };
            }
        }

        public async Task<ValidacionBajaProductorDTO> SP_PRONAT_ValidarBajaProductor(int iCveProductor)
        {
            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                var result = await cn.QueryFirstOrDefaultAsync<ValidacionBajaProductorDTO>(
                    "dbo.SP_PRONAT_ValidarBajaProductor",
                    new { iCveProductor },
                    commandType: CommandType.StoredProcedure
                );

                return result ?? new ValidacionBajaProductorDTO();
            }
        }

        public async Task<ResultadoMigracionDTO> SP_PRONAT_DarDeBajaProductor(DarDeBajaProductorDTO request)
        {
            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                var result = await cn.QueryFirstOrDefaultAsync<ResultadoMigracionDTO>(
                    "dbo.SP_PRONAT_DarDeBajaProductor",
                    new
                    {
                        request.iCveProductor,
                        request.iCveUsuarioActualiza,
                        request.cMotivoBaja
                    },
                    commandType: CommandType.StoredProcedure
                );

                return result ?? new ResultadoMigracionDTO { Exitoso = false, Mensaje = "Error desconocido" };
            }
        }
    }
}
