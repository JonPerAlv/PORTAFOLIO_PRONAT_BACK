using AutoMapper;
using Dapper;
using Microsoft.Data.SqlClient;
using PRONAT.DAL.DBContext;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using PRONAT.DTO.Instrumentos;
using PRONAT.Utility;
using System.Data;

namespace PRONAT.DAL.Repositorios
{
    public class DASH_Repository : IDASH_Repository
    {

        private readonly IMapper _mapper;


        public DASH_Repository(admin_PRONATContext dbContext, IMapper mapper)

        {
            _mapper = mapper;
        }


        public async Task<PRONAT_DASH_TotalesDTO> PRONAT_DASH_ObtenTotales(PRONAT_DASH_FiltrosDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@iTipoConsulta", item.iTipoConsulta);
                    parameters.Add("@iTipoObjeto", item.iTipoObjeto);

                    if (item.iCveRegion.HasValue && item.iCveRegion.Value != 0)
                    {
                        parameters.Add("@iCveRegion", item.iCveRegion.Value);
                    }

                    if (item.iCveEntidadFederativa.HasValue && item.iCveEntidadFederativa.Value != 0)
                    {
                        parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa.Value);
                    }

                    if (item.iCveCultivoFiltro.HasValue && item.iCveCultivoFiltro.Value != 0)
                    {
                        parameters.Add("@iCveCultivoFiltro", item.iCveCultivoFiltro.Value);
                    }

