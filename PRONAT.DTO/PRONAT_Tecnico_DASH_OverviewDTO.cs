using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DTO
{
    public class PRONAT_Tecnico_DASH_OverviewDTO
    {


        public int? iTotalProductores { get; set; }
        public int? iProductoresVerificados { get; set; }
        public int? iProductoresConAsignacion { get; set; }
        public DateTime? dFechaUltimaVerificacion { get; set; }
        public DateTime? dFechaUltimaAsignacion { get; set; }
        public double? fPorcentajeMetaAlcanzado { get; set; }
        public int? iMeta20Porciento { get; set; }




    }
}
