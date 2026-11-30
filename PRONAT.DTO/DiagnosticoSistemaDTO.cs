namespace PRONAT.DTO
{
    /// <summary>
    /// DTO para productor con problemas (versión con paginación)
    /// </summary>
    public class DiagnosticoProductorDTOPaginado
    {
        public int iCveProductor { get; set; }
        public string? cNombreCompleto { get; set; }
        public string? cCURP { get; set; }
        public string? cDescEntidadFederativa { get; set; }
        public string? cDescMunicipio { get; set; }
        public string? cDescEstatusOperacion { get; set; }
        public int totalProblemas { get; set; }
        public string? problemas { get; set; }
        public string? eCAsAsignadas { get; set; }
        public string? tecnicosAsignados { get; set; }
        public int TotalRecords { get; set; }
    }

    /// <summary>
    /// DTO para ECAs con problemas (versión con paginación)
    /// </summary>
    public class DiagnosticoECADTOPaginado
    {
        public int iCveECA { get; set; }
        public string? cCveECA_SADER { get; set; }
        public string? cNombreECA { get; set; }
        public string? cDescEntidadFederativa { get; set; }
        public string? cDescMunicipio { get; set; }
        public int iNumeroTecnicos { get; set; }
        public int numeroProductores { get; set; }
        public int productoresConProblemas { get; set; }
        public int totalProblemas { get; set; }
        public string? problemas { get; set; }
        public int TotalRecords { get; set; }
    }

    // ========================================
    // NUEVOS DTOs PARA STORED PROCEDURES 2025
    // ========================================

    /// <summary>
    /// DTO para PRONAT_DIAGNOSTICO_General
    /// Vista general del sistema con métricas
    /// </summary>
    public class DiagnosticoGeneralDTO
    {
        // Campos retornados por el SP (prefijo 'i')
        public int iTotalProductores { get; set; }
        public int iProductoresActivos { get; set; }
        public int iProductoresActivosConTecnicoInactivo { get; set; }
        public int iProductoresActivosConTecnicoActivo { get; set; }
        public int iProductoresSinTecnico { get; set; }
        public int iProductoresSinECA { get; set; }
        public int iProductoresEnMultiplesECAs { get; set; }
        public int iProductoresSinPredio { get; set; }
        public int iProductoresMultiplesRelacionesActivas { get; set; }
        public int iProductoresECANoCoincideTecnico { get; set; }
        public int iTotalTecnicos { get; set; }
        public int iTecnicosConProblemas { get; set; }
        public int iTotalECAs { get; set; }
        public int iECAsConProblemas { get; set; }

        // Legacy properties for compatibility
        public int TotalProductores { get => iTotalProductores; set => iTotalProductores = value; }
        public int ProductoresActivos { get => iProductoresActivos; set => iProductoresActivos = value; }
        public int ProductoresActivosConTecnicoInactivo { get => iProductoresActivosConTecnicoInactivo; set => iProductoresActivosConTecnicoInactivo = value; }
        public int ProductoresActivosConTecnicoActivo { get => iProductoresActivosConTecnicoActivo; set => iProductoresActivosConTecnicoActivo = value; }
        public int ProductoresSinECA { get => iProductoresSinECA; set => iProductoresSinECA = value; }
        public int ProductoresSinTecnico { get => iProductoresSinTecnico; set => iProductoresSinTecnico = value; }
        public int ProductoresEnMultiplesECAs { get => iProductoresEnMultiplesECAs; set => iProductoresEnMultiplesECAs = value; }
        public int ProductoresSinPredio { get => iProductoresSinPredio; set => iProductoresSinPredio = value; }
        public int ProductoresMultiplesRelacionesActivas { get => iProductoresMultiplesRelacionesActivas; set => iProductoresMultiplesRelacionesActivas = value; }
        public int ProductoresECANoCoincideTecnico { get => iProductoresECANoCoincideTecnico; set => iProductoresECANoCoincideTecnico = value; }
        public int TotalTecnicos { get => iTotalTecnicos; set => iTotalTecnicos = value; }
        public int TecnicosConProblemas { get => iTecnicosConProblemas; set => iTecnicosConProblemas = value; }
        public int TotalECAs { get => iTotalECAs; set => iTotalECAs = value; }
        public int ECAsConProblemas { get => iECAsConProblemas; set => iECAsConProblemas = value; }
    }

    /// <summary>
    /// DTO para PRONAT_DIAGNOSTICO_Productores
    /// Lista de productores con problemas
    /// </summary>
    public class DiagnosticoProductorDTO
    {
        public int iCveProductor { get; set; }
        // Match SP: cNombreCompleto
        public string? cNombreCompleto { get; set; }
        // Legacy
        public string? NombreCompleto { get => cNombreCompleto; set => cNombreCompleto = value; }
        public string? cCURP { get; set; }
        public string? cDescEntidadFederativa { get; set; }
        public string? cDescMunicipio { get; set; }
        public string? cDescEstatusOperacion { get; set; }
        public int SinECA { get; set; }
        public int SinTecnico { get; set; }
        public int EnMultiplesECAs { get; set; }
        public int SinPredio { get; set; }
        public int MultiplesTecnicos { get; set; }
        public int ECANoCoincideTecnico { get; set; }
        public int TotalProblemas { get; set; }
        public string? Problemas { get; set; }
    }

    /// <summary>
    /// DTO para PRONAT_DIAGNOSTICO_Productores_CVE
    /// Detalle de un productor específico
    /// </summary>
    public class DiagnosticoProductorDetalleDTO
    {
        public int iCveProductor { get; set; }
        // Match SP: cNombreCompleto
        public string? cNombreCompleto { get; set; }
        // Legacy
        public string? NombreCompleto { get => cNombreCompleto; set => cNombreCompleto = value; }
        public string? cCURP { get; set; }
        public string? cDescEntidadFederativa { get; set; }
        public string? cDescMunicipio { get; set; }
        public string? cDescEstatusOperacion { get; set; }
        public int SinECA { get; set; }
        public int SinTecnico { get; set; }
        public int EnMultiplesECAs { get; set; }
        public int SinPredio { get; set; }
        public int MultiplesTecnicos { get; set; }
        public int ECANoCoincideTecnico { get; set; }
        public int TotalProblemas { get; set; }
        public string? ECAsAsignadas { get; set; }
        public string? TecnicosAsignados { get; set; }
        public string? Problemas { get; set; }
    }

    /// <summary>
    /// DTO para PRONAT_DIAGNOSTICO_Tecnicos
    /// Lista de técnicos con problemas
    /// </summary>
    public class DiagnosticoTecnicoDTO
    {
        public int iCveTecnico { get; set; }
        // Match SP: cNombreCompleto
        public string? cNombreCompleto { get; set; }
        // Legacy
        public string? NombreCompleto { get => cNombreCompleto; set => cNombreCompleto = value; }
        public string? cCURP { get; set; }
        public string? cEmail { get; set; }
        public string? cDescEntidadFederativa { get; set; }
        public string? cDescMunicipio { get; set; }
        // Campos según el SP (prefijo 'i')
        public int iNumeroECAs { get; set; }
        public int iNumeroProductores { get; set; }
        public int iProductoresConProblemas { get; set; }
        public int iProductoresECANoCoincide { get; set; }
        public int iTotalProblemas { get; set; }
        public string? Problemas { get; set; }

        // Legacy
        public int NumeroECAs { get => iNumeroECAs; set => iNumeroECAs = value; }
        public int NumeroProductores { get => iNumeroProductores; set => iNumeroProductores = value; }
        public int ProductoresConProblemas { get => iProductoresConProblemas; set => iProductoresConProblemas = value; }
        public int ProductoresECANoCoincide { get => iProductoresECANoCoincide; set => iProductoresECANoCoincide = value; }
        public int TotalProblemas { get => iTotalProblemas; set => iTotalProblemas = value; }
    }

    /// <summary>
    /// DTO para PRONAT_DIAGNOSTICO_Tecnicos_CVE
    /// Detalle de un técnico específico
    /// </summary>
    public class DiagnosticoTecnicoDetalleDTO
    {
        public int iCveTecnico { get; set; }
        // Match SP: cNombreCompleto
        public string? cNombreCompleto { get; set; }
        // Legacy
        public string? NombreCompleto { get => cNombreCompleto; set => cNombreCompleto = value; }
        public string? cCURP { get; set; }
        public string? cEmail { get; set; }
        public string? cDescEntidadFederativa { get; set; }
        public string? cDescMunicipio { get; set; }
        public int iNumeroECAs { get; set; }
        public int iNumeroProductores { get; set; }
        public int iProductoresConProblemas { get; set; }
        public int iProductoresECANoCoincide { get; set; }
        public int iTotalProblemas { get; set; }
        public string? cECAsAsignadas { get; set; }
        public string? Problemas { get; set; }

        // Legacy
        public int NumeroECAs { get => iNumeroECAs; set => iNumeroECAs = value; }
        public int NumeroProductores { get => iNumeroProductores; set => iNumeroProductores = value; }
        public int ProductoresConProblemas { get => iProductoresConProblemas; set => iProductoresConProblemas = value; }
        public int ProductoresECANoCoincide { get => iProductoresECANoCoincide; set => iProductoresECANoCoincide = value; }
        public int TotalProblemas { get => iTotalProblemas; set => iTotalProblemas = value; }
        public string? ECAsAsignadas { get => cECAsAsignadas; set => cECAsAsignadas = value; }
    }

    /// <summary>
    /// DTO para PRONAT_DIAGNOSTICO_Tecnicos_Detalle
    /// Productores con problemas de un técnico específico
    /// </summary>
    public class DiagnosticoTecnicoProductorDTO
    {
        public int iCveProductor { get; set; }
        public string? NombreCompleto { get; set; }
        public string? cCURP { get; set; }
        public string? cDescEntidadFederativa { get; set; }
        public string? cDescMunicipio { get; set; }
        public string? cDescEstatusOperacion { get; set; }
        public int SinECA { get; set; }
        public int SinTecnico { get; set; }
        public int EnMultiplesECAs { get; set; }
        public int SinPredio { get; set; }
        public int MultiplesTecnicos { get; set; }
        public int ECANoCoincideTecnico { get; set; }
        public int TotalProblemas { get; set; }
        public string? Problemas { get; set; }
    }

    /// <summary>
    /// DTO para PRONAT_DIAGNOSTICO_ECAs
    /// Lista de ECAs con problemas
    /// </summary>
    public class DiagnosticoECADTO
    {
        public int iCveECA { get; set; }
        public string? cCveECA_SADER { get; set; }
        public string? cNombreECA { get; set; }
        public string? cDescEntidadFederativa { get; set; }
        public string? cDescMunicipio { get; set; }
        // Campos devueltos por el SP (prefijo 'i')
        public int iNumeroTecnicos { get; set; }
        public int iNumeroProductores { get; set; }
        public int iProductoresSinTecnico { get; set; }
        public int iProductoresTecnicoNoCoincide { get; set; }
        public int iTotalProblemas { get; set; }
        public string? Problemas { get; set; }

        // Legacy
        // Legacy mappings
        public int NumeroProductores { get => iNumeroProductores; set => iNumeroProductores = value; }
        public int ProductoresConProblemas { get => iProductoresTecnicoNoCoincide; set => iProductoresTecnicoNoCoincide = value; }
        public int ProductoresSinTecnico { get => iProductoresSinTecnico; set => iProductoresSinTecnico = value; }
        public int ProductoresECANoCoincideTecnico { get => iProductoresTecnicoNoCoincide; set => iProductoresTecnicoNoCoincide = value; }
        public int TotalProblemas { get => iTotalProblemas; set => iTotalProblemas = value; }
    }

    /// <summary>
    /// DTO para PRONAT_DIAGNOSTICO_ECAs_CVE
    /// Detalle de una ECA específica
    /// </summary>
    public class DiagnosticoECADetalleDTO
    {
        public int iCveECA { get; set; }
        public string? cCveECA_SADER { get; set; }
        public string? cNombreECA { get; set; }
        public string? cDescEntidadFederativa { get; set; }
        public string? cDescMunicipio { get; set; }
        public int iNumeroTecnicos { get; set; }
        public int iNumeroProductores { get; set; }
        public int iProductoresSinTecnico { get; set; }
        public int iProductoresTecnicoNoCoincide { get; set; }
        public int iTotalProblemas { get; set; }
        public string? cTecnicosAsignados { get; set; }
        public string? Problemas { get; set; }

        // Legacy
        // Legacy mappings
        public int NumeroTecnicos { get => iNumeroTecnicos; set => iNumeroTecnicos = value; }
        public int NumeroProductores { get => iNumeroProductores; set => iNumeroProductores = value; }
        public int ProductoresConProblemas { get => iProductoresTecnicoNoCoincide; set => iProductoresTecnicoNoCoincide = value; }
        public int ProductoresSinTecnico { get => iProductoresSinTecnico; set => iProductoresSinTecnico = value; }
        public int ProductoresECANoCoincideTecnico { get => iProductoresTecnicoNoCoincide; set => iProductoresTecnicoNoCoincide = value; }
        public int TotalProblemas { get => iTotalProblemas; set => iTotalProblemas = value; }
        public string? TecnicosAsignados { get => cTecnicosAsignados; set => cTecnicosAsignados = value; }
    }

    /// <summary>
    /// DTO para PRONAT_DIAGNOSTICO_ECAs_Detalle
    /// Productores con problemas de una ECA específica
    /// </summary>
    public class DiagnosticoECAProductorDTO
    {
        public int iCveProductor { get; set; }
        // Match SP: cNombreCompleto
        public string? cNombreCompleto { get; set; }
        // Legacy
        public string? NombreCompleto { get => cNombreCompleto; set => cNombreCompleto = value; }
        public string? cCURP { get; set; }
        // Match SP: cTipoProblema
        public string? cTipoProblema { get; set; }
        public string? cDescEntidadFederativa { get; set; }
        public string? cDescMunicipio { get; set; }
        public string? cDescEstatusOperacion { get; set; }
        public int SinECA { get; set; }
        public int SinTecnico { get; set; }
        public int EnMultiplesECAs { get; set; }
        public int SinPredio { get; set; }
        public int MultiplesTecnicos { get; set; }
        public int ECANoCoincideTecnico { get; set; }
        public int TotalProblemas { get; set; }
        public string? Problemas { get; set; }
    }

    // ========================================
    // DTOs LEGACY (mantener para compatibilidad)
    // ========================================

    /// <summary>
    /// DTO legacy para compatibilidad con UI existente
    /// </summary>
    public class DiagnosticoSistemaDTO
    {
        public int TotalProductores { get; set; }
        public int ProductoresActivos { get; set; }
        // Nuevo campo legacy para compatibilidad UI
        public int ProductoresActivosConTecnicoInactivo { get; set; }
        // Nuevo campo legacy: productores activos con técnico activo
        public int ProductoresActivosConTecnicoActivo { get; set; }
        public int ProductoresSinECA { get; set; }
        public int ProductoresSinTecnico { get; set; }
        public int ProductoresEnMultiplesECAs { get; set; }
        public int ProductoresSinPredio { get; set; }
        public int ProductoresMultiplesRelacionesActivas { get; set; }
        public int ProductoresECANoCoincideTecnico { get; set; }
    }

    // DTOs auxiliares (legacy - mantener para compatibilidad)
    public class ProductorECAResumenDTO
    {
        public int iCveProductor { get; set; }
        public string? cNombreCompleto { get; set; }
        public bool bActivo { get; set; }
        public DateTime? dFechaInicio { get; set; }
        public DateTime? dFechaBaja { get; set; }
        public bool bTieneTecnico { get; set; }
        public string? cNombreTecnico { get; set; }
    }

    public class TecnicoECAResumenDTO
    {
        public int iCveTecnico { get; set; }
        public string? cNombreCompleto { get; set; }
        public bool bActivo { get; set; }
        public int NumeroProductores { get; set; }
    }

    public class ECATecnicoResumenDTO
    {
        public int iCveECA { get; set; }
        public string? cNombreECA { get; set; }
        public bool bActivo { get; set; }
        public int NumeroProductores { get; set; }
        public bool bCoincideConProductores { get; set; }
    }

    public class ProductorTecnicoResumenDTO
    {
        public int iCveProductor { get; set; }
        public string? cNombreCompleto { get; set; }
        public bool bActivo { get; set; }
        public int? iCveECA { get; set; }
        public string? cNombreECA { get; set; }
        public bool bECACoincide { get; set; }
    }

    /// <summary>
    /// DTO para asignación rápida de productor a ECA
    /// </summary>
    public class AsignacionRapidaECADTO
    {
        public int iCveProductor { get; set; }
        public string cTextoECA { get; set; } = string.Empty; // Puede ser ID o nombre
        public int iCveUsuario { get; set; }
    }

    // ========== DTOs para respuestas con múltiples resultsets ==========

    /// <summary>
    /// Respuesta completa para detalle de técnico (2 resultsets del SP)
    /// </summary>
    public class DetalleTecnicoCompletoDTO
    {
        public DiagnosticoTecnicoDTO? Tecnico { get; set; }
        public List<ProductorTecnicoProblemaDTO>? Productores { get; set; }
    }

    /// <summary>
    /// DTO para productores con problema de un técnico específico
    /// </summary>
    public class ProductorTecnicoProblemaDTO
    {
        public int iCveProductor { get; set; }
        // Match SP: cNombreCompleto
        public string? cNombreCompleto { get; set; }
        // Legacy
        public string? NombreCompleto { get => cNombreCompleto; set => cNombreCompleto = value; }
        public string? cCURP { get; set; }
        // Campos exactamente como devuelve el SP
        public string? cECAProductor { get; set; }
        public string? cECAsTecnico { get; set; }
        public string? cTipoProblema { get; set; }

        // Legacy: mantener propiedades sin prefijo mapeando a las nuevas
        public string? ECAProductor { get => cECAProductor; set => cECAProductor = value; }
        public string? ECAsTecnico { get => cECAsTecnico; set => cECAsTecnico = value; }
        public string? TipoProblema { get => cTipoProblema; set => cTipoProblema = value; }
    }

    /// <summary>
    /// Respuesta completa para detalle de ECA (2 resultsets del SP)
    /// </summary>
    public class DetalleECACompletoDTO
    {
        public DiagnosticoECADTO? ECA { get; set; }
        public List<ProductorECAProblemaDTO>? Productores { get; set; }
    }

    /// <summary>
    /// DTO para productores con problema de una ECA específica
    /// </summary>
    public class ProductorECAProblemaDTO
    {
        public int iCveProductor { get; set; }
        // Match SP: cNombreCompleto
        public string? cNombreCompleto { get; set; }
        // Legacy
        public string? NombreCompleto { get => cNombreCompleto; set => cNombreCompleto = value; }
        public string? cCURP { get; set; }
        // Match SP: cTipoProblema
        public string? cTipoProblema { get; set; }

        // Legacy names
        public string? TecnicoAsignado { get; set; }
        public string? TipoProblema { get => cTipoProblema; set => cTipoProblema = value; }
    }
}
