using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_InstrumentoMiel_ApisDTO
{
    public long iIdIntMielApi { get; set; }

    public long iIdInstrumentoMiel { get; set; }

    public int? iTotalApiarios { get; set; }

    public int? iTotalApiariosTrashumantes { get; set; }

    public int? iColoniasApiarios { get; set; }

    public bool? bPerdidasColonias { get; set; }

    public bool? bRegistroColonias { get; set; }

    public bool? bReconocimientoBuenasPracticas { get; set; }

    public bool? bCertificacionBuenasPracticas { get; set; }

    public bool? bCertificacionOrganica { get; set; }

    public bool? bDivisionColonias { get; set; }

    public bool? bAlimentacionComplementariaEnergetica { get; set; }

    public bool? bAlimentacionComplementariaProteica { get; set; }

    public bool? bAlimentaAbejasMiel { get; set; }

    public bool? bCambioReina { get; set; }

    public bool? bPresenciaVarroa { get; set; }

    public bool? bPresenciaEscarabajo { get; set; }

    public bool? bPresenciaPolilla { get; set; }

    public bool? bPresenciaNosemosois { get; set; }

    public bool? bPresenciaLoqueAmericana { get; set; }

    public bool? bPresenciaCriaEsificada { get; set; }

    public bool? bUsaQuimicos { get; set; }

    public bool? bUsaNaturales { get; set; }

    public bool? bAplicaQuimicoMaterial { get; set; }

    public bool? bAplicaNaturalMaterial { get; set; }

    public int? iIdRaza { get; set; }

    public int? iIdPresenciaAgroquimicos { get; set; }

    public int? iIdIncrementoColonia { get; set; }

    public int? iIdTratamientosDentro { get; set; }

    public int? iIdTratamientosFuera { get; set; }

    public List<int> iIdMateriales { get; set; } = new List<int>();
    public List<long> iIdPracticas { get; set; } = new List<long>();

    public List<PRONAT_InstrMielApisTratDentroDTO> PRONAT_InstrMielApisTratDentro { get; set; } = new List<PRONAT_InstrMielApisTratDentroDTO>();
    public List<PRONAT_InstrMielApisTratFueraDTO> PRONAT_InstrMielApisTratFuera { get; set; } = new List<PRONAT_InstrMielApisTratFueraDTO>();
    public List<PRONAT_InstrumentoMielApisMaterialAhumadorDTO> PRONAT_InstrumentoMielApisMaterialAhumador { get; set; } = new List<PRONAT_InstrumentoMielApisMaterialAhumadorDTO>();
    public List<PRONAT_InstrumentoMielApisPracticasAgroecologicasDTO> PRONAT_InstrumentoMielApisPracticasAgroecologicas { get; set; } = new List<PRONAT_InstrumentoMielApisPracticasAgroecologicasDTO>();
    /*
    

    public virtual PRONAT_INST_MIEL_CatIncrementoColonia? iIdIncrementoColoniaNavigation { get; set; }

    public virtual PRONAT_InstrumentoMiel iIdInstrumentoMielNavigation { get; set; } = null!;

    public virtual PRONAT_INST_MIEL_CatPresenciaAgroquimicos? iIdPresenciaAgroquimicosNavigation { get; set; }

    public virtual PRONAT_INST_MIEL_CatRazaApis? iIdRazaNavigation { get; set; }

    public virtual PRONAT_INST_MIEL_CatTratamientosDentro? iIdTratamientosDentroNavigation { get; set; }

    public virtual PRONAT_INST_MIEL_CatTratamientosFuera? iIdTratamientosFueraNavigation { get; set; }
    */
}
