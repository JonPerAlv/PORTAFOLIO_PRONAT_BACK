using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DTO
{
    public class PRONAT_CatTipoManejoDTO
    {
        public int iIdTipoManejo { get; set; }

        public string cDescTipoManejo { get; set; } = null!;

        public bool bActivo { get; set; }
    }
}
