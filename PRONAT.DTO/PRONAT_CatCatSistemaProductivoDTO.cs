using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DTO
{
    public class PRONAT_CatCatSistemaProductivoDTO
    {
        public int? iIdSistProd { get; set; }

        public string? cDescSistProd { get; set; } = null!;

        public bool? bActivo { get; set; }
    }
}
