using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DTO.Instrumentos
{
    public class InstrumentoFrijolDatosGenerales
    {
        public DatosGenerales DatosInstrumento { get; set; } = new DatosGenerales();
        public PRONAT_InstrumentoFrijolDTO InstrumentoFrijol { get; set; } = new PRONAT_InstrumentoFrijolDTO();
    }
}
