using PRONAT.DTO;
using PRONAT.DTO.Instrumentos;
using PRONAT.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DAL.Repositorios.Contrato
{
    public interface IInstrumentoRepository
    {
        Task<PRONAT_InstrumentoLeche> ObtenerInstrumentoLeche(long iIdInstrumentoLeche);
        Task<bool> ActualizarInstrumentoLeche(PRONAT_InstrumentoLeche item);
        Task<bool> EliminarPracticaInstrumentoLeche(List<PRONAT_InstrumentoLechePracticasDTO> practicas, long idInstrumento);
        Task<bool> ActualizarPracticaInstrumentoLeche(PRONAT_InstrumentoLechePracticas item);

        Task<bool> ActualizarCausaDesecho(List<PRONAT_InstrumentoLecheCausaDesechoDTO> causasDesecho);
        Task<bool> ActualizarDiagnosticoMastitis(List<PRONAT_InstrumentoLecheDiagnosticoMastitisDTO> diagnosticosMastitis);
        Task<bool> ActualizarEnfermedadTrastorno(List<PRONAT_InstrumentoLecheEnfermedadTrastornoDTO> enfermedadesTrastornos);
        Task<bool> ActualizarInfraestructura(List<PRONAT_InstrumentoLecheInfraestructuraDTO> infraestructuras);
        Task<bool> ActualizarProducto(List<PRONAT_InstrumentoLecheProductoDTO> productos);
        Task<bool> ActualizarTipoRegistro(List<PRONAT_InstrumentoLecheTipoRegistroDTO> tiposRegistro);
        Task<bool> ActualizarTipoSuplementacion(List<PRONAT_InstrumentoLecheTipoSuplementacionDTO> tiposSuplementacion);
        Task<bool> ActualizarPracticaOrdena(List<PRONAT_InstrumentoLechePracticaOrdenaDTO> practicasOrdena);



        Task<bool> ActualizarInstrumentoMaiz(PRONAT_InstrumentoMaizDTO item);
        Task<bool> ActualizarPracticaInstrumentoMaiz(PRONAT_EtapaPractica item);
        Task<PRONAT_InstrumentoMaiz> ObtenerInstrumentoMaiz(long iIdIntrumentoMaiz);
        Task<bool> ActualizarTipoSiniestro(List<PRONAT_InstrumentoMaizTiposSiniestroDTO> tiposSiniestro);
        Task<bool> EliminarPracticaInstrumentoMaiz(List<PRONAT_EtapaPracticaDTO> practicas, long idInstrumento);
        Task<bool> ActualizarGastosEtapaMaiz(PRONAT_GastosEtapaMaiz gasto);


        Task<bool> ActualizarInstrumentoFrijol(PRONAT_InstrumentoFrijol item);
        Task<PRONAT_InstrumentoFrijol> ObtenerInstrumentoFrijol(long iIdIntrumentoFrijol);
        Task<bool> EliminarPracticaInstrumentoFrijol(List<PRONAT_EtapaPracticaFrijolDTO> practicas, long idInstrumento);
        Task<bool> ActualizarPracticaInstrumentoFrijol(PRONAT_EtapaPracticaFrijol item);
        Task<bool> ActualizarTipoSiniestroFrijol(List<PRONAT_InstrumentoFrijolTiposSiniestroDTO> tiposSiniestro);
        Task<bool> ActualizarGastosEtapaFrijol(PRONAT_GastosEtapaFrijol gasto);

        // Nuevos métodos para gestión de instrumentos de programación
        Task<int> CrearInstrumentoProgramacion(CrearInstrumentoProgramacionDTO item);
        Task<bool> ActualizarEstadoInstrumento(ActualizarEstadoInstrumentoDTO item);
        Task<object> ListarInstrumentosProgramacion(int? iCveCultivoSistema, int? iAnio, bool bSoloActivos);
        Task<List<InstrumentoAsignadoDTO>> ConsultarInstrumentosAsignados(FiltroInstrumentosAsignadosDTO filtro);
        Task<List<InstrumentoAsignacionDetalleDTO>> ObtenerDetalleAsignacionesInstrumento(int iCveInstrumentoProgramacion, int? iCveCatEstatusAsignacion);
        Task<bool> InstrumentoCompletado(long iCveInstrumentoAsignacion);
        Task<bool> ActualizarInstrumentoProgramacion(ActualizarInstrumentoProgramacionDTO item);


        Task<PRONAT_InstrumentoMiel> ObtenerInstrumentoMiel(long iIdIntrumentoMiel);
        Task<bool> ActualizarInstrumentoMiel(PRONAT_InstrumentoMiel item);
        Task<bool> ActualizarInstrumentoMielApis(PRONAT_InstrumentoMiel_Apis item);
        Task<bool> ActualizarInstrumentoMielMeliponina(PRONAT_InstrumentoMiel_Meliponina item);
        Task<bool> ActualizarServiciosMiel(List<PRONAT_InstrumentoMielServiciosDTO> servicios);
        Task<bool> ActualizarProductosMiel(List<PRONAT_InstrumentoMielProductosDTO> productos);
        Task<bool> ActualizarTratamientoDentroMeliponina(List<PRONAT_InstrMielMeliTratDentroDTO> tratDentro);
        Task<bool> ActualizarTratamientoFueraMeliponina(List<PRONAT_InstrMielMeliTratFueraDTO> tratFuera);
        Task<bool> ActualizarTratamientoDentroApis(List<PRONAT_InstrMielApisTratDentroDTO> tratDentro);
        Task<bool> ActualizarTratamientoFueraApis(List<PRONAT_InstrMielApisTratFueraDTO> tratFuera);
        Task<bool> ActualizarMaterialesMielApi(List<PRONAT_InstrumentoMielApisMaterialAhumadorDTO> materiales);
        Task<bool> ActualizarPracticasMielApi(List<PRONAT_InstrumentoMielApisPracticasAgroecologicasDTO> practicas);
        Task<bool> ActualizarPracticasMielMeliponina(List<PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicasDTO> practicas);
        Task<bool> EliminarEspeciesInstrumentoMielMeliponiona(List<PRONAT_InstrumentoMielMeliponinaEspecieDTO> especies, long idInstrumento);
        Task<bool> ActualizarEspecieInstrumentoMielMeliponina(PRONAT_InstrumentoMielMeliponinaEspecie item);

        // Métodos para gestión de asignaciones de instrumentos
        Task<ValidarInstrumentoHijosResponseDTO> ValidarInstrumentoTieneHijos(ValidarInstrumentoHijosDTO item);
        Task<bool> EliminarInstrumentoFisico(EliminarInstrumentoDTO item);
        Task<bool> CancelarInstrumento(CancelarInstrumentoDTO item);
    }
}