                    // For single result
                    return await connection.QueryFirstOrDefaultAsync<PRONAT_DASH_TotalesDTO>(
                        "dbo.PRONAT_DASH_ObtenTotales",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );
                }
            }
            catch (Exception ex)
            {
                // Log error here if needed
                throw;
            }
        }

        public async Task<List<PRONAT_DASH_DetalleCultivosDTO>> PRONAT_DASH_DetalleCultivos(PRONAT_DASH_FiltrosDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@iTipoConsulta", item.iTipoConsulta);
                    parameters.Add("@iTipoObjeto", item.iTipoObjeto);

                    if (item.iCveRegion.HasValue && item.iCveRegion.Value != 0)
                    {
                        parameters.Add("@iCveRegion", item.iCveRegion.Value);
                    }

                    if (item.iCveEntidadFederativa.HasValue && item.iCveEntidadFederativa.Value != 0)
                    {
                        parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa.Value);
                    }

                    if (item.iCveCultivoFiltro.HasValue && item.iCveCultivoFiltro.Value != 0)
                    {
                        parameters.Add("@iCveCultivoFiltro", item.iCveCultivoFiltro.Value);
                    }

                    // For list results
                    var result = await connection.QueryAsync<PRONAT_DASH_DetalleCultivosDTO>(
                        "dbo.PRONAT_DASH_DetalleCultivos", // Should be different from the first SP
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return result.ToList();
                }
            }
            catch (Exception ex)
            {
                // Puedes loguearla aquí si quieres
                throw new Exception($"Error al consultar detalle de cultivos: {ex.Message}", ex);
            }
        }

        public async Task<List<PRONAT_DASH_GetProductoresInAreaPorSexoDTO>?> PRONAT_GetProductoresInAreaPorSexo(PRONAT_DASH_FiltroCuadranteDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@LatMin", item.LatMin);
                    parameters.Add("@LatMax", item.LatMax);
                    parameters.Add("@LonMin", item.LonMin);
                    parameters.Add("@LonMax", item.LonMax);
                    parameters.Add("@iCveUsuario", item.iCveUsuario);



                    var result = await connection.QueryAsync<PRONAT_DASH_GetProductoresInAreaPorSexoDTO>(
                       "dbo.PRONAT_DASHGetProductoresInAreaPorSexo", // mismo SP que funciona
                       parameters,
                       commandType: CommandType.StoredProcedure
                   );

                    return result.ToList();
                }
            }
            catch (Exception ex)
            {
                // Puedes loguearla aquí si quieres
                throw new Exception($"Error al consultar detalle de cultivos: {ex.Message}", ex);
            }
        }

        public async Task<List<PRONAT_DASH_GetECAsInAreaDTO>?> PRONAT_DASH_GetECAsInArea(PRONAT_DASH_FiltroCuadranteDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@LatMin", item.LatMin);
                    parameters.Add("@LatMax", item.LatMax);
                    parameters.Add("@LonMin", item.LonMin);
                    parameters.Add("@LonMax", item.LonMax);
                    parameters.Add("@iCveUsuario", item.iCveUsuario);



                    // For list results
                    var result = await connection.QueryAsync<PRONAT_DASH_GetECAsInAreaDTO>(
                        "dbo.PRONAT_DASHGetECAsInArea", // Should be different from the first SP
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return result.ToList();
                }
            }
            catch (Exception ex)
            {
                // Puedes loguearla aquí si quieres
                throw new Exception($"Error al consultar detalle de cultivos: {ex.Message}", ex);
            }
        }

        public async Task<object?> PRONAT_ObtenerTopCultivosPorEntidadActivos(PRONAT_DASH_FiltrosDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);
                    parameters.Add("@iCveUsuario", item.iCveUsuario);



                    // For list results
                    var result = await connection.QueryAsync<object>(
                        "dbo.PRONAT_ObtenerTopCultivosPorEntidadActivos", // Should be different from the first SP
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return result.ToList();
                }
            }
            catch (Exception ex)
            {
                // Puedes loguearla aquí si quieres
                throw new Exception($"Error al consultar detalle de cultivos: {ex.Message}", ex);
            }
        }

        public async Task<object?> PRONAT_ObtenerConteosPorEntidadActivos(PRONAT_DASH_FiltrosDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);
                    parameters.Add("@iCveUsuario", item.iCveUsuario);



                    // For list results
                    var result = await connection.QueryAsync<object>(
                        "dbo.PRONAT_ObtenerConteosPorEntidadActivos", // Should be different from the first SP
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return result.ToList();
                }
            }
            catch (Exception ex)
            {
                // Puedes loguearla aquí si quieres
                throw new Exception($"Error al consultar detalle de cultivos: {ex.Message}", ex);
            }
        }

        public async Task<object?> PRONAT_ObtenerConteosEntidadCultivoActivos()
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();
                    // For list results
                    var result = await connection.QueryAsync<object>(
                        "dbo.PRONAT_ObtenerConteosEntidadCultivoActivos", // Should be different from the first SP
                        commandType: CommandType.StoredProcedure
                    );
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {
                // Puedes loguearla aquí si quieres
                throw new Exception($"Error al consultar detalle de cultivos: {ex.Message}", ex);
            }
        }

        public async Task<object?> PRONAT_ObteneProductoresActivos(PRONAT_DASH_FiltrosDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);
                    parameters.Add("@iCveCultivoFiltro", item.iCveCultivoFiltro);



                    // For list results
                    var result = await connection.QueryAsync<object>(
                        "dbo.PRONAT_ObteneProductoresActivos", // Should be different from the first SP
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return result.ToList();
                }
            }
            catch (Exception ex)
            {
                // Puedes loguearla aquí si quieres
                throw new Exception($"Error al consultar detalle de PRONAT_ObteneProductoresActivos: {ex.Message}", ex);
            }
        }

        public async Task<object?> PRONAT_ObteneECASActivos(PRONAT_DASH_FiltrosDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);
                    parameters.Add("@iCveCultivoFiltro", item.iCveCultivoFiltro);




                    // For list results
                    var result = await connection.QueryAsync<object>(
                        "dbo.PRONAT_ObteneECASActivos", // Should be different from the first SP
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return result.ToList();
                }
            }
            catch (Exception ex)
            {
                // Puedes loguearla aquí si quieres
                throw new Exception($"Error al consultar detalle de PRONAT_ObteneECASActivos: {ex.Message}", ex);
            }
        }

        public async Task<object?> PRONAT_ObteneTecnicosActivos(PRONAT_DASH_FiltrosDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@iCveEntidadFederativa", item.iCveEntidadFederativa);
                    parameters.Add("@iCveCultivoFiltro", item.iCveCultivoFiltro);




                    // For list results
                    var result = await connection.QueryAsync<object>(
                        "dbo.PRONAT_ObteneTecnicosActivos", // Should be different from the first SP
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return result.ToList();
                }
            }
            catch (Exception ex)
            {
                // Puedes loguearla aquí si quieres
                throw new Exception($"Error al consultar detalle de PRONAT_ObteneTecnicosActivos: {ex.Message}", ex);
            }
        }
    }
}