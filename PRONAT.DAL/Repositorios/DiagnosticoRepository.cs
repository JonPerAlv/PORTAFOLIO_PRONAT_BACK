using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using PRONAT.Utility;
using System.Data;

namespace PRONAT.DAL.Repositorios
{
    /// <summary>
    /// Repositorio para diagnóstico del sistema PRONAT
    /// Implementa los 9 nuevos stored procedures optimizados (2025)
    /// OPTIMIZADO PARA VELOCIDAD - Sin parámetros opcionales
    /// </summary>
    public class DiagnosticoRepository : IDiagnosticoRepository
    {
        private readonly string _connectionString;

        public DiagnosticoRepository(IConfiguration configuration)
        {
            _connectionString = ConnectionUtils.GetConnStr();
        }

        // ========================================
        // SP1: PRONAT_DIAGNOSTICO_General
        // ========================================
        public async Task<DiagnosticoGeneralDTO?> ObtenerDiagnosticoGeneral()
        {
            using (var connection = await ConnectionUtils.GetOpenConnection())
            {
                try
                {
                    var result = await connection.QueryFirstOrDefaultAsync<DiagnosticoGeneralDTO>(
                        "PRONAT_DIAGNOSTICO_General",
                        commandType: CommandType.StoredProcedure
                    );

                    return result;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error en ObtenerDiagnosticoGeneral: {ex.Message}");
                    throw;
                }
            }
        }

        // ========================================
        // SP2: PRONAT_DIAGNOSTICO_Productores
        // ========================================
        public async Task<List<DiagnosticoProductorDTO>> ObtenerDiagnosticoProductores()
        {
            var swTotal = System.Diagnostics.Stopwatch.StartNew();
            using (var connection = await ConnectionUtils.GetOpenConnection())
            {
                try
                {
                    var swQuery = System.Diagnostics.Stopwatch.StartNew();
                    var result = await connection.QueryAsync<DiagnosticoProductorDTO>(
                        "PRONAT_DIAGNOSTICO_Productores",
                        commandType: CommandType.StoredProcedure
                    );
                    swQuery.Stop();

                    var swMaterialize = System.Diagnostics.Stopwatch.StartNew();
                    var list = result.ToList();
                    swMaterialize.Stop();

                    swTotal.Stop();
                    Console.WriteLine($"[DiagnosticoRepository] QueryAsync elapsed ms: {swQuery.ElapsedMilliseconds}");
                    Console.WriteLine($"[DiagnosticoRepository] Materialize ToList elapsed ms: {swMaterialize.ElapsedMilliseconds}");
                    Console.WriteLine($"[DiagnosticoRepository] Total ObtenerDiagnosticoProductores ms: {swTotal.ElapsedMilliseconds}, rows: {list.Count}");

                    return list;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error en ObtenerDiagnosticoProductores: {ex.Message}");
                    throw;
                }
            }
        }

        // ========================================
        // SP2B: PRONAT_DIAGNOSTICO_Productores_Paginado
        // ========================================
        public async Task<PaginacionResponseDTO<DiagnosticoProductorDTO>> ObtenerDiagnosticoProductoresPaginado(
            int pageNumber, int pageSize, string? sortBy, string? sortDirection, string? searchTerm, string? filtroProblemas)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                try
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@PageNumber", pageNumber, DbType.Int32);
                    parameters.Add("@PageSize", pageSize, DbType.Int32);
                    parameters.Add("@SortBy", sortBy ?? "iCveProductor", DbType.String);
                    parameters.Add("@SortDirection", sortDirection ?? "ASC", DbType.String);
                    parameters.Add("@SearchTerm", searchTerm, DbType.String);
                    parameters.Add("@FiltroProblemas", filtroProblemas, DbType.String);

