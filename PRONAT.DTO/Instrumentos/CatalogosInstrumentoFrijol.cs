using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DTO.Instrumentos
{
    public class CatalogosInstrumentoFrijol
    {
        public List<PRONAT_CatArregloSiembraDTO> ArregloSiembra { get; set; }
        public List<PRONAT_CatCategoriaSemillaDTO> CategoriaSemilla { get; set; }
        public List<PRONAT_CatColorSemillaFrijolDTO> ColorSemilla { get; set; }        
        public List<PRONAT_CatColorVariedadSemillaDTO> ColorVariedadSemilla { get; set; }
        public List<PRONAT_CatEspecieDTO> Especies { get; set; }
        public List<PRONAT_CatEtapaFrijolDTO> Etapas { get; set; }
        public List<PRONAT_CatHabitoCrecimientoDTO> HabitoCrecimiento { get; set; }
        public List<PRONAT_CatManejoDTO> Manejos { get; set; }
        public List<PRONAT_CatInsumoFrijolDTO> Insumos { get; set; }
        public List<PRONAT_CatPracticaFrijolDTO> Practicas { get; set; }
        public List<PRONAT_CatRegimenHidricoFrijolDTO> RegimenHidrico { get; set; }
        public List<PRONAT_CatCicloAgricolaDTO> CicloAgricola { get; set; }
        public List<PRONAT_CatTexturaDTO> Texturas { get; set; }
        public List<PRONAT_CatPorcentajeSiniestroDTO> PorcentajeSiniestro { get; set; }
        public List<PRONAT_CatTipoSiniestroDTO> TipoSiniestro { get; set; }
        public List<PRONAT_CatMesesDTO> Meses { get; set; }
        public List<PRONAT_LaboresFrijolDTO> Labores { get; set; }
    }
}
