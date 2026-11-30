using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class MIG_UsuariosDTO
{
    public int? iCveUsuario { get; set; }

    public int? iCveTecnico { get; set; }

    public int? iCveEntidadFederativa { get; set; }

    public int? iCveRol { get; set; }

    public string? cUsuario { get; set; }

    public string? cPassword { get; set; }

    public string? cEmail { get; set; }

    public int? iCveEstatus { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    //public virtual ICollection<MIG_UsuariosAcceso> MIG_UsuariosAcceso { get; set; } = new List<MIG_UsuariosAcceso>();

    //public virtual ICollection<PRONAT_ECA_PRODUCTOR> PRONAT_ECA_PRODUCTORiCveUsuarioRegistroNavigation { get; set; } = new List<PRONAT_ECA_PRODUCTOR>();

    //public virtual ICollection<PRONAT_ECA_PRODUCTOR> PRONAT_ECA_PRODUCTORiCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<PRONAT_ECA_PRODUCTOR>();

    //public virtual ICollection<PRONAT_ECA> PRONAT_ECAiCveUsuarioRegistroNavigation { get; set; } = new List<PRONAT_ECA>();

    //public virtual ICollection<PRONAT_ECA> PRONAT_ECAiCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<PRONAT_ECA>();

    //public virtual ICollection<PRONAT_Predio> PRONAT_PredioiCveUsuarioRegistroNavigation { get; set; } = new List<PRONAT_Predio>();

    //public virtual ICollection<PRONAT_Predio> PRONAT_PredioiCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<PRONAT_Predio>();

    //public virtual ICollection<PRONAT_Productor_Predio> PRONAT_Productor_PredioiCveUsuarioRegistroNavigation { get; set; } = new List<PRONAT_Productor_Predio>();

    //public virtual ICollection<PRONAT_Productor_Predio> PRONAT_Productor_PredioiCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<PRONAT_Productor_Predio>();

    //public virtual PRONAT_Productor? PRONAT_ProductoriCveProductorNavigation { get; set; }

    //public virtual ICollection<PRONAT_Productor> PRONAT_ProductoriCveUsuarioRegistroNavigation { get; set; } = new List<PRONAT_Productor>();

    //public virtual ICollection<PRONAT_Productor> PRONAT_ProductoriCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<PRONAT_Productor>();

    //public virtual ICollection<PRONAT_Tecnico_ECA> PRONAT_Tecnico_ECAiCveUsuarioRegistroNavigation { get; set; } = new List<PRONAT_Tecnico_ECA>();

    //public virtual ICollection<PRONAT_Tecnico_ECA> PRONAT_Tecnico_ECAiCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<PRONAT_Tecnico_ECA>();

    //public virtual ICollection<PRONAT_Tecnico_Productor> PRONAT_Tecnico_ProductoriCveUsuarioRegistroNavigation { get; set; } = new List<PRONAT_Tecnico_Productor>();

    //public virtual ICollection<PRONAT_Tecnico_Productor> PRONAT_Tecnico_ProductoriCveUsuarioUltimaActualizacionNavigation { get; set; } = new List<PRONAT_Tecnico_Productor>();

    //public virtual MIG_CatEstatusUsuarios iCveEstatusNavigation { get; set; } = null!;

    //public virtual MIG_CatRol iCveRolNavigation { get; set; } = null!;
}
