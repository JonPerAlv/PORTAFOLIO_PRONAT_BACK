using System;
using System.Collections.Generic;

namespace PRONAT.DTO.Instrumentos;

public partial class PRONAT_EtapaPracticaDTO
{
    public int iIdEtapaPractica { get; set; }
    public long iIdInstrumentoMaiz { get; set; }

    public int iIdEtapa { get; set; }

    public int iIdPractica { get; set; }

    public int iIdTipoManejo { get; set; }

    public int iIdInsumo { get; set; }

    public string? cOtrosInsumos { get; set; }

    public double iCantidadAplicada { get; set; }

    public int iIdUnidad { get; set; }

    public double iJornalServicio { get; set; }

    public int iIdMes { get; set; }

    public PRONAT_CatEtapaDTO Etapa { get; set; } = null!;
    public PRONAT_CatInsumoDTO Insumo { get; set; } = null!;

    public PRONAT_CatMesesDTO Mes { get; set; } = null!;
    public PRONAT_CatPracticaDTO Practica { get; set; } = null!;

    public PRONAT_CatTipoManejoDTO TipoManejo { get; set; } = null!;

    public PRONAT_CatUnidadDTO Unidad { get; set; } = null!;
}
