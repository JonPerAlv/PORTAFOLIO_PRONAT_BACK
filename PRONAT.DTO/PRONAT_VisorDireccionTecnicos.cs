using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DTO
{
    public class PRONAT_VisorDireccionTecnicos
    {
        public int TecnicosNacional { get; set; }
        public List<PRONAT_TecnicosRegional_Entidad> TecnicosRegion { get; set; }
        public List<PRONAT_TecnicosRegional_Entidad> TecnicosEntidad { get; set; }
    }
}
