using System;
using System.Collections.Generic;

namespace PRONAT.DTO;

public partial class PRONAT_TecnicoDTO
{
    public int? iCveTecnico { get; set; }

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

    public string? cEmail { get; set; }

    public DateTime? dFechaIngreso { get; set; }

    public int? iCveEstatusOperacion { get; set; }

    public int? iCveLenguaIndigena { get; set; }

    public int? iCveGrupoIndigena { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    // Filtros adicionales usados por reportes y consultas
    public int? iCveInstrumentoProgramacion { get; set; }
    public int? iCveCatEstatusAsignacion { get; set; }

    // Parámetros de paginación y ordenamiento server-side
    public int? iStartRow { get; set; }
    public int? iPageSize { get; set; }
    public string? sSortColumn { get; set; }
    public string? sSortDirection { get; set; }

    // Filtros adicionales para búsqueda
    public string? cFiltroTecnico { get; set; }
    public string? cFiltroProductor { get; set; }
    public string? cFiltroEstado { get; set; }
    public string? cFiltroMunicipio { get; set; }
    public int? iAnioCiclo { get; set; }
    public int? iMesCiclo { get; set; }
    public string? cFiltroCultivo { get; set; }
    public string? cFiltroAsignacion { get; set; }

    public string? cLocalidad { get; set; }

    // public virtual ICollection<PRONAT_Tecnico_ECA> PRONAT_Tecnico_ECA { get; set; } = new List<PRONAT_Tecnico_ECA>();

    // public virtual ICollection<PRONAT_Tecnico_ProductorDTO> PRONAT_Tecnico_Productor { get; set; } = new List<PRONAT_Tecnico_ProductorDTO>();

    // public virtual PRONAT_CatEstatusOperacion? iCveEstatusOperacionNavigation { get; set; }

    // public virtual PRONAT_CatCargoTecnico? iCveTecnicoCargoNavigation { get; set; }
}
