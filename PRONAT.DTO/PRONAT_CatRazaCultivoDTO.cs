using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DTO
{
    public class PRONAT_CatRazaCultivoDTO
    {
        public int iIdRazaCultivo { get; set; }
        public string cDescRazaCultivo { get; set; } = null!;
        public bool bActivo { get; set; }
    }
}
