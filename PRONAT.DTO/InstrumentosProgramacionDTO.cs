namespace PRONAT.DTO.Instrumentos
{
    /// <summary>
    /// DTO para crear un nuevo instrumento de programación
    /// </summary>
    public class CrearInstrumentoProgramacionDTO
    {
        public int iCveCultivoSistema { get; set; }
        public int iAnio { get; set; }
        public int iMes { get; set; }
        public bool bActivo { get; set; } = true;
        public int iCveUsuarioRegistro { get; set; }
        // Límite máximo de asignaciones (NULL = abierto)
        public int? iLimiteAsignaciones { get; set; }
        // Fecha límite para captura (NULL = sin límite)
        public DateTime? dFechaLimiteCaptura { get; set; }
        // Límite máximo de asignaciones (NULL = abierto)
    }

    /// <summary>
    /// DTO para listar instrumentos de programación
    /// </summary>
    public class InstrumentoProgramacionListaDTO
    {
        public int iCveInstrumentoProgramacion { get; set; }
        public int iCveCultivoSistema { get; set; }
        public string? cDescCultivoSistema { get; set; }
        public string? cDescCategoriaCultivo { get; set; }
        public int iAnio { get; set; }
        public int iMes { get; set; }
        public bool bActivo { get; set; }
        public DateTime dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public string? cUsuarioRegistro { get; set; }
        public string? cUsuarioUltimaActualizacion { get; set; }
        public int iTotalAsignaciones { get; set; }
        // Contadores por estatus
        public int iContadorInicial { get; set; }
        public int iContadorEnProceso { get; set; }
        public int iContadorConcluido { get; set; }
        public int iContadorCancelado { get; set; }
        public int? iLimiteAsignaciones { get; set; }
        public DateTime? dFechaLimiteCaptura { get; set; }
    }

    /// <summary>
    /// DTO para detalle de asignaciones de un instrumento de programación
    /// </summary>
    public class InstrumentoAsignacionDetalleDTO
    {
        public long iCveInstrumentoAsignacion { get; set; }
        public int iCveProductor { get; set; }
        public string? cNombreProductor { get; set; }
        public string? cCURPProductor { get; set; }
        public int iCveInstrumentoProgramacion { get; set; }
        public long iIdInstrumento { get; set; }
        public int iCveTecnicoSnapshot { get; set; }
        public string? cNombreTecnico { get; set; }
        public string? cCURPTecnico { get; set; }
        public int iCveEcaSnapshot { get; set; }
        public string? cNombreECA { get; set; }
        public string? cCveECA_SADER { get; set; }
        public int iCvePredioSnapshot { get; set; }
        public string? cLocalidad_Comunidad { get; set; }
        public decimal? fSuperficie { get; set; }
        public string? cEstado { get; set; }
        public string? cMunicipio { get; set; }
        public int iCveCatEstatusAsignacion { get; set; }
        public string? cDescEstatusAsignacion { get; set; }
        public DateTime dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public string? cCultivoProductor { get; set; }
        public int iCveCultivoSistema { get; set; }
        public string? cDescCultivoSistema { get; set; }
        public string? cDescCategoriaCultivo { get; set; }
        public int iAnio { get; set; }
        public int iMes { get; set; }
    }

    /// <summary>
    /// DTO para consultar instrumentos asignados
    /// </summary>
    public class InstrumentoAsignadoDTO
    {
        public long iCveInstrumentoAsignacion { get; set; }
        public int iCveProductor { get; set; }
        public string? cNombreCompleto { get; set; }
        public string? cCURP { get; set; }
        public int iCveInstrumentoProgramacion { get; set; }
        public int iCveCultivoSistema { get; set; }
        public string? cDescCultivoSistema { get; set; }
        public string? cDescCategoriaCultivo { get; set; }
        public int iAnio { get; set; }
        public int iMes { get; set; }
        public long iIdInstrumento { get; set; }
        public int iCveTecnicoSnapshot { get; set; }
        public string? cNombreTecnico { get; set; }
        public int iCveEcaSnapshot { get; set; }
        public string? cNombreECA { get; set; }
        public int iCvePredioSnapshot { get; set; }
        public string? cLocalidad_Comunidad { get; set; }
        public float? fSuperficie { get; set; }
        public int? iNumColmenas { get; set; }
        public int? iNumeroCabezasGanado { get; set; }
        public bool bActivo { get; set; }
        public DateTime dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }

    /// <summary>
    /// DTO para el reporte de productores con colmenas/ganado
    /// </summary>
    public class ProductorColmenasGanadoDTO
    {
        public string? cTipoProducto { get; set; }
        public int iCveProductor { get; set; }
        public string? cNombreCompleto { get; set; }
        public string? cCURP { get; set; }
        public string? cTelefono { get; set; }
        public string? cEstado { get; set; }
        public string? cMunicipio { get; set; }
        public int iCvePredio { get; set; }
        public string? cLocalidad_Comunidad { get; set; }
        public float? fSuperficie { get; set; }
        public int? iCantidad { get; set; } // Colmenas o Ganado
        public string? cDescCultivoSistema { get; set; }
        public long? iCveInstrumentoAsignacion { get; set; }
        public DateTime? dFechaAsignacion { get; set; }
    }

    /// <summary>
    /// DTO para el resumen de productores con colmenas/ganado
    /// </summary>
    public class ResumenProductorColmenasGanadoDTO
    {
        public string? cTipoProducto { get; set; }
        public int iTotalProductores { get; set; }
        public int? iTotalColmenas { get; set; }
        public float? fPromedioColmenas { get; set; }
        public int? iMinimoColmenas { get; set; }
        public int? iMaximoColmenas { get; set; }
    }

    /// <summary>
    /// DTO para actualizar estado de instrumento
    /// </summary>
    public class ActualizarEstadoInstrumentoDTO
    {
        public int iCveInstrumentoProgramacion { get; set; }
        public bool bActivo { get; set; }
        public int iCveUsuarioActualizacion { get; set; }
    }

    /// <summary>
    /// DTO para actualizar una programación existente (campos nuleables)
    /// </summary>
    public class ActualizarInstrumentoProgramacionDTO
    {
        public int iCveInstrumentoProgramacion { get; set; }
        public int? iCveCultivoSistema { get; set; }
        public int? iAnio { get; set; }
        public int? iMes { get; set; }
        public bool? bActivo { get; set; }
        public int iCveUsuarioActualizacion { get; set; }
        public int? iLimiteAsignaciones { get; set; }
        public DateTime? dFechaLimiteCaptura { get; set; }
    }

    /// <summary>
    /// DTO para subtipo de producto (Apis/Meliponinos)
    /// </summary>
    public class ProductoSubTipoDTO
    {
        public int iIdProductoSubTipo { get; set; }
        public int iCveCultivoSistema { get; set; }
        public string? cDescSubTipo { get; set; }
        public bool bActivo { get; set; }
    }

    /// <summary>
    /// DTO para filtros de consulta de instrumentos asignados
    /// </summary>
    public class FiltroInstrumentosAsignadosDTO
    {
        public int? iCveProductor { get; set; }
        public int? iCveTecnico { get; set; }
        public int? iCveEca { get; set; }
        public bool bSoloActivos { get; set; } = true;
    }

    /// <summary>
    /// DTO para filtros de reporte de colmenas/ganado
    /// </summary>
    public class FiltroReporteColmenasGanadoDTO
    {
        public int? iCveEntidadFederativa { get; set; }
        public int? iCveMunicipio { get; set; }
        public int iTipoReporte { get; set; } = 0; // 0=Ambos, 1=Solo Miel, 2=Solo Leche
    }
}