                    var result = await connection.QueryAsync<DiagnosticoProductorDTOPaginado>(
                        "PRONAT_DIAGNOSTICO_Productores_Paginado",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    var list = result.ToList();
                    var totalRecords = list.FirstOrDefault()?.TotalRecords ?? 0;
                    var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

                    return new PaginacionResponseDTO<DiagnosticoProductorDTO>
                    {
                        Data = list.Select(x => new DiagnosticoProductorDTO
                        {
                            iCveProductor = x.iCveProductor,
                            cNombreCompleto = x.cNombreCompleto,
                            cCURP = x.cCURP,
                            cDescEntidadFederativa = x.cDescEntidadFederativa,
                            cDescMunicipio = x.cDescMunicipio,
                            cDescEstatusOperacion = x.cDescEstatusOperacion,
                            TotalProblemas = x.totalProblemas,
                            Problemas = x.problemas
                        }).ToList(),
                        PageNumber = pageNumber,
                        PageSize = pageSize,
                        TotalRecords = totalRecords,
                        TotalPages = totalPages,
                        HasPreviousPage = pageNumber > 1,
                        HasNextPage = pageNumber < totalPages
                    };
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error en ObtenerDiagnosticoProductoresPaginado: {ex.Message}");
                    throw;
                }
            }
        }

        // ========================================
        // SP3: PRONAT_DIAGNOSTICO_Productores_CVE
        // ========================================
        public async Task<DiagnosticoProductorDetalleDTO?> ObtenerDiagnosticoProductor(int iCveProductor)
        {
            using (var connection = await ConnectionUtils.GetOpenConnection())
            {
                try
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@iCveProductor", iCveProductor, DbType.Int32);

                    var result = await connection.QueryFirstOrDefaultAsync<DiagnosticoProductorDetalleDTO>(
                        "PRONAT_DIAGNOSTICO_Productores_CVE",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return result;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error en ObtenerDiagnosticoProductor: {ex.Message}");
                    throw;
                }
            }
        }

        // ========================================
        // SP4: PRONAT_DIAGNOSTICO_Tecnicos
        // ========================================
        public async Task<List<DiagnosticoTecnicoDTO>> ObtenerDiagnosticoTecnicos()
        {
            using (var connection = await ConnectionUtils.GetOpenConnection())
            {
                try
                {
                    var result = await connection.QueryAsync<DiagnosticoTecnicoDTO>(
                        "PRONAT_DIAGNOSTICO_Tecnicos",
                        commandType: CommandType.StoredProcedure
                    );

                    return result.ToList();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error en ObtenerDiagnosticoTecnicos: {ex.Message}");
                    throw;
                }
            }
        }

        // ========================================
        // SP5: PRONAT_DIAGNOSTICO_Tecnicos_CVE
        // ========================================
        public async Task<DiagnosticoTecnicoDetalleDTO?> ObtenerDiagnosticoTecnico(int iCveTecnico)
        {
            using (var connection = await ConnectionUtils.GetOpenConnection())
            {
                try
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@iCveTecnico", iCveTecnico, DbType.Int32);

                    var result = await connection.QueryFirstOrDefaultAsync<DiagnosticoTecnicoDetalleDTO>(
                        "PRONAT_DIAGNOSTICO_Tecnicos_CVE",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return result;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error en ObtenerDiagnosticoTecnico: {ex.Message}");
                    throw;
                }
            }
        }

        // ========================================
        // SP6: PRONAT_DIAGNOSTICO_Tecnicos_Detalle
        // ========================================
        public async Task<List<ProductorTecnicoProblemaDTO>> ObtenerDiagnosticoTecnicoProductores(int iCveTecnico)
        {
            using (var connection = await ConnectionUtils.GetOpenConnection())
            {
                try
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@iCveTecnico", iCveTecnico, DbType.Int32);

                    var result = await connection.QueryAsync<ProductorTecnicoProblemaDTO>(
                        "PRONAT_DIAGNOSTICO_Tecnicos_Detalle",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return result.ToList();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error en ObtenerDiagnosticoTecnicoProductores: {ex.Message}");
                    throw;
                }
            }
        }

        // ========================================
        // SP7: PRONAT_DIAGNOSTICO_ECAs
        // ========================================
        public async Task<List<DiagnosticoECADTO>> ObtenerDiagnosticoECAs()
        {
            using (var connection = await ConnectionUtils.GetOpenConnection())
            {
                try
                {
                    var result = await connection.QueryAsync<DiagnosticoECADTO>(
                        "PRONAT_DIAGNOSTICO_ECAs",
                        commandType: CommandType.StoredProcedure
                    );

                    return result.ToList();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error en ObtenerDiagnosticoECAs: {ex.Message}");
                    throw;
                }
            }
        }

        // ========================================
        // SP7B: PRONAT_DIAGNOSTICO_ECAs_Paginado
        // ========================================
        public async Task<PaginacionResponseDTO<DiagnosticoECADTO>> ObtenerDiagnosticoECAsPaginado(
            int pageNumber, int pageSize, string? sortBy, string? sortDirection, string? searchTerm)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                try
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@PageNumber", pageNumber, DbType.Int32);
                    parameters.Add("@PageSize", pageSize, DbType.Int32);
                    parameters.Add("@SortBy", sortBy ?? "iCveECA", DbType.String);
                    parameters.Add("@SortDirection", sortDirection ?? "ASC", DbType.String);
                    parameters.Add("@SearchTerm", searchTerm, DbType.String);

                    var result = await connection.QueryAsync<DiagnosticoECADTOPaginado>(
                        "PRONAT_DIAGNOSTICO_ECAs_Paginado",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    var list = result.ToList();
                    var totalRecords = list.FirstOrDefault()?.TotalRecords ?? 0;
                    var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

                    return new PaginacionResponseDTO<DiagnosticoECADTO>
                    {
                        Data = list.Select(x => new DiagnosticoECADTO
                        {
                            iCveECA = x.iCveECA,
                            cCveECA_SADER = x.cCveECA_SADER,
                            cNombreECA = x.cNombreECA,
                            cDescEntidadFederativa = x.cDescEntidadFederativa,
                            cDescMunicipio = x.cDescMunicipio,
                            iNumeroTecnicos = x.iNumeroTecnicos,
                            iNumeroProductores = x.numeroProductores,
                            iProductoresSinTecnico = x.productoresConProblemas,
                            iProductoresTecnicoNoCoincide = x.totalProblemas - x.productoresConProblemas,
                            iTotalProblemas = x.totalProblemas,
                            Problemas = x.problemas
                        }).ToList(),
                        PageNumber = pageNumber,
                        PageSize = pageSize,
                        TotalRecords = totalRecords,
                        TotalPages = totalPages,
                        HasPreviousPage = pageNumber > 1,
                        HasNextPage = pageNumber < totalPages
                    };
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error en ObtenerDiagnosticoECAsPaginado: {ex.Message}");
                    throw;
                }
            }
        }

        // ========================================
        // SP8: PRONAT_DIAGNOSTICO_ECAs_CVE
        // ========================================
        public async Task<DiagnosticoECADetalleDTO?> ObtenerDiagnosticoECA(int iCveECA)
        {
            using (var connection = await ConnectionUtils.GetOpenConnection())
            {
                try
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@iCveECA", iCveECA, DbType.Int32);

                    var result = await connection.QueryFirstOrDefaultAsync<DiagnosticoECADetalleDTO>(
                        "PRONAT_DIAGNOSTICO_ECAs_CVE",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return result;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error en ObtenerDiagnosticoECA: {ex.Message}");
                    throw;
                }
            }
        }

        // ========================================
        // SP9: PRONAT_DIAGNOSTICO_ECAs_Detalle
        // ========================================
        public async Task<List<DiagnosticoECAProductorDTO>> ObtenerDiagnosticoECAProductores(int iCveECA)
        {
            using (var connection = await ConnectionUtils.GetOpenConnection())
            {
                try
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@iCveECA", iCveECA, DbType.Int32);

                    var result = await connection.QueryAsync<DiagnosticoECAProductorDTO>(
                        "PRONAT_DIAGNOSTICO_ECAs_Detalle",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return result.ToList();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error en ObtenerDiagnosticoECAProductores: {ex.Message}");
                    throw;
                }
            }
        }
    }
}