using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DTO
{
    public  class PRONAT_Tecnico_DASH_AsignacionDTO
    {
        public int? iCveTecnico { get; set; }
        public int? iCveCicloAsignacion { get; set; }
        
        public int? iTotalProductores { get; set; }
        public int? iTotalAsignados { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }
}
