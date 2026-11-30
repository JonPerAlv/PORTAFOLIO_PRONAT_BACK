using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Win32;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DAL.Repositorios;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using PRONAT.DTO.Instrumentos;
using PRONAT.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.BLL.Servicios
{
    public class InstrumentoService : IInstrumentoService
    {
        private readonly IInstrumentoRepository _instrumentoRepository;
        private readonly IPRONAT_Repository _iPRONAT_Repository;
        private readonly IGenericRepository<PRONAT_InstrumentoAsignacion> _instrumentoAsignacion_Repository;
        private readonly IMapper _mapper;
        private readonly ICatalogosService _iCatalogosService;

        public InstrumentoService(IInstrumentoRepository instrumentoRepository, IMapper mapper,
            IPRONAT_Repository iPRONAT_Repository, IGenericRepository<PRONAT_InstrumentoAsignacion> instrumentoAsignacion_Repository, ICatalogosService iCatalogosService)
        {
            _instrumentoRepository = instrumentoRepository;
            _mapper = mapper;
            _iPRONAT_Repository = iPRONAT_Repository;
            _instrumentoAsignacion_Repository = instrumentoAsignacion_Repository;
            _iCatalogosService = iCatalogosService;
        }
        public async Task<bool> ActualizarInstrumentoMaiz(PRONAT_InstrumentoMaizDTO item, long iCveInstrumentoAsignacion)
        {
            //Actrualiuzar datos del instrumento
            await _instrumentoRepository.ActualizarInstrumentoMaiz(item);

            // Actualizar el estatus de la asignación a 2 (En Proceso) si no está completado
            var asignacion = await _instrumentoAsignacion_Repository.Obtener(a => a.iIdInstrumento == item.iIdIntrumentoMaiz && a.iCveInstrumentoAsignacion == iCveInstrumentoAsignacion);
            if (asignacion != null && asignacion.iCveCatEstatusAsignacion != 3 && asignacion.iCveCatEstatusAsignacion != 4)
            {
                asignacion.iCveCatEstatusAsignacion = 2; // 2 = En Proceso
                asignacion.dFechaUltimaActualizacion = DateTime.Now;
                await _instrumentoAsignacion_Repository.Editar(asignacion);
            }

            //var instMaizBD = _mapper.Map<PRONAT_InstrumentoMaiz>(item);
            await InstrumentoMaizCompletado(item, iCveInstrumentoAsignacion);

            //Eliminar practicas
            await _instrumentoRepository.EliminarPracticaInstrumentoMaiz(item.PRONAT_EtapaPractica, item.iIdIntrumentoMaiz);

            //Actualizar practicas
            foreach (PRONAT_EtapaPracticaDTO prcatica in item.PRONAT_EtapaPractica)
            {
                var practicaDb = _mapper.Map<PRONAT_EtapaPractica>(prcatica);
                await _instrumentoRepository.ActualizarPracticaInstrumentoMaiz(practicaDb);
            }

            //Actualziar tipo de siniestros
            if (item.PRONAT_InstrumentoMaizTiposSiniestro != null)
            {
                await _instrumentoRepository.ActualizarTipoSiniestro(item.PRONAT_InstrumentoMaizTiposSiniestro);
            }

            //Actualizar gastos por etapa
            if (item.PRONAT_GastosEtapaMaiz != null)
            {
                foreach (PRONAT_GastosEtapaMaizDTO gasto in item.PRONAT_GastosEtapaMaiz)
                {
                    var gastoDb = _mapper.Map<PRONAT_GastosEtapaMaiz>(gasto);
                    await _instrumentoRepository.ActualizarGastosEtapaMaiz(gastoDb);
                }

            }


            return true;
        }
        public async Task<InstrumentoMaizDatosGenerales> ObtenerInstrumentoMaiz(long iIdIntrumentoMaiz, long iCveInstrumentoAsignacion)
        {
            InstrumentoMaizDatosGenerales instrumento = new InstrumentoMaizDatosGenerales();
            var datosAsignacion = await _instrumentoAsignacion_Repository.Obtener(a => a.iIdInstrumento == iIdIntrumentoMaiz && a.iCveInstrumentoAsignacion == iCveInstrumentoAsignacion);
            var datosInstrumento = await _iPRONAT_Repository.DatosGeneralesInstrumento(datosAsignacion.iCveTecnicoSnapshot, datosAsignacion.iCveProductor, datosAsignacion.iCveEcaSnapshot, datosAsignacion.iCvePredioSnapshot);
            datosInstrumento.iCveCatEstatusAsignacion = datosAsignacion.iCveCatEstatusAsignacion;
            var result = await _instrumentoRepository.ObtenerInstrumentoMaiz(iIdIntrumentoMaiz);
            instrumento.InstrumentoMaiz = _mapper.Map<PRONAT_InstrumentoMaizDTO>(result);
            instrumento.DatosInstrumento = datosInstrumento;
            if (instrumento.InstrumentoMaiz.PRONAT_InstrumentoMaizTiposSiniestro != null)
            {
                instrumento.InstrumentoMaiz.iIdTipoSiniestro = instrumento.InstrumentoMaiz.PRONAT_InstrumentoMaizTiposSiniestro.Select(t => t.iIdTipoSiniestro).ToList();
            }

            return instrumento;
        }
        public async Task<bool> InstrumentoMaizCompletado(PRONAT_InstrumentoMaizDTO maizDto, long iCveInstrumentoAsignacion)
        {
            var instMaizBD = _mapper.Map<PRONAT_InstrumentoMaizBaseDTO>(maizDto);

            //Validar que el registro este completamente lleno.
            var todosTienenValor = instMaizBD.GetType().GetProperties().All(p => p.GetValue(instMaizBD) != null);

            //Validar los gastos por etapa
            var todosGastosTienenValor = false;
            if (maizDto.PRONAT_GastosEtapaMaiz != null)
            {
                //Obtener las etapas del instrumento
                var etapasMaiz = await _iCatalogosService.Leer_Lista_PRONAT_CatEtapa();
                if (maizDto.PRONAT_GastosEtapaMaiz.Count() == etapasMaiz.Count())
                    todosGastosTienenValor = true;
            }

            return true;
        }


        public async Task<bool> ActualizarInstrumentoLeche(PRONAT_InstrumentoLecheDTO item, long iCveInstrumentoAsignacion)
        {
            var intLecheBD = _mapper.Map<PRONAT_InstrumentoLeche>(item);
            await _instrumentoRepository.ActualizarInstrumentoLeche(intLecheBD);

            // Actualizar el estatus de la asignación a 2 (En Proceso) si no está completado
            var asignacionLeche = await _instrumentoAsignacion_Repository.Obtener(a => a.iIdInstrumento == item.iIdInstrumentoLeche && a.iCveInstrumentoAsignacion == iCveInstrumentoAsignacion);
            if (asignacionLeche != null && asignacionLeche.iCveCatEstatusAsignacion != 3 && asignacionLeche.iCveCatEstatusAsignacion != 4)
            {
                asignacionLeche.iCveCatEstatusAsignacion = 2; // En Proceso
                asignacionLeche.dFechaUltimaActualizacion = DateTime.Now;
                await _instrumentoAsignacion_Repository.Editar(asignacionLeche);
            }

            //Eliminar practicas
            await _instrumentoRepository.EliminarPracticaInstrumentoLeche(item.PRONAT_InstrumentoLechePracticas, item.iIdInstrumentoLeche);

            //Actualizar practicas
            foreach (PRONAT_InstrumentoLechePracticasDTO prcatica in item.PRONAT_InstrumentoLechePracticas)
            {
                var practicaDb = _mapper.Map<PRONAT_InstrumentoLechePracticas>(prcatica);
                await _instrumentoRepository.ActualizarPracticaInstrumentoLeche(practicaDb);
            }

            //Actualizar CausaDesecho
            if (item.PRONAT_InstrumentoLecheCausaDesecho != null && item.PRONAT_InstrumentoLecheCausaDesecho.Count() > 0)
            {
                await _instrumentoRepository.ActualizarCausaDesecho(item.PRONAT_InstrumentoLecheCausaDesecho);
            }

            //Actualizar DiagnosticoMastitis
            if (item.PRONAT_InstrumentoLecheDiagnosticoMastitis != null && item.PRONAT_InstrumentoLecheDiagnosticoMastitis.Count() > 0)
            {
                await _instrumentoRepository.ActualizarDiagnosticoMastitis(item.PRONAT_InstrumentoLecheDiagnosticoMastitis);
            }

            //Actualizar EnfermedadTrastorno
            if (item.PRONAT_InstrumentoLecheEnfermedadTrastorno != null && item.PRONAT_InstrumentoLecheEnfermedadTrastorno.Count() > 0)
            {
                await _instrumentoRepository.ActualizarEnfermedadTrastorno(item.PRONAT_InstrumentoLecheEnfermedadTrastorno);
            }

            //Actualizar Infraestructura
            if (item.PRONAT_InstrumentoLecheInfraestructura != null && item.PRONAT_InstrumentoLecheInfraestructura.Count() > 0)
            {
                await _instrumentoRepository.ActualizarInfraestructura(item.PRONAT_InstrumentoLecheInfraestructura);
            }

            //Actualizar Producto
            if (item.PRONAT_InstrumentoLecheProducto != null && item.PRONAT_InstrumentoLecheProducto.Count() > 0)
            {
                await _instrumentoRepository.ActualizarProducto(item.PRONAT_InstrumentoLecheProducto);
            }

            //Actualizar TipoRegistro
            if (item.PRONAT_InstrumentoLecheTipoRegistro != null && item.PRONAT_InstrumentoLecheTipoRegistro.Count() > 0)
            {
                await _instrumentoRepository.ActualizarTipoRegistro(item.PRONAT_InstrumentoLecheTipoRegistro);
            }

            //Actualizar TipoSuplementacion
            if (item.PRONAT_InstrumentoLecheTipoSuplementacion != null && item.PRONAT_InstrumentoLecheTipoSuplementacion.Count() > 0)
            {
                await _instrumentoRepository.ActualizarTipoSuplementacion(item.PRONAT_InstrumentoLecheTipoSuplementacion);
            }

            //Actualizar PracticaOrdena
            if (item.PRONAT_InstrumentoLechePracticaOrdena != null && item.PRONAT_InstrumentoLechePracticaOrdena.Count() > 0)
            {
                await _instrumentoRepository.ActualizarPracticaOrdena(item.PRONAT_InstrumentoLechePracticaOrdena);
            }


            return true;
        }
        public async Task<InstrumentoLecheDatosGenerales> ObtenerInstrumentoLeche(long iIdIntrumentoLeche, long iCveInstrumentoAsignacion)
        {
            InstrumentoLecheDatosGenerales instrumento = new InstrumentoLecheDatosGenerales();
            var datosAsignacion = await _instrumentoAsignacion_Repository.Obtener(a => a.iIdInstrumento == iIdIntrumentoLeche && a.iCveInstrumentoAsignacion == iCveInstrumentoAsignacion);
            var datosInstrumento = await _iPRONAT_Repository.DatosGeneralesInstrumento(datosAsignacion.iCveTecnicoSnapshot, datosAsignacion.iCveProductor, datosAsignacion.iCveEcaSnapshot, datosAsignacion.iCvePredioSnapshot);
            var result = await _instrumentoRepository.ObtenerInstrumentoLeche(iIdIntrumentoLeche);
            instrumento.InstrumentoLeche = _mapper.Map<PRONAT_InstrumentoLecheDTO>(result);
            instrumento.DatosInstrumento = datosInstrumento;

            if (instrumento.InstrumentoLeche.PRONAT_InstrumentoLecheCausaDesecho != null)
            {
                instrumento.InstrumentoLeche.iIdCausaDesecho = instrumento.InstrumentoLeche.PRONAT_InstrumentoLecheCausaDesecho.Select(t => t.iIdCausaDesecho).ToList();
            }

            if (instrumento.InstrumentoLeche.PRONAT_InstrumentoLecheDiagnosticoMastitis != null)
            {
                instrumento.InstrumentoLeche.iIdDiagnosticoMastitis = instrumento.InstrumentoLeche.PRONAT_InstrumentoLecheDiagnosticoMastitis.Select(t => t.iIdDiagnosticoMastitis).ToList();
            }

            if (instrumento.InstrumentoLeche.PRONAT_InstrumentoLecheEnfermedadTrastorno != null)
            {
                instrumento.InstrumentoLeche.iIdEnfermedadTrastorno = instrumento.InstrumentoLeche.PRONAT_InstrumentoLecheEnfermedadTrastorno.Select(t => t.iIdEnfermedadTrastorno).ToList();
            }

            if (instrumento.InstrumentoLeche.PRONAT_InstrumentoLecheInfraestructura != null)
            {
                instrumento.InstrumentoLeche.iIdInfraestructura = instrumento.InstrumentoLeche.PRONAT_InstrumentoLecheInfraestructura.Select(t => t.iIdInfraestructura).ToList();
            }

            if (instrumento.InstrumentoLeche.PRONAT_InstrumentoLecheProducto != null)
            {
                instrumento.InstrumentoLeche.iIdProducto = instrumento.InstrumentoLeche.PRONAT_InstrumentoLecheProducto.Select(t => t.iIdProducto).ToList();
            }

            if (instrumento.InstrumentoLeche.PRONAT_InstrumentoLechePracticaOrdena != null)
            {
                instrumento.InstrumentoLeche.iIdPracticaOrdena = instrumento.InstrumentoLeche.PRONAT_InstrumentoLechePracticaOrdena.Select(t => t.iIdPracticaOrdena).ToList();
            }

            if (instrumento.InstrumentoLeche.PRONAT_InstrumentoLecheTipoRegistro != null)
            {
                instrumento.InstrumentoLeche.iIdTipoRegistro = instrumento.InstrumentoLeche.PRONAT_InstrumentoLecheTipoRegistro.Select(t => t.iIdTipoRegistro).ToList();
            }

            if (instrumento.InstrumentoLeche.PRONAT_InstrumentoLecheTipoSuplementacion != null)
            {
                instrumento.InstrumentoLeche.iIdTipoSuplementacion = instrumento.InstrumentoLeche.PRONAT_InstrumentoLecheTipoSuplementacion.Select(t => t.iIdTipoSuplementacion).ToList();
            }



            return instrumento;
        }





        public async Task<InstrumentoFrijolDatosGenerales> ObtenerInstrumentoFrijol(long iIdInstrumentoFrijol, long iCveInstrumentoAsignacion)
        {
            InstrumentoFrijolDatosGenerales instrumento = new InstrumentoFrijolDatosGenerales();
            var datosAsignacion = await _instrumentoAsignacion_Repository.Obtener(a => a.iIdInstrumento == iIdInstrumentoFrijol && a.iCveInstrumentoAsignacion == iCveInstrumentoAsignacion);
            var datosInstrumento = await _iPRONAT_Repository.DatosGeneralesInstrumento(datosAsignacion.iCveTecnicoSnapshot, datosAsignacion.iCveProductor, datosAsignacion.iCveEcaSnapshot, datosAsignacion.iCvePredioSnapshot);
            datosInstrumento.iCveCatEstatusAsignacion = datosAsignacion.iCveCatEstatusAsignacion;
            var result = await _instrumentoRepository.ObtenerInstrumentoFrijol(iIdInstrumentoFrijol);
            instrumento.InstrumentoFrijol = _mapper.Map<PRONAT_InstrumentoFrijolDTO>(result);
            instrumento.DatosInstrumento = datosInstrumento;
            if (instrumento.InstrumentoFrijol.PRONAT_InstrumentoFrijolTiposSiniestro != null)
            {
                instrumento.InstrumentoFrijol.iIdTipoSiniestro = instrumento.InstrumentoFrijol.PRONAT_InstrumentoFrijolTiposSiniestro.Select(t => t.iIdTipoSiniestro).ToList();
            }

            return instrumento;
        }
        public async Task<bool> ActualizarInstrumentoFrijol(PRONAT_InstrumentoFrijolDTO item, long iCveInstrumentoAsignacion)
        {
            var intLecheBD = _mapper.Map<PRONAT_InstrumentoFrijol>(item);
            await _instrumentoRepository.ActualizarInstrumentoFrijol(intLecheBD);

            // Actualizar el estatus de la asignación a 2 (En Proceso) si no está completado
            var asignacion = await _instrumentoAsignacion_Repository.Obtener(a => a.iIdInstrumento == item.iIdIntrumentoFrijol && a.iCveInstrumentoAsignacion == iCveInstrumentoAsignacion);
            if (asignacion != null && asignacion.iCveCatEstatusAsignacion != 3 && asignacion.iCveCatEstatusAsignacion != 4)
            {
                asignacion.iCveCatEstatusAsignacion = 2; // 2 = En Proceso
                asignacion.dFechaUltimaActualizacion = DateTime.Now;
                await _instrumentoAsignacion_Repository.Editar(asignacion);
            }

            await InstrumentoFrijolCompletado(intLecheBD);

            //Eliminar practicas
            await _instrumentoRepository.EliminarPracticaInstrumentoFrijol(item.PRONAT_EtapaPracticaFrijol, item.iIdIntrumentoFrijol);

            //Actualizar practicas
            foreach (PRONAT_EtapaPracticaFrijolDTO prcatica in item.PRONAT_EtapaPracticaFrijol)
            {
                var practicaDb = _mapper.Map<PRONAT_EtapaPracticaFrijol>(prcatica);
                await _instrumentoRepository.ActualizarPracticaInstrumentoFrijol(practicaDb);
            }

            //Actualziar tipo de siniestros
            if (item.PRONAT_InstrumentoFrijolTiposSiniestro != null)
            {
                await _instrumentoRepository.ActualizarTipoSiniestroFrijol(item.PRONAT_InstrumentoFrijolTiposSiniestro);
            }

            //Actualizar gastos por etapa
            if (item.PRONAT_GastosEtapaFrijol != null)
            {
                foreach (PRONAT_GastosEtapaFrijolDTO gasto in item.PRONAT_GastosEtapaFrijol)
                {
                    var gastoDb = _mapper.Map<PRONAT_GastosEtapaFrijol>(gasto);
                    await _instrumentoRepository.ActualizarGastosEtapaFrijol(gastoDb);
                }

            }

            return true;
        }
        public async Task<bool> InstrumentoFrijolCompletado(PRONAT_InstrumentoFrijol frijolDto)
        {

            //Validar que el registro este completamente lleno.
            var todosTienenValor = frijolDto.GetType().GetProperties().All(p => p.GetValue(frijolDto) != null);

            return true;
        }



        public async Task<object> DatosGeneralesInstrumento(int iCveTecnico, int iCveProductor, int iCveEca, int iCvePredio)
        {
            return await _iPRONAT_Repository.DatosGeneralesInstrumento(iCveTecnico, iCveProductor, iCveEca, iCvePredio);
        }

        // ========== NUEVOS MÉTODOS PARA GESTIÓN DE INSTRUMENTOS DE PROGRAMACIÓN ==========

        public async Task<int> CrearInstrumentoProgramacion(CrearInstrumentoProgramacionDTO item)
        {
            return await _instrumentoRepository.CrearInstrumentoProgramacion(item);
        }

        public async Task<bool> ActualizarInstrumentoProgramacion(ActualizarInstrumentoProgramacionDTO item)
        {
            return await _instrumentoRepository.ActualizarInstrumentoProgramacion(item);
        }

        public async Task<bool> ActualizarEstadoInstrumento(ActualizarEstadoInstrumentoDTO item)
        {
            return await _instrumentoRepository.ActualizarEstadoInstrumento(item);
        }

        public async Task<object> ListarInstrumentosProgramacion(int? iCveCultivoSistema, int? iAnio, bool bSoloActivos)
        {
            return await _instrumentoRepository.ListarInstrumentosProgramacion(iCveCultivoSistema, iAnio, bSoloActivos);
        }

        public async Task<List<InstrumentoAsignadoDTO>> ConsultarInstrumentosAsignados(FiltroInstrumentosAsignadosDTO filtro)
        {
            return await _instrumentoRepository.ConsultarInstrumentosAsignados(filtro);
        }




        public async Task<InstrumentoMielDatosGenerales> ObtenerInstrumentoMielApi(long iIdIntrumentoMiel, long iCveInstrumentoAsignacion)
        {
            InstrumentoMielDatosGenerales instrumento = new InstrumentoMielDatosGenerales();
            var datosAsignacion = await _instrumentoAsignacion_Repository.Obtener(a => a.iIdInstrumento == iIdIntrumentoMiel && a.iCveInstrumentoAsignacion == iCveInstrumentoAsignacion);
            var datosInstrumento = await _iPRONAT_Repository.DatosGeneralesInstrumento(datosAsignacion.iCveTecnicoSnapshot, datosAsignacion.iCveProductor, datosAsignacion.iCveEcaSnapshot, datosAsignacion.iCvePredioSnapshot);
            var result = await _instrumentoRepository.ObtenerInstrumentoMiel(iIdIntrumentoMiel);
            instrumento.InstrumentoMiel = _mapper.Map<PRONAT_InstrumentoMielDTO>(result);
            if (instrumento.InstrumentoMiel.PRONAT_InstrumentoMiel_Apis != null && instrumento.InstrumentoMiel.PRONAT_InstrumentoMiel_Apis.Count() > 0)
                instrumento.InstrumentoMielApi = instrumento.InstrumentoMiel.PRONAT_InstrumentoMiel_Apis[0];
            
            instrumento.DatosInstrumento = datosInstrumento;

            if (instrumento.InstrumentoMiel.PRONAT_InstrumentoMielServicios != null)
            {
                instrumento.InstrumentoMiel.iIdServicios = instrumento.InstrumentoMiel.PRONAT_InstrumentoMielServicios.Select(t => t.iIdServicio).ToList();
            }

            if (instrumento.InstrumentoMiel.PRONAT_InstrumentoMielProductos != null)
            {
                instrumento.InstrumentoMiel.iIdProductos = instrumento.InstrumentoMiel.PRONAT_InstrumentoMielProductos.Select(t => t.iIdProducto).ToList();
            }

            if (instrumento.InstrumentoMielApi.PRONAT_InstrumentoMielApisMaterialAhumador != null)
            {
                instrumento.InstrumentoMielApi.iIdMateriales = instrumento.InstrumentoMielApi.PRONAT_InstrumentoMielApisMaterialAhumador.Select(t => t.iIdMaterial).ToList();
            }

            if (instrumento.InstrumentoMielApi.PRONAT_InstrumentoMielApisPracticasAgroecologicas != null)
            {
                instrumento.InstrumentoMielApi.iIdPracticas = instrumento.InstrumentoMielApi.PRONAT_InstrumentoMielApisPracticasAgroecologicas.Select(t => t.iIdIntMielApiPractica).ToList();
            }


            return instrumento;
        }

        public async Task<InstrumentoMielDatosGenerales> ObtenerInstrumentoMielMeliponina(long iIdIntrumentoMiel, long iCveInstrumentoAsignacion)
        {
            InstrumentoMielDatosGenerales instrumento = new InstrumentoMielDatosGenerales();
            var datosAsignacion = await _instrumentoAsignacion_Repository.Obtener(a => a.iIdInstrumento == iIdIntrumentoMiel && a.iCveInstrumentoAsignacion == iCveInstrumentoAsignacion);
            var datosInstrumento = await _iPRONAT_Repository.DatosGeneralesInstrumento(datosAsignacion.iCveTecnicoSnapshot, datosAsignacion.iCveProductor, datosAsignacion.iCveEcaSnapshot, datosAsignacion.iCvePredioSnapshot);
            var result = await _instrumentoRepository.ObtenerInstrumentoMiel(iIdIntrumentoMiel);
            instrumento.DatosInstrumento = datosInstrumento;
            instrumento.InstrumentoMiel = _mapper.Map<PRONAT_InstrumentoMielDTO>(result);
            if (instrumento.InstrumentoMiel.PRONAT_InstrumentoMiel_Meliponina != null && instrumento.InstrumentoMiel.PRONAT_InstrumentoMiel_Meliponina.Count() > 0)
                instrumento.InstrumentoMielMeliponina = instrumento.InstrumentoMiel.PRONAT_InstrumentoMiel_Meliponina[0];
            if (instrumento.InstrumentoMiel.PRONAT_InstrumentoMielServicios != null)            
                instrumento.InstrumentoMiel.iIdServicios = instrumento.InstrumentoMiel.PRONAT_InstrumentoMielServicios.Select(t => t.iIdServicio).ToList();            
            if (instrumento.InstrumentoMiel.PRONAT_InstrumentoMielProductos != null)            
                instrumento.InstrumentoMiel.iIdProductos = instrumento.InstrumentoMiel.PRONAT_InstrumentoMielProductos.Select(t => t.iIdProducto).ToList();
            if (instrumento.InstrumentoMielMeliponina.PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas != null)            
                instrumento.InstrumentoMielMeliponina.iIdPracticas = instrumento.InstrumentoMielMeliponina.PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas.Select(t => t.iIdIntMielMeliponinaPractica).ToList();
            if (instrumento.InstrumentoMielMeliponina.PRONAT_InstrMielMeliTratDentro != null)
                instrumento.InstrumentoMielMeliponina.iIdsTratamientosDentro = instrumento.InstrumentoMielMeliponina.PRONAT_InstrMielMeliTratDentro.Select(t => t.iIdTratamientoDentro).ToList();
            if (instrumento.InstrumentoMielMeliponina.PRONAT_InstrMielMeliTratFuera != null)
                instrumento.InstrumentoMielMeliponina.iIdsTratamientosFuera = instrumento.InstrumentoMielMeliponina.PRONAT_InstrMielMeliTratFuera.Select(t => t.iIdTratamientoFuera).ToList();



            return instrumento;
        }
        public async Task<bool> ActualizarInstrumentoMielApis(InstrumentoMielApis item, long iCveInstrumentoAsignacion)
        {
            //Actualizar datos generales del instrumento Miel
            var intMielBD = _mapper.Map<PRONAT_InstrumentoMiel>(item.InstrumentoMiel);
            await _instrumentoRepository.ActualizarInstrumentoMiel(intMielBD);

            // Actualizar el estatus de la asignación a 2 (En Proceso) si no está completado
            var asignacionMiel = await _instrumentoAsignacion_Repository.Obtener(a => a.iIdInstrumento == intMielBD.iIdInstrumentoMiel && a.iCveInstrumentoAsignacion == iCveInstrumentoAsignacion);
            if (asignacionMiel != null && asignacionMiel.iCveCatEstatusAsignacion != 3 && asignacionMiel.iCveCatEstatusAsignacion != 4)
            {
                asignacionMiel.iCveCatEstatusAsignacion = 2; // En Proceso
                asignacionMiel.dFechaUltimaActualizacion = DateTime.Now;
                await _instrumentoAsignacion_Repository.Editar(asignacionMiel);
            }

            //Actualizar datos del instrumento Miel Apis
            var intMielApiBD = _mapper.Map<PRONAT_InstrumentoMiel_Apis>(item.InstrumentoMielApi);
            await _instrumentoRepository.ActualizarInstrumentoMielApis(intMielApiBD);

            //Actualziar servicios
            if (item.InstrumentoMiel.PRONAT_InstrumentoMielServicios != null && item.InstrumentoMiel.PRONAT_InstrumentoMielServicios.Count() > 0)
            {
                await _instrumentoRepository.ActualizarServiciosMiel(item.InstrumentoMiel.PRONAT_InstrumentoMielServicios);
            }

            //Actualziar productos
            if (item.InstrumentoMiel.PRONAT_InstrumentoMielProductos != null && item.InstrumentoMiel.PRONAT_InstrumentoMielProductos.Count() > 0)
            {
                await _instrumentoRepository.ActualizarProductosMiel(item.InstrumentoMiel.PRONAT_InstrumentoMielProductos);
            }

            //Actualziar materiales
            if (item.InstrumentoMielApi.PRONAT_InstrumentoMielApisMaterialAhumador != null && item.InstrumentoMielApi.PRONAT_InstrumentoMielApisMaterialAhumador.Count() > 0)
            {
                await _instrumentoRepository.ActualizarMaterialesMielApi(item.InstrumentoMielApi.PRONAT_InstrumentoMielApisMaterialAhumador);
            }

            //Actualziar practicas
            if (item.InstrumentoMielApi.PRONAT_InstrumentoMielApisPracticasAgroecologicas != null && item.InstrumentoMielApi.PRONAT_InstrumentoMielApisPracticasAgroecologicas.Count() > 0)
            {
                await _instrumentoRepository.ActualizarPracticasMielApi(item.InstrumentoMielApi.PRONAT_InstrumentoMielApisPracticasAgroecologicas);
            }

            /*
            //Eliminar practicas
            await _instrumentoRepository.EliminarPracticaInstrumentoFrijol(item.PRONAT_EtapaPracticaFrijol, item.iIdIntrumentoFrijol);

            //Actualizar practicas
            foreach (PRONAT_EtapaPracticaFrijolDTO prcatica in item.PRONAT_EtapaPracticaFrijol)
            {
                var practicaDb = _mapper.Map<PRONAT_EtapaPracticaFrijol>(prcatica);
                await _instrumentoRepository.ActualizarPracticaInstrumentoFrijol(practicaDb);
            }

            

            */

            return true;
        }

        public async Task<bool> ActualizarInstrumentoMielMeliponina(InstrumentoMielMeliponinas item, long iCveInstrumentoAsignacion)
        {
            //Actualizar datos generales del instrumento Miel
            var intMielBD = _mapper.Map<PRONAT_InstrumentoMiel>(item.InstrumentoMiel);
            await _instrumentoRepository.ActualizarInstrumentoMiel(intMielBD);

            // Actualizar el estatus de la asignación a 2 (En Proceso) si no está completado
            var asignacionMiel = await _instrumentoAsignacion_Repository.Obtener(a => a.iIdInstrumento == intMielBD.iIdInstrumentoMiel && a.iCveInstrumentoAsignacion == iCveInstrumentoAsignacion);
            if (asignacionMiel != null && asignacionMiel.iCveCatEstatusAsignacion != 3 && asignacionMiel.iCveCatEstatusAsignacion != 4)
            {
                asignacionMiel.iCveCatEstatusAsignacion = 2; // En Proceso
                asignacionMiel.dFechaUltimaActualizacion = DateTime.Now;
                await _instrumentoAsignacion_Repository.Editar(asignacionMiel);
            }

            //Actualizar datos del instrumento Miel Meliponina
            var intMielApiBD = _mapper.Map<PRONAT_InstrumentoMiel_Meliponina>(item.InstrumentoMielMeliponina);
            await _instrumentoRepository.ActualizarInstrumentoMielMeliponina(intMielApiBD);

            //Actualziar servicios
            if (item.InstrumentoMiel.PRONAT_InstrumentoMielServicios != null && item.InstrumentoMiel.PRONAT_InstrumentoMielServicios.Count() > 0)
            {
                await _instrumentoRepository.ActualizarServiciosMiel(item.InstrumentoMiel.PRONAT_InstrumentoMielServicios);
            }

            //Actualziar productos
            if (item.InstrumentoMiel.PRONAT_InstrumentoMielProductos != null && item.InstrumentoMiel.PRONAT_InstrumentoMielProductos.Count() > 0)
            {
                await _instrumentoRepository.ActualizarProductosMiel(item.InstrumentoMiel.PRONAT_InstrumentoMielProductos);
            }

            

            //Actualziar practicas
            if (item.InstrumentoMielMeliponina.PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas != null && item.InstrumentoMielMeliponina.PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas.Count() > 0)
            {
                await _instrumentoRepository.ActualizarPracticasMielMeliponina(item.InstrumentoMielMeliponina.PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas);
            }

            
            //Eliminar  especies
            await _instrumentoRepository.EliminarEspeciesInstrumentoMielMeliponiona(item.InstrumentoMielMeliponina.PRONAT_InstrumentoMielMeliponinaEspecie, item.InstrumentoMiel.iIdInstrumentoMiel);

            //Actualizar especies
            foreach (PRONAT_InstrumentoMielMeliponinaEspecieDTO especie in item.InstrumentoMielMeliponina.PRONAT_InstrumentoMielMeliponinaEspecie)
            {
                var especieDb = _mapper.Map<PRONAT_InstrumentoMielMeliponinaEspecie>(especie);
                await _instrumentoRepository.ActualizarEspecieInstrumentoMielMeliponina(especieDb);
            }


            //Actualziar Tratamientos Dentro
            if (item.InstrumentoMielMeliponina.PRONAT_InstrMielMeliTratDentro != null && item.InstrumentoMielMeliponina.PRONAT_InstrMielMeliTratDentro.Count() > 0)
            {
                await _instrumentoRepository.ActualizarTratamientoDentroMeliponina(item.InstrumentoMielMeliponina.PRONAT_InstrMielMeliTratDentro);
            }

            //Actualziar Tratamientos Dentro
            if (item.InstrumentoMielMeliponina.PRONAT_InstrMielMeliTratFuera != null && item.InstrumentoMielMeliponina.PRONAT_InstrMielMeliTratFuera.Count() > 0)
            {
                await _instrumentoRepository.ActualizarTratamientoFueraMeliponina(item.InstrumentoMielMeliponina.PRONAT_InstrMielMeliTratFuera);
            }


            return true;
        }

        // ========== MÉTODOS PARA GESTIÓN DE ASIGNACIONES DE INSTRUMENTOS ==========

        public async Task<ValidarInstrumentoHijosResponseDTO> ValidarInstrumentoTieneHijos(ValidarInstrumentoHijosDTO item)
        {
            return await _instrumentoRepository.ValidarInstrumentoTieneHijos(item);
        }

        public async Task<bool> EliminarInstrumentoFisico(EliminarInstrumentoDTO item)
        {
            return await _instrumentoRepository.EliminarInstrumentoFisico(item);
        }

        public async Task<bool> CancelarInstrumento(CancelarInstrumentoDTO item)
        {
            return await _instrumentoRepository.CancelarInstrumento(item);
        }

        public async Task<bool> CompletarInstrumentoAsignacionMaiz(PRONAT_InstrumentoMaizDTO item, long iCveInstrumentoAsignacion)
        {
            await ActualizarInstrumentoMaiz(item, iCveInstrumentoAsignacion);
            var asignacion = await _instrumentoAsignacion_Repository.Obtener(a => a.iCveInstrumentoAsignacion == iCveInstrumentoAsignacion);
            if (asignacion != null)
            {
                asignacion.iCveCatEstatusAsignacion = 3; // 3 = COMPLETADO
                asignacion.dFechaUltimaActualizacion = DateTime.Now;
                await _instrumentoAsignacion_Repository.Editar(asignacion);
            }
            return true;
        }

        public async Task<bool> CompletarInstrumentoAsignacionFrijol(PRONAT_InstrumentoFrijolDTO item, long iCveInstrumentoAsignacion)
        {
            await ActualizarInstrumentoFrijol(item, iCveInstrumentoAsignacion);
            var asignacion = await _instrumentoAsignacion_Repository.Obtener(a => a.iCveInstrumentoAsignacion == iCveInstrumentoAsignacion);
            if (asignacion != null)
            {
                asignacion.iCveCatEstatusAsignacion = 3; // 3 = COMPLETADO
                asignacion.dFechaUltimaActualizacion = DateTime.Now;
                await _instrumentoAsignacion_Repository.Editar(asignacion);
            }
            return true;
        }

        public async Task<bool> CompletarInstrumentoAsignacionLeche(PRONAT_InstrumentoLecheDTO item, long iCveInstrumentoAsignacion)
        {
            await ActualizarInstrumentoLeche(item, iCveInstrumentoAsignacion);
            var asignacion = await _instrumentoAsignacion_Repository.Obtener(a => a.iCveInstrumentoAsignacion == iCveInstrumentoAsignacion);
            if (asignacion != null)
            {
                asignacion.iCveCatEstatusAsignacion = 3; // 3 = COMPLETADO
                asignacion.dFechaUltimaActualizacion = DateTime.Now;
                await _instrumentoAsignacion_Repository.Editar(asignacion);
            }
            return true;
        }

        public async Task<bool> CompletarInstrumentoAsignacionMielApi(InstrumentoMielApis item, long iCveInstrumentoAsignacion)
        {
            await ActualizarInstrumentoMielApis(item, iCveInstrumentoAsignacion);
            var asignacion = await _instrumentoAsignacion_Repository.Obtener(a => a.iCveInstrumentoAsignacion == iCveInstrumentoAsignacion);
            if (asignacion != null)
            {
                asignacion.iCveCatEstatusAsignacion = 3; // 3 = COMPLETADO
                asignacion.dFechaUltimaActualizacion = DateTime.Now;
                await _instrumentoAsignacion_Repository.Editar(asignacion);
            }
            return true;
        }

        public async Task<bool> CompletarInstrumentoAsignacionMielMeliponinas(InstrumentoMielMeliponinas item, long iCveInstrumentoAsignacion)
        {
            await ActualizarInstrumentoMielMeliponina(item, iCveInstrumentoAsignacion);
            var asignacion = await _instrumentoAsignacion_Repository.Obtener(a => a.iCveInstrumentoAsignacion == iCveInstrumentoAsignacion);
            if (asignacion != null)
            {
                asignacion.iCveCatEstatusAsignacion = 3; // 3 = COMPLETADO
                asignacion.dFechaUltimaActualizacion = DateTime.Now;
                await _instrumentoAsignacion_Repository.Editar(asignacion);
            }
            return true;
        }



        public async Task<List<InstrumentoAsignacionDetalleDTO>> ObtenerDetalleAsignacionesInstrumento(
            int iCveInstrumentoProgramacion,
            int? iCveCatEstatusAsignacion)
        {
            return await _instrumentoRepository.ObtenerDetalleAsignacionesInstrumento(
                iCveInstrumentoProgramacion,
                iCveCatEstatusAsignacion);

        }
    }
}
