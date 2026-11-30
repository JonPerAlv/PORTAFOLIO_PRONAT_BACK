using System;
using System.Collections.Generic;
using Microsoft.SqlServer.Types;

namespace PRONAT.DTO;

public partial class GeoEstadosDTO
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Clave { get; set; } = null!;

    public SqlGeography Geografia { get; set; } = null!;
}
