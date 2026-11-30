using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DTO.Instrumentos
{
    public class DatosGenerales
    {
        public string cTecnico { get; set; } = string.Empty;
        public string cCURPTecnico { get; set; } = string.Empty;
        public string cProductor { get; set; } = string.Empty;
        public string cCURPProductor { get; set; } = string.Empty;
        public string cRegion { get; set; } = string.Empty;
        public string cEstado { get; set; } = string.Empty;
        public string cMunicipio { get; set; } = string.Empty;
        public string cLocalidad { get; set; } = string.Empty;
        public string cEca { get; set; } = string.Empty;
        public string cBeneficiario { get; set; } = string.Empty;
        public string cUbicacion { get; set; } = string.Empty;
        public string dFecha { get; set; } = string.Empty;
        public string cClima { get; set; } = string.Empty;
        public string fSuperficie { get; set; } = string.Empty;
        public string cSistemaProductivo { get; set; } = string.Empty;
        public string cRegimenHidrico { get; set; } = string.Empty;
        public string cCicloAgricola { get; set; } = string.Empty;
        public string cRegimenPropiedad { get; set; } = string.Empty;
        public string cRegimenAgrario { get; set; } = string.Empty;
        public int iCveEntidadFederativa { get; set; }
        public int? iCveCatEstatusAsignacion { get; set; }

    }
}
