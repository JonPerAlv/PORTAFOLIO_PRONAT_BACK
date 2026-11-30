using Dapper;
using Microsoft.Data.SqlClient;
using PRONAT.DTO;
using PRONAT.DTO.Instrumentos;
using System.Data;

namespace PRONAT.DAL.Repositorios.Contrato
{
    public interface IECAS_Repository
    {
        Task<object?> PRONAT_ObteneDetallesECA(V_DatosECADTO item);
    }
}