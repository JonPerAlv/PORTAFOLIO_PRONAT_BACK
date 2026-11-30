using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using PRONAT.Utility;

namespace PRONAT.DAL.Repositorios
{
    public class MIG_Repository : IMIG_Repository
    {
        private static string _connectionString => ConnectionUtils.GetConnStr();

        public Task<List<GeoEstadosDTO>?> PRONAT_LeerGeography(PRONAT_CatRegionEntidadDTO? item)
        {
            throw new NotImplementedException();
        }
    }
}