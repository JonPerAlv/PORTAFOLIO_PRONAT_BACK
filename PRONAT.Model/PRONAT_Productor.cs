using System;
using System.Collections.Generic;

namespace PRONAT.Model;

public partial class PRONAT_Productor
{
    public int iCveProductor { get; set; }

    public int? iCveEntidadFederativa { get; set; }

    public int? iCveMunicipio { get; set; }

    public string? cPrimerApellido { get; set; }

    public string? cSegundoApellido { get; set; }

    public string cNombre { get; set; } = null!;

    public string? cSexo { get; set; }

    public string? cCURP { get; set; }

    public string? cRFC { get; set; }

    public string? cLocalidad_Comunidad { get; set; }

    public int? iCveEstatusOperacion { get; set; }

    public int? iCveLenguaIndigena { get; set; }

    public int? iCveGrupoIndigena { get; set; }

    public int? iCveRegimenAgrario { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public bool? bCreditoCosechandoS { get; set; }

    public bool? bProductorInovador { get; set; }

    public DateTime? dFechaInicio { get; set; }

    public DateTime? dFechaBaja { get; set; }

    public int? iCveEntidadFederativa_Part { get; set; }

    public int? iCveMunicipio_Part { get; set; }

    public int? iCveCategoriaCultivo { get; set; }

    public int? iCveCultivoSistema { get; set; }

    public bool? bSemillaEspecial { get; set; }

    public int? iCveTipoComercializacion { get; set; }

    public virtual PRONAT_ECA_PRODUCTOR? PRONAT_ECA_PRODUCTOR { get; set; }

    public virtual ICollection<PRONAT_InstrumentoAsignacion> PRONAT_InstrumentoAsignacion { get; set; } = new List<PRONAT_InstrumentoAsignacion>();

    public virtual PRONAT_Productor_Predio? PRONAT_Productor_Predio { get; set; }

    public virtual ICollection<PRONAT_Productor_Programas> PRONAT_Productor_Programas { get; set; } = new List<PRONAT_Productor_Programas>();

    public virtual ICollection<PRONAT_Productor_Verificacion> PRONAT_Productor_Verificacion { get; set; } = new List<PRONAT_Productor_Verificacion>();

    public virtual PRONAT_Tecnico_Productor? PRONAT_Tecnico_Productor { get; set; }

    public virtual CatMunicipio? iCve { get; set; }

    public virtual CatEntidadFederativa? iCveEntidadFederativaNavigation { get; set; }

    public virtual CatEntidadFederativa? iCveEntidadFederativa_PartNavigation { get; set; }

    public virtual PRONAT_CatEstatusOperacion? iCveEstatusOperacionNavigation { get; set; }

    public virtual PRONAT_CatGrupoIndigena? iCveGrupoIndigenaNavigation { get; set; }

    public virtual PRONAT_CatLenguaIndigena? iCveLenguaIndigenaNavigation { get; set; }

    public virtual CatMunicipio? iCveNavigation { get; set; }

    public virtual PRONAT_CatRegimenAgrario? iCveRegimenAgrarioNavigation { get; set; }

    public virtual PRONAT_CatTipoComercializacion? iCveTipoComercializacionNavigation { get; set; }

    public virtual MIG_Usuarios? iCveUsuarioRegistroNavigation { get; set; }

    public virtual MIG_Usuarios? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
