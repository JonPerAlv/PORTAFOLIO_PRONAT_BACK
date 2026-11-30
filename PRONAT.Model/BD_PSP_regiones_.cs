using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class BD_PSP_regiones_
{
    public string? EDO { get; set; }

    public string? MUNICIPIO { get; set; }

    public string? NOMBRE_COMPLETO_S_A { get; set; }

    public string? CARGO_2025 { get; set; }

    public string? ESTUS_2025 { get; set; }

    public string? CURP { get; set; }

    public DateTime? INICIO_DE_ACTIVIDADES { get; set; }

    public DateTime? TERMINO_DE_ACTIVIDADES { get; set; }

    public string? CULTIVO_ACTUALIZADO { get; set; }

    public string? TF { get; set; }

    public double? TELEFONO { get; set; }

    public string? CORREO_ELECTRONICO { get; set; }

    public int? iCveEdo { get; set; }

    public int? iCveCargo { get; set; }

    public int? iCveCultivo { get; set; }
}
