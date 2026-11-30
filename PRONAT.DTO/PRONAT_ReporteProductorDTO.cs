using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DTO
{
    public class PRONAT_ReporteProductorDTO
    {
        public int iCveProductor { get; set; }
        public string cDescEntidadFederativa { get; set; }
        public string cDescMunicipio { get; set; }
        public string cPrimerApellidoProductor { get; set; }
        public string cSegundoApellidoProductor { get; set; }
        public string cNombreProductor { get; set; }
        public string cSexoProductor { get; set; }
        public string cCURP { get; set; }
        public string cNombreTecnico { get; set; }
        public string cPrimerApellidoTecnico { get; set; }
        public string cSegundoApellidoTecnico { get; set; }
        public string cCveECA_SADER { get; set; }
        public string cNombreECA { get; set; }
        public float fSuperficie { get; set; }
        public float fLatitud { get; set; }
        public float fLongitud { get; set; }
        public string cDescCultivoSistema { get; set; }
        public string cDescTipoComercializacion { get; set; }
        public bool bCreditoCosechandoS { get; set; }
    }
}
