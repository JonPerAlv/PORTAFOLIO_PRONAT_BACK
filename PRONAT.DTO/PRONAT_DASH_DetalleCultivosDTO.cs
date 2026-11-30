using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DTO
{
  public  class PRONAT_DASH_DetalleCultivosDTO
    {
        public int? iCveCategoriaCultivo { get; set; }
        public string? cDescCategoriaCultivo { get; set; }
        public int? iCveCultivoSistema { get; set; }
        public string? cDescCultivoSistema { get; set; }
        public int? iTotal { get; set; }

    }
}
