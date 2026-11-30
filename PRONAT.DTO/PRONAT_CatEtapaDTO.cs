using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DTO
{
    public class PRONAT_CatEtapaDTO
    {
        public int iIdEtapa { get; set; }

        public string cDescEtapa { get; set; } = null!;

        public bool bActivo { get; set; }
        public int iOrdenMostrar { get; set; }
    }
}
