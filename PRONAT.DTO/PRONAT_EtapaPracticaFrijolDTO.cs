using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_EtapaPracticaFrijolDTO
{
    public int iIdEtapaPracticaFrijol { get; set; }

    public long iIdInstrumentoFrijol { get; set; }

    public int iIdEtapa { get; set; }

    public int iIdPractica { get; set; }

    public int iIdInsumo { get; set; }

    public int iIdTipoManejo { get; set; }

    public string? cOtrosInsumos { get; set; }

    public double iCantidadAplicada { get; set; }

    public int iIdUnidad { get; set; }

    public double iJornalServicio { get; set; }

    public int iIdMes { get; set; }
    
    public PRONAT_CatEtapaFrijolDTO Etapa { get; set; } = null!;

    //public virtual PRONAT_InstrumentoFrijolDTO iIdInstrumentoFrijolNavigation { get; set; } = null!;

    public PRONAT_CatInsumoFrijolDTO Insumo { get; set; } = null!;

    public PRONAT_CatMesesDTO Mes{ get; set; } = null!;

    public PRONAT_CatPracticaFrijolDTO Practica { get; set; } = null!;

    public PRONAT_CatTipoManejoDTO TipoManejo{ get; set; } = null!;

    public PRONAT_CatUnidadDTO Unidad { get; set; } = null!;
    
}
