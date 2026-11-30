using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class v_Rep_Productores
{
    public int? EntID { get; set; }

    public string? EntDesc { get; set; }

    public int? MunID { get; set; }

    public string? MunDesc { get; set; }

    public string? Localidad { get; set; }

    public string? Apellido1 { get; set; }

    public string? Apellido2 { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Sexo { get; set; }

    public string? CURP { get; set; }

    public string? RFC { get; set; }

    public int? EstatusID { get; set; }

    public string? EstatusDesc { get; set; }

    public int? LenguaID { get; set; }

    public string? LenguaDesc { get; set; }

    public int? GrupoID { get; set; }

    public string? GrupoDesc { get; set; }

    public int? RegAgrarioID { get; set; }

    public string? RegAgrarioDesc { get; set; }

    public int? CatCultID { get; set; }

    public int? CultSysID { get; set; }

    public string? CultSysDesc { get; set; }

    public bool? SemillaEspecial { get; set; }

    public int? TipoComercializacionID { get; set; }

    public string? TipoComDesc { get; set; }

    public bool? CreditoCosechando { get; set; }

    public bool? ProductorInovador { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaBaja { get; set; }

    public string Localidad_Comunidad_Literal { get; set; } = null!;

    public string Superficie_Literal { get; set; } = null!;

    public string Latitud_Literal { get; set; } = null!;

    public string Longitud_Literal { get; set; } = null!;

    public string Domicilio_Literal { get; set; } = null!;

    public string Telefono_Literal { get; set; } = null!;

    public string EstatusPredio_Literal { get; set; } = null!;

    public string RegimenHidrico_Literal { get; set; } = null!;

    public string CultivoPredio_Literal { get; set; } = null!;

    public string CveECA_Literal { get; set; } = null!;

    public string NombreECA_Literal { get; set; } = null!;

    public string CURP_Tecnico_Literal { get; set; } = null!;

    public string NOMBRE_Tecnico_Literal { get; set; } = null!;
}
