using System;

namespace PRONAT.DTO
{
    public class SP_PRONAT_ProductoresConAsignacion_DetalleDTO
    {
        // Datos del Técnico
        public int? iCveTecnico { get; set; }
        public string? cNombreTecnico { get; set; }
        public string? cCURPTecnico { get; set; }

        // Datos del Productor
        public int? iCveProductor { get; set; }
        public string? cNombreProductor { get; set; }
        public string? cCURPProductor { get; set; }

        // Cultivo del Productor (lo que tiene registrado)
        public int? iCveCultivoSistemaProductor { get; set; }
        public string? cDescCultivoSistemaProductor { get; set; }
        public int? iCveCategoriaCultivoProductor { get; set; }
        public string? cDescCategoriaCultivoProductor { get; set; }

        // Ubicación
        public string? cEstado { get; set; }
        public string? cMunicipio { get; set; }

        // Estatus de Asignación (desde PRONAT_InstrumentoAsignacion)
        public int? iCveCatEstatusAsignacion { get; set; }
        public string? cDescEstatusAsignacion { get; set; }

        // Datos básicos de asignación
        public string? cEstatusAsignacion { get; set; }
        public int? iCveCicloAsignacion { get; set; }
        public int? iAnioCiclo { get; set; }
        public int? iMesCiclo { get; set; }

        // Cultivo del Instrumento Asignado (puede ser diferente al del productor)
        public int iCveCultivoSistema { get; set; }
        public string? cDescCultivoSistema { get; set; }
        public string? cDescCategoriaCultivo { get; set; }

        // Datos del Instrumento
        public long iIdInstrumento { get; set; }
        public long iCveInstrumentoAsignacion { get; set; }

        // Subtipo de Miel
        public int? iIdProductoSubTipo { get; set; }
        public string? cDescProductoSubTipo { get; set; }
        public int tipoSistema { get; set; }
    }
}
