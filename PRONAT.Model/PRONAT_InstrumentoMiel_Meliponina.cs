using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_InstrumentoMiel_Meliponina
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

    public virtual ICollection<PRONAT_InstrMielMeliTratDentro> PRONAT_InstrMielMeliTratDentro { get; set; } = new List<PRONAT_InstrMielMeliTratDentro>();

    public virtual ICollection<PRONAT_InstrMielMeliTratFuera> PRONAT_InstrMielMeliTratFuera { get; set; } = new List<PRONAT_InstrMielMeliTratFuera>();

    public virtual ICollection<PRONAT_InstrumentoMielMeliponinaEspecie> PRONAT_InstrumentoMielMeliponinaEspecie { get; set; } = new List<PRONAT_InstrumentoMielMeliponinaEspecie>();

    public virtual ICollection<PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas> PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas { get; set; } = new List<PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas>();

    public virtual PRONAT_INST_MIEL_CatIncrementoColoniaMeliponina? iIdIncrementaColoniaNavigation { get; set; }

    public virtual PRONAT_InstrumentoMiel iIdInstrumentoMielNavigation { get; set; } = null!;

    public virtual PRONAT_INST_MIEL_CatPlaga? iIdPlagaNavigation { get; set; }

    public virtual PRONAT_INST_MIEL_CatPresenciaAgroquimicos? iIdPresenciaAgroquimicoNavigation { get; set; }

    public virtual PRONAT_INST_MIEL_CatTipoMeliponario? iIdTipoMeliponarioNavigation { get; set; }

    public virtual PRONAT_INST_MIEL_CatTratamientosDentroCaja? iIdTratamientoDentroNavigation { get; set; }

    public virtual PRONAT_INST_MIEL_CatTratamientosFueraCaja? iIdTratamientoFueraNavigation { get; set; }

    public virtual PRONAT_INST_MIEL_CatUbicacionMeliponario? iIdUbicacionMeliponarioNavigation { get; set; }
}
