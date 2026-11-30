using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class AuditoriaCambios
{
    public int IdAuditoria { get; set; }

    public string? NombreTabla { get; set; }

    public string? TipoAccion { get; set; }

    public int? iCveUsuario { get; set; }

    public DateTime? Fecha { get; set; }

    public string? ValoresAntes { get; set; }

    public string? ValoresDespues { get; set; }
}
