using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_Productor_TransicionDTO
{
    public int? iCveRegistro { get; set; }

    public int? iCveProductor { get; set; }

    public int? iCveCicloProductivo { get; set; }

    public int? iCveProgramaPertenencia { get; set; }

    public double? fSuperficieTransicion { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public bool? bActivo { get; set; }
}
