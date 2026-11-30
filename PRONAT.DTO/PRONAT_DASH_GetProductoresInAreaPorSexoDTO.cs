using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DTO
{
  public  class PRONAT_DASH_GetProductoresInAreaPorSexoDTO
    {
        public int? iCveProductor { get; set; }
        public string? cCURP { get; set; }
        public string? cPrimerApellido { get; set; }
        public string? cSegundoApellido { get; set; }
        public string? cNombre { get; set; }



        public float? flatitud { get; set; }
        public float? flongitud { get; set; }
        public int? iCveEstatusOperacion { get; set; }
        public int? iCveEstatusPredio { get; set; }
        public string? cSexo { get; set; }

        public int? iCveEntidadFederativa { get; set; }


        public string? cDescEntidadFederativa { get; set; }
        public int? iCveMunicipio { get; set; }
        public string? cDescMunicipio { get; set; }

        public int? iCveCategoriaCultivo { get; set; }
        public string? cDescCategoriaCultivo { get; set; }

        public int? iCveCultivoSistema { get; set; }
        public string? cDescCultivoSistema { get; set; }

    }
}
