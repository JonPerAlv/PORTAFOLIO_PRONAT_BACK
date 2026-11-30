using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DTO
{
  public  class PRONAT_DASH_FiltrosDTO
    {
        public int iTipoConsulta { get; set; }
        public int iTipoObjeto { get; set; }
        public int? iCveRegion { get; set; }
        public int? iCveEntidadFederativa { get; set; }

        public int? iCveCultivoFiltro { get; set; }

        public int? iCveUsuario { get; set; }

    }
}
