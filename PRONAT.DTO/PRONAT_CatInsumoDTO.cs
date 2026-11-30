using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DTO
{
    public class PRONAT_CatInsumoDTO
    {
        public int iIdInsumo { get; set; }

        public string cDescInsumo { get; set; } = null!;

        public bool bActivo { get; set; }
    }
}
