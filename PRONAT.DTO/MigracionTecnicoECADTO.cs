namespace PRONAT.DTO
{
    /// <summary>
    /// DTO para diagnóstico de productores con problemas de relaciones
    /// </summary>
    public class DiagnosticoProductorRelacionDTO
    {
        public int iCveProductor { get; set; }
        public string? NombreProductor { get; set; }
        public string? CURPProductor { get; set; }
        public int? iCveTecnico { get; set; }
        public string? NombreTecnico { get; set; }
        public int? EstatusTecnico { get; set; }
        public bool TecnicoActivo { get; set; }
        public int? iCveECA { get; set; }
        public string? ClaveECA { get; set; }
        public int? EstatusECA { get; set; }
        public int? TecnicoECA { get; set; }
        public string? NombreTecnicoECA { get; set; }
        public int TipoProblema { get; set; }
        public string? DescripcionProblema { get; set; }
        public int Prioridad { get; set; }
        public string? Estado { get; set; }
        public string? Municipio { get; set; }
        public int TotalRecords { get; set; }
    }

    /// <summary>
    /// DTO para KPIs de problemas en productores
    /// </summary>
    public class DiagnosticoProductorKPIsDTO
    {
        public int ProductoresSinTecnico { get; set; }
        public int ProductoresSinECA { get; set; }
        public int ProductoresConTecnicoInactivo { get; set; }
        public int ProductoresECASinTecnico { get; set; }
        public int ProductoresDesvinculados { get; set; }
        public int TotalProductoresActivos { get; set; }
    }

    /// <summary>
    /// DTO para migración de ECA
    /// </summary>
    public class MigrarECADTO
    {
        public int iCveECA { get; set; }
        public int iCveTecnicoOrigen { get; set; }
        public int iCveTecnicoDestino { get; set; }
        public int iCveUsuarioActualiza { get; set; }
        public string? cComentario { get; set; }
    }

    /// <summary>
    /// DTO para migración de productor individual
    /// </summary>
    public class MigrarProductorDTO
    {
        public int iCveProductor { get; set; }
        public int iCveTecnicoOrigen { get; set; }
        public int iCveTecnicoDestino { get; set; }
        public int iCveECADestino { get; set; }
        public int iCveUsuarioActualiza { get; set; }
        public string? cComentario { get; set; }
    }

    /// <summary>
    /// DTO para migración masiva de productores sin ECA
    /// </summary>
    public class MigrarProductoresMasivoDTO
    {
        public int iCveTecnico { get; set; }
        public int iCveECADestino { get; set; }
        public int iCveUsuarioActualiza { get; set; }
        public string? cComentario { get; set; }
    }

    /// <summary>
    /// DTO para validación de baja de técnico
    /// </summary>
    public class ValidacionBajaTecnicoDTO
    {
        public int iCveTecnico { get; set; }
        public string? NombreTecnico { get; set; }
        public int TotalECAs { get; set; }
        public int TotalProductores { get; set; }
        public int ProductoresConECA { get; set; }
        public int ProductoresSinECA { get; set; }
        public bool PuedeDarseDeBaja { get; set; }
    }

    /// <summary>
    /// DTO para dar de baja técnico
    /// </summary>
    public class DarDeBajaTecnicoDTO
    {
        public int iCveTecnico { get; set; }
        public int iCveUsuarioActualiza { get; set; }
        public string? cMotivoBaja { get; set; }
    }

    /// <summary>
    /// DTO para técnico activo (dropdown)
    /// </summary>
    public class TecnicoActivoDTO
    {
        public int iCveTecnico { get; set; }
        public string? NombreCompleto { get; set; }
        public string? cCURP { get; set; }
        public string? Entidad { get; set; }
        public int TotalECAs { get; set; }
        public int TotalProductores { get; set; }
    }

    /// <summary>
    /// DTO para ECA de un técnico (dropdown)
    /// </summary>
    public class ECADelTecnicoDTO
    {
        public int iCveECA { get; set; }
        public string? cClaveECA { get; set; }
        public string? cNombreECA { get; set; }
        public int TotalProductores { get; set; }
        public string? cNombreCultivo { get; set; }
    }

    /// <summary>
    /// DTO para resultado de operación de migración
    /// </summary>
    public class ResultadoMigracionDTO
    {
        public bool Exitoso { get; set; }
        public int ProductoresMigrados { get; set; }
        public string? Mensaje { get; set; }
    }

    /// <summary>
    /// DTO para productores sin ECA de un técnico
    /// </summary>
    public class ProductorSinECADTO
    {
        public int iCveProductor { get; set; }
        public string? NombreProductor { get; set; }
        public string? cCURP { get; set; }
        public string? cNombreEntidad { get; set; }
        public string? cNombreMunicipio { get; set; }
        public string? cNombreCultivo { get; set; }
        public DateTime? dFechaCreacion { get; set; }
        public int TotalRecords { get; set; }
    }

    /// <summary>
    /// DTO para bitácora de migraciones
    /// </summary>
    public class BitacoraMigracionDTO
    {
        public int iCveBitacora { get; set; }
        public string? cTipoMigracion { get; set; }
        public int? iCveProductor { get; set; }
        public string? NombreProductor { get; set; }
        public int? iCveECA { get; set; }
        public string? cClaveECA { get; set; }
        public int? iCveTecnicoOrigen { get; set; }
        public string? NombreTecnicoOrigen { get; set; }
        public int? iCveTecnicoDestino { get; set; }
        public string? NombreTecnicoDestino { get; set; }
        public int? iECADestino { get; set; }
        public string? ClaveECADestino { get; set; }
        public int? iProductoresMigrados { get; set; }
        public string? cComentario { get; set; }
        public DateTime dFechaMigracion { get; set; }
        public int iCveUsuario { get; set; }
        public string? cNombreUsuario { get; set; }
        public int TotalRecords { get; set; }
    }

    /// <summary>
    /// DTO para detalle de ECA
    /// </summary>
    public class DetalleECADTO
    {
        public int iCveECA { get; set; }
        public string? cClaveECA { get; set; }
        public string? cNombreECA { get; set; }
        public int? iCveCultivo { get; set; }
        public string? cNombreCultivo { get; set; }
        public int? iCveEntidadFederativa { get; set; }
        public string? cNombreEntidad { get; set; }
        public int? iCveMunicipio { get; set; }
        public string? cNombreMunicipio { get; set; }
        public int? iCveEstatusOperacion { get; set; }
        public int? iCveTecnico { get; set; }
        public string? NombreTecnico { get; set; }
        public int TotalProductores { get; set; }
    }

    /// <summary>
    /// DTO para productor de una ECA (para vista previa)
    /// </summary>
    public class ProductorDeECADTO
    {
        public int iCveProductor { get; set; }
        public string? NombreProductor { get; set; }
        public string? cCURP { get; set; }
        public string? cNombreEntidad { get; set; }
        public string? cNombreMunicipio { get; set; }
    }

    /// <summary>
    /// Request para diagnóstico con paginación
    /// </summary>
    public class DiagnosticoProductorRequestDTO
    {
        public int? iCveEntidadFederativa { get; set; }
        public int? iTipoProblema { get; set; }
        public string? cFiltroProductor { get; set; }
        public string? cFiltroTecnico { get; set; }
        public string? cFiltroECA { get; set; }
        public int iStartRow { get; set; } = 0;
        public int iPageSize { get; set; } = 50;
        public string? cCampoOrden { get; set; }
        public bool bOrdenAscendente { get; set; } = true;
    }

    /// <summary>
    /// DTO para corrección de productor sin técnico
    /// </summary>
    public class CorregirProductorSinTecnicoDTO
    {
        public int iCveProductor { get; set; }
        public int? iCveTecnicoDestino { get; set; } // NULL = autodetectar desde ECA
        public int iCveUsuarioActualiza { get; set; }
        public string? cComentario { get; set; }
    }

    /// <summary>
    /// DTO para corrección de productor desvinculado
    /// </summary>
    public class CorregirProductorDesvinculadoDTO
    {
        public int iCveProductor { get; set; }
        public int iCveUsuarioActualiza { get; set; }
        public string? cComentario { get; set; }
    }

    /// <summary>
    /// DTO para validar y dar de baja ECA
    /// </summary>
    public class ValidarYDarDeBajaECADTO
    {
        public int iCveECA { get; set; }
        public string? cAccionProductores { get; set; } // 'DAR_DE_BAJA' o 'MIGRAR'
        public int? iCveTecnicoDestino { get; set; }
        public int? iCveECADestino { get; set; }
        public int iCveUsuarioActualiza { get; set; }
        public string? cMotivoBaja { get; set; }
    }

    /// <summary>
    /// DTO para validación de baja de productor
    /// </summary>
    public class ValidacionBajaProductorDTO
    {
        public int iCveProductor { get; set; }
        public string? NombreProductor { get; set; }
        public string? cCURP { get; set; }
        public int iCveEstatusOperacion { get; set; }
        public int? iCveTecnico { get; set; }
        public string? NombreTecnico { get; set; }
        public int? iCveECA { get; set; }
        public string? cClaveECA { get; set; }
        public string? cNombreECA { get; set; }
        public bool TieneRelacionTecnico { get; set; }
        public bool TieneRelacionECA { get; set; }
        public bool TieneRelacionesActivas { get; set; }
    }

    /// <summary>
    /// DTO para dar de baja productor
    /// </summary>
    public class DarDeBajaProductorDTO
    {
        public int iCveProductor { get; set; }
        public int iCveUsuarioActualiza { get; set; }
        public string? cMotivoBaja { get; set; }
    }

    /// <summary>
    /// DTO para resultado de baja de ECA
    /// </summary>
    public class ResultadoBajaECADTO
    {
        public bool Exitoso { get; set; }
        public int ProductoresAfectados { get; set; }
        public string? Mensaje { get; set; }
    }
}
