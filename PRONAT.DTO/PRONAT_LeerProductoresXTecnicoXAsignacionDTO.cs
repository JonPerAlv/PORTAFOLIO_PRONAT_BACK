public partial class PRONAT_LeerProductoresXTecnicoXAsignacionDTO
{
    public int? iCveTecnico { get; set; }
    public int? iCveProductor { get; set; }
    public int? iCveEntidadFederativa { get; set; }
    public string? cDescEntidadFederativa { get; set; }
    public int? iCveMunicipio { get; set; }
    public string? cDescMunicipio { get; set; }
    public string? cPrimerApellido { get; set; }
    public string? cSegundoApellido { get; set; }
    public string? cNombre { get; set; }
    public string? cSexo { get; set; }
    public string? cCURP { get; set; }
    public string? cLocalidad_Comunidad { get; set; }
    public int? iCveEstatusOperacion { get; set; }
    public string? cDescEstatusOperacion { get; set; }
    public string? cTipoEstatusOperacion { get; set; }
    public int? iCveUsuarioRegistro { get; set; }
    public DateTime? dFechaRegistro { get; set; }
    public int? iCveUsuarioUltimaActualizacion { get; set; }
    public DateTime? dFechaUltimaActualizacion { get; set; }

    // Campos adicionales para manejar la asignación al ciclo
    public string? cAsignadoEnCiclo { get; set; } // "Inicial", "En Proceso", "Concluido", "Cancelado", "Sin Asignar"
    public int? iCveCatEstatusAsignacion { get; set; } // 1=Inicial, 2=En Proceso, 3=Concluido, 4=Cancelado
    public int? bActivo { get; set; } // 1=activo, 0=inactivo
    public int? iCveCicloAsignacion { get; set; }
    public int? iCveRegistro { get; set; } // Id de la asignación si existe
    public long? iCveInstrumentoAsignacion { get; set; } // ID de PRONAT_InstrumentoAsignacion

    // ✅ NUEVOS: Campos del predio y cultivo
    public int? iCvePredio { get; set; }
    public string? cNombrePredio { get; set; }
    public int? iCveCultivoSistemaPredio { get; set; }
    public string? cCultivoSistemaPredio { get; set; }
    public string? cCategoriaCultivoPredio { get; set; }
    public int? bSinPredio { get; set; } // 1 si no tiene predio, 0 si tiene

    // Propiedad calculada para nombre completo
    public string cNombreCompleto
    {
        get
        {
            return $"{cNombre} {cPrimerApellido} {cSegundoApellido}".Trim();
        }
    }

    public int? iCveCultivoSistema { get; set; }

    public int? iCveCategoriaCultivo { get; set; }

    public int? iIdProductoSubTipo { get; set; } // Para MIEL: 1=APIS, 2=MELIPONINOS
    
    public int? iCveRolUsuario { get; set; } // Rol del usuario para validaciones de permisos
    
    public long? IdAsignacion { get; set; } // ID del instrumento asignado
}