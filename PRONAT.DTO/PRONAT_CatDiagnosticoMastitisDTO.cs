using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_CatDiagnosticoMastitisDTO
{
    public int iIdDiagnosticoMastitis { get; set; }

    public string cDescDiagnosticoMastitis { get; set; } = null!;

    public bool bActivo { get; set; }
}
