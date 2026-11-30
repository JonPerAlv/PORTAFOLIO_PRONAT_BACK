using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DTO.Instrumentos
{
    public class CatalogosInstrumentoMiel
    {
        public List<PRONAT_INST_MIEL_CatEspeciesMeliponinosDTO> EspeciesMeliponinos { get; set; }
        public List<PRONAT_INST_MIEL_CatIncrementoColoniaDTO> IncrementoColonia { get; set; }
        public List<PRONAT_INST_MIEL_CatIncrementoColoniaMeliponinaDTO> IncrementoColoniaMeliponina { get; set; }
        public List<PRONAT_INST_MIEL_CatLimitesDTO> Limites { get; set; }
        public List<PRONAT_INST_MIEL_CatTipoLimiteDTO> TiposLimite { get; set; }
        public List<PRONAT_INST_MIEL_CatTipoSistemaDTO> TiposSistema { get; set; }
        public List<PRONAT_INST_MIEL_CatMaterialAhumadorDTO> MaterialAhumador { get; set; }
        public List<PRONAT_INST_MIEL_CatPresenciaAgroquimicosDTO> PresenciaAgroquimicos { get; set; }
        public List<PRONAT_INST_MIEL_CatPrimerColoniaDTO> PrimerColonia { get; set; }
        public List<PRONAT_INST_MIEL_CatProductosDTO> Productos { get; set; }
        public List<PRONAT_INST_MIEL_CatRazaApisDTO> RazaApis { get; set; }
        public List<PRONAT_INST_MIEL_CatServiciosDTO> Servicios { get; set; }
        public List<PRONAT_INST_MIEL_CatTipoCajaDTO> TipoCaja { get; set; }
        public List<PRONAT_INST_MIEL_CatTipoMeliponarioDTO> TipoMeliponario { get; set; }
        public List<PRONAT_INST_MIEL_CatTratamientosDentroDTO> TratamientosDentro { get; set; }
        public List<PRONAT_INST_MIEL_CatTratamientosFueraDTO> TratamientosFuera { get; set; }
        public List<PRONAT_INST_MIEL_CatUbicacionMeliponarioDTO> UbicacionMeliponario { get; set; }
        public List<PRONAT_INST_MIEL_CatPracticasAgroecologicasDTO> PracticasAgroecologicas { get; set; }
        public List<PRONAT_INST_MIEL_CatPlagaDTO> Plagas { get; set; }
        public List<PRONAT_INST_MIEL_CatTratamientosDentroCajaDTO> TratamientosDentroCaja { get; set; }
        public List<PRONAT_INST_MIEL_CatTratamientosFueraCajaDTO> TratamientosFueraCaja { get; set; }


    }
}
