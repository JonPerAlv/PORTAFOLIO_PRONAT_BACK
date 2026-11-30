using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_ECADTO
{
    public int? iCveECA { get; set; }

    public string? cCveECA_SADER { get; set; }

    public string? cCveECA_PRONAT { get; set; }

    public int? iCveEntidadFederativa { get; set; }

    public int? iCveMunicipio { get; set; }

    public int? iCveCategoriaCultivo { get; set; }

    public int? iCveCultivoSistema { get; set; }

    public int? iCveCicloProductivo { get; set; }

    public int? iCveRegimenHidrico { get; set; }

    public string? cLocalidad { get; set; }

    public double? fLatitud { get; set; }

    public double? fLongitud { get; set; }

    public double? fSuperficie { get; set; }

    public double? fTerritorioFuncional { get; set; }

    public bool? bProductorInovador { get; set; }

    public string? cNombreECA { get; set; }

    public int? iCveEstatusOperacion { get; set; }

    public DateTime? dFechaCreacion { get; set; }

    public DateTime? dFechaBaja { get; set; }

    public string? cMotivoBaja { get; set; }

    public string? cDetalleBioInsumos { get; set; }

    public string? cDetalleGermoplasma { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }
}
