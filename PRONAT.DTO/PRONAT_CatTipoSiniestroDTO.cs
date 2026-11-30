using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DTO
{
    public class PRONAT_CatTipoSiniestroDTO
    {
        public int iIdTipoSiniestro { get; set; }
        public string cDescTipoSiniestro { get; set; } = string.Empty;
        public bool bActivo { get; set; }
    }
}
