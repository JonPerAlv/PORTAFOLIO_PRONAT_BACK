using System;

namespace PRONAT.DTO
{
    public class PRONAT_TecnicoEntidadMunicipioSecundarioDTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveTecnico { get; set; }
        public int? iCveEntidadFederativa { get; set; }
        public string? cDescEntidadFederativa { get; set; }
        public int? iCveMunicipio { get; set; }
        public string? cDescMunicipio { get; set; }
        public bool bActivo { get; set; }
        public int? iCveUsuarioRegistro { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public int? iCveUsuarioUltimaActualizacion { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }

        // iCveRegistro iCveTecnico iCveEntidadFederativa cDescEntidadFederativa 
        // iCveMunicipio cDescMunicipio bActivo 
        // iCveUsuarioRegistro dFechaRegistro iCveUsuarioUltimaActualizacion dFechaUltimaActualizacion
    }
}
