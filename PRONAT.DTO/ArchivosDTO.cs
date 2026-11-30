using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;


namespace PRONAT.DTO
{
  public  class ArchivosDTO
    {
        public IFormFile file { get; set; }

        public int? iTipoArchivo { get; set; }

        public string? cCURP { get; set; }
        

    }
}
