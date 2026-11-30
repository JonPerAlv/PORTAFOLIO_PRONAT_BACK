using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DTO
{
    public class PRONAT_CatDestinoProduccionDTO
    {
        public int iIdDestinoProduccion { get; set; }
        public string cDescDestinoProduccion { get; set; } = string.Empty;
        public bool bActivo { get; set; }
    }
}
