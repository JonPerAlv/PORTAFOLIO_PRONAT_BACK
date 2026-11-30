using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DTO
{
  public  class PRONAT_DASH_GetECAsInAreaDTO
    {
        
        public int? iCveECA { get; set; }
        public string? cCveECA_SADER { get; set; }
        public int? iCveEntidadFederativa { get; set; }
        
        
            public string? cDescEntidadFederativa { get; set; }
        public int? iCveMunicipio { get; set; }
        public string? cDescMunicipio { get; set; }


        public float? flatitud { get; set; }
        public float? flongitud { get; set; }
        public string? cNombreECA { get; set; }
        public int? iCveEstatusOperacion { get; set; }

        public int? iCveCategoriaCultivo { get; set; }
        public string? cDescCategoriaCultivo { get; set; }
        public int? iCveCultivoSistema { get; set; }
        public string? cDescCultivoSistema { get; set; }




    }
}
