using Dapper;
using Microsoft.Data.SqlClient;
using PRONAT.DTO;
using PRONAT.DTO.Instrumentos;
using System.Data;

namespace PRONAT.DAL.Repositorios.Contrato
{
    public interface IProductores_Repository
    {
        Task<bool> PRONAT_PRODUCTOR_CambioEstatus(V_DatosProductorDTO item);
        
        // Métodos para gestión de asignaciones
        Task<bool> PRONAT_QuitarAsignacionProductorInstrumento(PRONAT_LeerProductoresXTecnicoXAsignacionDTO item);
        Task<bool> PRONAT_ReactivarAsignacionInstrumento(dynamic dto);
        Task<bool> PRONAT_EliminarFisicoAsignacionInstrumento(dynamic dto);
    }
}