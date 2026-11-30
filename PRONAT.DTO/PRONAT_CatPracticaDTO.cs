using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DTO
{
    public class PRONAT_CatPracticaDTO
    {
        public int iIdPractica { get; set; }
        public int iIdEtapa { get; set; }

        public string cDescPractica { get; set; } = null!;

        public bool bActivo { get; set; }
    }
}
