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
    public class Productores_Repository : IProductores_Repository
    {

        private readonly IMapper _mapper;


        public Productores_Repository(admin_PRONATContext dbContext, IMapper mapper)

        {
            _mapper = mapper;
        }

        public async Task<bool> PRONAT_PRODUCTOR_CambioEstatus(V_DatosProductorDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@iCveProductor", item.iCveProductor);
                    parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion);
                    parameters.Add("@iCveEstatusOperacion", item.iCveEstatusOperacion);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_PRODUCTOR_CambioEstatus",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> PRONAT_QuitarAsignacionProductorInstrumento(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@iCveProductor", item.iCveProductor);
                    parameters.Add("@iCveTecnico", item.iCveTecnico);
                    parameters.Add("@iIdInstrumento", item.IdAsignacion);
                    parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion);
                    parameters.Add("@iCveRolUsuario", item.iCveRolUsuario);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_QuitarAsignacionProductorInstrumento",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> PRONAT_ReactivarAsignacionInstrumento(dynamic dto)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@iCveInstrumentoAsignacion", (long)dto.iCveInstrumentoAsignacion);
                    parameters.Add("@iCveUsuarioUltimaActualizacion", (int)dto.iCveUsuarioUltimaActualizacion);
                    parameters.Add("@iCveRolUsuario", (int)dto.iCveRolUsuario);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_ReactivarAsignacionInstrumento",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> PRONAT_EliminarFisicoAsignacionInstrumento(dynamic dto)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@iCveInstrumentoAsignacion", (long)dto.iCveInstrumentoAsignacion);
                    parameters.Add("@iCveUsuarioEjecuta", (int)dto.iCveUsuarioEjecuta);
                    parameters.Add("@iCveRolUsuario", (int)dto.iCveRolUsuario);

                    await connection.ExecuteAsync(
                        "dbo.PRONAT_EliminarFisicoAsignacionInstrumento",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}