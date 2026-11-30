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
    public class ECAS_Repository : IECAS_Repository
    {

        private readonly IMapper _mapper;


        public ECAS_Repository(admin_PRONATContext dbContext, IMapper mapper)

        {
            _mapper = mapper;
        }

        public async Task<object?> PRONAT_ObteneDetallesECA(V_DatosECADTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@iCveECA", item.iCveECA);
                   
                  var respuesta=  await connection.QueryAsync(
                        "dbo.PRONAT_ObteneDetallesECA",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return respuesta.FirstOrDefault();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}