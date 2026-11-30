using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_Tecnico
{
    public int iCveTecnico { get; set; }

    public int? cREGION_SADER { get; set; }

    public int? iCveEntidadFederativa { get; set; }

    public int? iCveMunicipio { get; set; }

    public int? iCveCategoriaCultivo { get; set; }

    public int? iCveCultivoSistema { get; set; }

    public int? iCveTecnicoCargo { get; set; }

    public int? iCvePerfilAcademico { get; set; }

    public string? cPrimerApellido { get; set; }

    public string? cSegundoApellido { get; set; }

    public string? cNombre { get; set; }

    public string? cCURP { get; set; }

    public string? cTelefono { get; set; }

    public string cEmail { get; set; } = null!;

    public DateTime? dFechaIngreso { get; set; }

    public int? iCveEstatusOperacion { get; set; }

    public int? iCveLenguaIndigena { get; set; }

    public int? iCveGrupoIndigena { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public string? cLocalidad { get; set; }

    public int? iCveEntidadFederativa_Part { get; set; }

    public int? iCveMunicipio_Part { get; set; }

    public virtual ICollection<MIG_Usuarios> MIG_Usuarios { get; set; } = new List<MIG_Usuarios>();

    public virtual ICollection<PRONAT_Tecnico_CultivosSecundarios> PRONAT_Tecnico_CultivosSecundarios { get; set; } = new List<PRONAT_Tecnico_CultivosSecundarios>();

    public virtual ICollection<PRONAT_Tecnico_ECA> PRONAT_Tecnico_ECA { get; set; } = new List<PRONAT_Tecnico_ECA>();

    public virtual ICollection<PRONAT_Tecnico_Productor> PRONAT_Tecnico_Productor { get; set; } = new List<PRONAT_Tecnico_Productor>();

    public virtual ICollection<PRONAT_Tecnico_Verificacion> PRONAT_Tecnico_Verificacion { get; set; } = new List<PRONAT_Tecnico_Verificacion>();

    public virtual CatMunicipio? iCve { get; set; }

    public virtual PRONAT_CatCategoriaCultivo? iCveCategoriaCultivoNavigation { get; set; }

    public virtual PRONAT_CatCultivoSistema? iCveCultivoSistemaNavigation { get; set; }

    public virtual CatEntidadFederativa? iCveEntidadFederativaNavigation { get; set; }

    public virtual PRONAT_CatEstatusOperacion? iCveEstatusOperacionNavigation { get; set; }

    public virtual PRONAT_CatGrupoIndigena? iCveGrupoIndigenaNavigation { get; set; }

    public virtual PRONAT_CatLenguaIndigena? iCveLenguaIndigenaNavigation { get; set; }

    public virtual Cat_PerfilAcademico? iCvePerfilAcademicoNavigation { get; set; }

    public virtual PRONAT_CatCargoTecnico? iCveTecnicoCargoNavigation { get; set; }

    public virtual MIG_Usuarios? iCveUsuarioRegistroNavigation { get; set; }

    public virtual MIG_Usuarios? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
