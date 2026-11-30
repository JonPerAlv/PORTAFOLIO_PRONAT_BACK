using System;

namespace PRONAT.DTO
{
    public class SP_PRONAT_ProductoresConVerificacion_DetalleDTO
    {
        public int? iCveTecnico { get; set; }
        public string? cNombreTecnico { get; set; }
        public string? cCURPTecnico { get; set; }

        public int? iCveProductor { get; set; }
        public string? cNombreProductor { get; set; }
        public string? cCURPProductor { get; set; }

        public string? cEstado { get; set; }
        public string? cMunicipio { get; set; }
        public string? cEstatusVerificacion { get; set; }
    }
}
