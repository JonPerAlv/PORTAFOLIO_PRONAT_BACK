using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_EtapaPractica
{
    public int iIdEtapaPractica { get; set; }

    public int iIdEtapa { get; set; }

    public int iIdPractica { get; set; }

    public int iIdTipoManejo { get; set; }

    public int iIdInsumo { get; set; }

    public string? cOtrosInsumos { get; set; }

    public double iCantidadAplicada { get; set; }

    public int iIdUnidad { get; set; }

    public double iJornalServicio { get; set; }

    public int iIdMes { get; set; }

    public long iIdInstrumentoMaiz { get; set; }

    public virtual PRONAT_CatEtapa iIdEtapaNavigation { get; set; } = null!;

    public virtual PRONAT_InstrumentoMaiz iIdInstrumentoMaizNavigation { get; set; } = null!;

    public virtual PRONAT_CatInsumo iIdInsumoNavigation { get; set; } = null!;

    public virtual PRONAT_CatMeses iIdMesNavigation { get; set; } = null!;

    public virtual PRONAT_CatPractica iIdPracticaNavigation { get; set; } = null!;

    public virtual PRONAT_CatTipoManejo iIdTipoManejoNavigation { get; set; } = null!;

    public virtual PRONAT_CatUnidad iIdUnidadNavigation { get; set; } = null!;
}
