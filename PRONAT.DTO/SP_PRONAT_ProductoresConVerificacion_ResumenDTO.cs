using System;

namespace PRONAT.DTO
{
    public class SP_PRONAT_ProductoresConVerificacion_ResumenDTO
    {
        public int? iTotalTecnicos { get; set; }
        public int? iTotalProductores { get; set; }
        public int? iProductoresVerificados { get; set; }
        public int? iProductoresNoVerificados { get; set; }
    }
}
