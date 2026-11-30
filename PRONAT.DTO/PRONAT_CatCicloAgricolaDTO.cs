using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DTO
{
    public class PRONAT_CatCicloAgricolaDTO
    {
        public int iIdCicloAgricola { get; set; }
        public string cDescCicloAgricola { get; set; } =string.Empty;
        public bool bActivo { get; set; }
    }
}
