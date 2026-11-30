using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class MIG_UsuariosDetalle
{
    public int iCveRegistro { get; set; }

    public int? iCveUsuario { get; set; }

    public int? iCveEntidadFederativa { get; set; }

    public string? cPrimerApellido { get; set; }

    public string? cSegundoApellido { get; set; }

    public string? cNombre { get; set; }

    public string? cCURP { get; set; }

    public string? cTelefono { get; set; }

    public string? cEmail { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual CatEntidadFederativa? iCveEntidadFederativaNavigation { get; set; }

    public virtual MIG_Usuarios? iCveUsuarioNavigation { get; set; }

    public virtual MIG_Usuarios? iCveUsuarioRegistroNavigation { get; set; }

    public virtual MIG_Usuarios? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
