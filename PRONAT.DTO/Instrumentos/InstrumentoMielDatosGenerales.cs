using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DTO.Instrumentos
{
    public class InstrumentoMielDatosGenerales
    {
        public DatosGenerales DatosInstrumento { get; set; } = new DatosGenerales();
        public PRONAT_InstrumentoMielDTO InstrumentoMiel { get; set; } = new PRONAT_InstrumentoMielDTO();
        public PRONAT_InstrumentoMiel_ApisDTO InstrumentoMielApi { get; set; } = new PRONAT_InstrumentoMiel_ApisDTO();
        public PRONAT_InstrumentoMiel_MeliponinaDTO InstrumentoMielMeliponina { get; set; } = new PRONAT_InstrumentoMiel_MeliponinaDTO();
    }
}
