using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_EtapaPracticaFrijol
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

    public virtual PRONAT_CatEtapaFrijol iIdEtapaNavigation { get; set; } = null!;

    public virtual PRONAT_InstrumentoFrijol iIdInstrumentoFrijolNavigation { get; set; } = null!;

    public virtual PRONAT_CatInsumoFrijol iIdInsumoNavigation { get; set; } = null!;

    public virtual PRONAT_CatMeses iIdMesNavigation { get; set; } = null!;

    public virtual PRONAT_CatPracticaFrijol iIdPracticaNavigation { get; set; } = null!;

    public virtual PRONAT_CatTipoManejo iIdTipoManejoNavigation { get; set; } = null!;

    public virtual PRONAT_CatUnidad iIdUnidadNavigation { get; set; } = null!;
}
