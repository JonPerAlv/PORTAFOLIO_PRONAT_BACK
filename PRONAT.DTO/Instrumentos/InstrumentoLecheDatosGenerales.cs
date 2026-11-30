using PRONAT.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DTO.Instrumentos
{
    public class InstrumentoLecheDatosGenerales
    {
        public DatosGenerales DatosInstrumento { get; set; } = new DatosGenerales();
        public PRONAT_InstrumentoLecheDTO InstrumentoLeche { get; set; } = new PRONAT_InstrumentoLecheDTO();
    }
}
