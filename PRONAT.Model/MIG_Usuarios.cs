using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class MIG_Usuarios
{
    public int iCveUsuario { get; set; }

    public int? iCveTecnico { get; set; }

    public int? iCveEntidadFederativa { get; set; }

    public int iCveRol { get; set; }

    public string? cUsuario { get; set; }

    public string? cPassword { get; set; }

    public string? cEmail { get; set; }

    public int iCveEstatus { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public DateTime dFechaUltimaActualizacion { get; set; }

    public virtual ICollection<MIG_RolOperacion> MIG_RolOperacioniCveUsuarioRegistroNavigation { get; set; } = new List<MIG_RolOperacion>();

    public virtual ICollection<MIG_RolOperacion> MIG_RolOperacioniCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<MIG_RolOperacion>();

    public virtual ICollection<MIG_UsuariosAcceso> MIG_UsuariosAcceso { get; set; } = new List<MIG_UsuariosAcceso>();

    public virtual ICollection<MIG_UsuariosDetalle> MIG_UsuariosDetalleiCveUsuarioNavigation { get; set; } = new List<MIG_UsuariosDetalle>();

    public virtual ICollection<MIG_UsuariosDetalle> MIG_UsuariosDetalleiCveUsuarioRegistroNavigation { get; set; } = new List<MIG_UsuariosDetalle>();

    public virtual ICollection<MIG_UsuariosDetalle> MIG_UsuariosDetalleiCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<MIG_UsuariosDetalle>();

    public virtual ICollection<PRONAT_ECA_PRODUCTOR> PRONAT_ECA_PRODUCTORiCveUsuarioRegistroNavigation { get; set; } = new List<PRONAT_ECA_PRODUCTOR>();

    public virtual ICollection<PRONAT_ECA_PRODUCTOR> PRONAT_ECA_PRODUCTORiCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<PRONAT_ECA_PRODUCTOR>();

    public virtual ICollection<PRONAT_ECA> PRONAT_ECAiCveUsuarioRegistroNavigation { get; set; } = new List<PRONAT_ECA>();

    public virtual ICollection<PRONAT_ECA> PRONAT_ECAiCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<PRONAT_ECA>();

    public virtual ICollection<PRONAT_InstrumentoAsignacion> PRONAT_InstrumentoAsignacioniCveUsuarioRegistroNavigation { get; set; } = new List<PRONAT_InstrumentoAsignacion>();

    public virtual ICollection<PRONAT_InstrumentoAsignacion> PRONAT_InstrumentoAsignacioniCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<PRONAT_InstrumentoAsignacion>();

    public virtual ICollection<PRONAT_InstrumentoProgramacion> PRONAT_InstrumentoProgramacioniCveUsuarioRegistroNavigation { get; set; } = new List<PRONAT_InstrumentoProgramacion>();

    public virtual ICollection<PRONAT_InstrumentoProgramacion> PRONAT_InstrumentoProgramacioniCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<PRONAT_InstrumentoProgramacion>();

    public virtual ICollection<PRONAT_Predio> PRONAT_PredioiCveUsuarioRegistroNavigation { get; set; } = new List<PRONAT_Predio>();

    public virtual ICollection<PRONAT_Predio> PRONAT_PredioiCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<PRONAT_Predio>();

    public virtual ICollection<PRONAT_Productor_Predio> PRONAT_Productor_PredioiCveUsuarioRegistroNavigation { get; set; } = new List<PRONAT_Productor_Predio>();

    public virtual ICollection<PRONAT_Productor_Predio> PRONAT_Productor_PredioiCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<PRONAT_Productor_Predio>();

    public virtual ICollection<PRONAT_Productor_Programas> PRONAT_Productor_ProgramasiCveUsuarioRegistroNavigation { get; set; } = new List<PRONAT_Productor_Programas>();

    public virtual ICollection<PRONAT_Productor_Programas> PRONAT_Productor_ProgramasiCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<PRONAT_Productor_Programas>();

    public virtual ICollection<PRONAT_Productor_Verificacion> PRONAT_Productor_Verificacion { get; set; } = new List<PRONAT_Productor_Verificacion>();

    public virtual ICollection<PRONAT_Productor> PRONAT_ProductoriCveUsuarioRegistroNavigation { get; set; } = new List<PRONAT_Productor>();

    public virtual ICollection<PRONAT_Productor> PRONAT_ProductoriCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<PRONAT_Productor>();

    public virtual ICollection<PRONAT_Tecnico_CultivosSecundarios> PRONAT_Tecnico_CultivosSecundariosiCveUsuarioRegistroNavigation { get; set; } = new List<PRONAT_Tecnico_CultivosSecundarios>();

    public virtual ICollection<PRONAT_Tecnico_CultivosSecundarios> PRONAT_Tecnico_CultivosSecundariosiCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<PRONAT_Tecnico_CultivosSecundarios>();

    public virtual ICollection<PRONAT_Tecnico_ECA> PRONAT_Tecnico_ECAiCveUsuarioRegistroNavigation { get; set; } = new List<PRONAT_Tecnico_ECA>();

    public virtual ICollection<PRONAT_Tecnico_ECA> PRONAT_Tecnico_ECAiCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<PRONAT_Tecnico_ECA>();

    public virtual ICollection<PRONAT_Tecnico_Productor> PRONAT_Tecnico_ProductoriCveUsuarioRegistroNavigation { get; set; } = new List<PRONAT_Tecnico_Productor>();

    public virtual ICollection<PRONAT_Tecnico_Productor> PRONAT_Tecnico_ProductoriCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<PRONAT_Tecnico_Productor>();

    public virtual ICollection<PRONAT_Tecnico_Verificacion> PRONAT_Tecnico_Verificacion { get; set; } = new List<PRONAT_Tecnico_Verificacion>();

    public virtual ICollection<PRONAT_Tecnico> PRONAT_TecnicoiCveUsuarioRegistroNavigation { get; set; } = new List<PRONAT_Tecnico>();

    public virtual ICollection<PRONAT_Tecnico> PRONAT_TecnicoiCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<PRONAT_Tecnico>();

    public virtual CatEntidadFederativa? iCveEntidadFederativaNavigation { get; set; }

    public virtual MIG_CatEstatusUsuarios iCveEstatusNavigation { get; set; } = null!;

    public virtual MIG_CatRol iCveRolNavigation { get; set; } = null!;

    public virtual PRONAT_Tecnico? iCveTecnicoNavigation { get; set; }
}
