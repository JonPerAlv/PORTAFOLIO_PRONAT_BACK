using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DTO
{
    public class PRONAT_TecnicosRegional_Entidad
    {        
        public int iCveTecnico { get; set; }
        public int Tecnicos { get; set; }
        public int Productores { get; set; }
        public string cDescRegion { get; set; } = string.Empty;
        public string cDescEntidadFederativa { get; set; } = string.Empty;


    }
}
