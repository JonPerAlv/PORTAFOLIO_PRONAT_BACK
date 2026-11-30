using System;

namespace PRONAT.DTO
{
    public class SP_PRONAT_ProductoresConAsignacion_ResumenDTO
    {
        public int? iTotalTecnicos { get; set; }
        public int? iTotalProductores { get; set; }
        public int? iProductoresAsignados { get; set; }
        public int? iProductoresNoAsignados { get; set; }
        public int? iTotalInstrumentos { get; set; }
    }
}
