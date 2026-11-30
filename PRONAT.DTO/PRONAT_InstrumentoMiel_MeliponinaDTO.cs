using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_InstrumentoMiel_MeliponinaDTO
{
    public long iIdInstMielMeliponina { get; set; }

    public long iIdInstrumentoMiel { get; set; }

    public int? iIdTipoMeliponario { get; set; }

    public int? iIdUbicacionMeliponario { get; set; }

    public bool? bEfectoAgroquimico { get; set; }

    public int? iIdPresenciaAgroquimico { get; set; }

    public bool? bBitacoraMiel { get; set; }

    public bool? bPerdidaColonia { get; set; }

    public int? iIdIncrementaColonia { get; set; }

    public bool? bDivisionColonia { get; set; }

    public bool? bExtraccionColonia { get; set; }

    public bool? bTrampeoColonia { get; set; }

    public bool? bAlimentaAbeja { get; set; }

    public bool? bAlimentacionEnergetica { get; set; }

    public bool? bAlimentacionProteica { get; set; }

    public int? iIdPlaga { get; set; }

    public bool? bUsaProdQuimicos { get; set; }

    public bool? bUsaProdNaturales { get; set; }

    public bool? bMetodoDiagnosticoCria { get; set; }

    public bool? bMetodoDiagnosticoAbeja { get; set; }

    public bool? bRutinaPrevencionPlaga { get; set; }

    public bool? bAlasDeformes { get; set; }

    public bool? bComportamientoAtipico { get; set; }

    public bool? bCeldaCaracInusual { get; set; }

    public int? iIdTratamientoDentro { get; set; }

    public int? iIdTratamientoFuera { get; set; }
    public List<long> iIdPracticas { get; set; } = new List<long>();
    public List<int> iIdsTratamientosDentro { get; set; } = new List<int>();
    public List<int> iIdsTratamientosFuera { get; set; } = new List<int>();

    public List<PRONAT_InstrMielMeliTratDentroDTO> PRONAT_InstrMielMeliTratDentro { get; set; } = new List<PRONAT_InstrMielMeliTratDentroDTO>();
    public List<PRONAT_InstrMielMeliTratFueraDTO> PRONAT_InstrMielMeliTratFuera { get; set; } = new List<PRONAT_InstrMielMeliTratFueraDTO>();
    public List<PRONAT_InstrumentoMielMeliponinaEspecieDTO> PRONAT_InstrumentoMielMeliponinaEspecie { get; set; } = new List<PRONAT_InstrumentoMielMeliponinaEspecieDTO>();
    public List<PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicasDTO> PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas { get; set; } = new List<PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicasDTO>();

    /*
    public virtual PRONAT_INST_MIEL_CatIncrementoColoniaMeliponinaDTO? iIdIncrementaColoniaNavigation { get; set; }

    public virtual PRONAT_InstrumentoMielDTO iIdInstrumentoMielNavigation { get; set; } = null!;

    public virtual PRONAT_INST_MIEL_CatPlagaDTO? iIdPlagaNavigation { get; set; }

    public virtual PRONAT_INST_MIEL_CatPresenciaAgroquimicosDTO? iIdPresenciaAgroquimicoNavigation { get; set; }

    public virtual PRONAT_INST_MIEL_CatTipoMeliponarioDTO? iIdTipoMeliponarioNavigation { get; set; }

    public virtual PRONAT_INST_MIEL_CatTratamientosDentroCajaDTO? iIdTratamientoDentroNavigation { get; set; }

    public virtual PRONAT_INST_MIEL_CatTratamientosFueraCajaDTO? iIdTratamientoFueraNavigation { get; set; }

    public virtual PRONAT_INST_MIEL_CatUbicacionMeliponarioDTO? iIdUbicacionMeliponarioNavigation { get; set; }
    */
}
