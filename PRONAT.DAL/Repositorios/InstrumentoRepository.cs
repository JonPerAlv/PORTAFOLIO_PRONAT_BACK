using AutoMapper;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using PRONAT.DAL.DBContext;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using PRONAT.DTO.Instrumentos;
using PRONAT.Model;
using PRONAT.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRONAT.DAL.Repositorios
{
    public class InstrumentoRepository : IInstrumentoRepository
    {

        private readonly admin_PRONATContext _dbContext;

        public InstrumentoRepository(admin_PRONATContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PRONAT_InstrumentoLeche> ObtenerInstrumentoLeche(long iIdIntrumentoLeche)
        {
            return await _dbContext.PRONAT_InstrumentoLeche
                .Include(t => t.PRONAT_InstrumentoLechePracticas).ThenInclude(e => e.iIdPracticaNavigation)
                .Include(t => t.PRONAT_InstrumentoLechePracticas).ThenInclude(m => m.iIdMesNavigation)
                .Include(s => s.PRONAT_InstrumentoLecheCausaDesecho)
                .Include(s => s.PRONAT_InstrumentoLecheDiagnosticoMastitis)
                .Include(s => s.PRONAT_InstrumentoLecheEnfermedadTrastorno)
                .Include(s => s.PRONAT_InstrumentoLecheInfraestructura)
                .Include(s => s.PRONAT_InstrumentoLecheProducto)
                .Include(s => s.PRONAT_InstrumentoLecheTipoRegistro)
                .Include(s => s.PRONAT_InstrumentoLecheTipoSuplementacion)
                .Include(s => s.PRONAT_InstrumentoLechePracticaOrdena)
                .FirstOrDefaultAsync(i => i.iIdInstrumentoLeche == iIdIntrumentoLeche);

        }

        public async Task<bool> ActualizarInstrumentoLeche(PRONAT_InstrumentoLeche item)
        {
            _dbContext.Entry(item).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EliminarPracticaInstrumentoLeche(List<PRONAT_InstrumentoLechePracticasDTO> practicas, long idInstrumento)
        {
            var idsPracticas = practicas.Select(t => t.iIdIntrumentoLechePractica).ToList();
            await _dbContext.PRONAT_InstrumentoLechePracticas
            .Where(p => !idsPracticas.Contains(p.iIdIntrumentoLechePractica) && p.iIdInstrumentoLeche == idInstrumento).ExecuteDeleteAsync();
            return true;
        }

        public async Task<bool> ActualizarPracticaInstrumentoLeche(PRONAT_InstrumentoLechePracticas item)
        {
            try
            {


                var existePractica = await _dbContext.PRONAT_InstrumentoLechePracticas.AnyAsync(p => p.iIdInstrumentoLeche == item.iIdInstrumentoLeche && p.iIdIntrumentoLechePractica == item.iIdIntrumentoLechePractica);
                if (existePractica)
                {
                    _dbContext.Entry(item).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                }
                else
                {
                    item.iIdIntrumentoLechePractica = 0;
                    item.iIdPracticaNavigation = null;
                    item.iIdMesNavigation = null;
                    _dbContext.PRONAT_InstrumentoLechePracticas.Add(item);
                }

                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                var error = ex.Message;
            }

            return true;
        }

        public async Task<bool> ActualizarCausaDesecho(List<PRONAT_InstrumentoLecheCausaDesechoDTO> causasDesecho)
        {
            var idsCausaDesecho = causasDesecho.Select(t => t.iIdInstrumentoLecheCausaDesecho).ToList();
            var idInstrumento = causasDesecho.Select(t => t.iIdInstrumentoLeche).FirstOrDefault();
            //Eliminar los siniestros borrados desde el front
            await _dbContext.PRONAT_InstrumentoLecheCausaDesecho
            .Where(p => !idsCausaDesecho.Contains(p.iIdInstrumentoLecheCausaDesecho) && p.iIdInstrumentoLeche == idInstrumento).ExecuteDeleteAsync();

            foreach (PRONAT_InstrumentoLecheCausaDesechoDTO itemTipo in causasDesecho)
            {
                var existeCausaDesecho = await _dbContext.PRONAT_InstrumentoLecheCausaDesecho.AnyAsync(p => p.iIdInstrumentoLecheCausaDesecho == itemTipo.iIdInstrumentoLecheCausaDesecho && p.iIdInstrumentoLeche == itemTipo.iIdInstrumentoLeche);
                if (!existeCausaDesecho)
                {
                    _dbContext.PRONAT_InstrumentoLecheCausaDesecho.Add(new PRONAT_InstrumentoLecheCausaDesecho { iIdInstrumentoLeche = itemTipo.iIdInstrumentoLeche, iIdCausaDesecho = itemTipo.iIdCausaDesecho, iIdInstrumentoLecheCausaDesecho = 0 });
                }
            }

            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ActualizarDiagnosticoMastitis(List<PRONAT_InstrumentoLecheDiagnosticoMastitisDTO> diagnosticosMastitis)
        {
            var idsDiagnosticoMastitis = diagnosticosMastitis.Select(t => t.iIdInstrumentoLecheDiagnosticoMastitis).ToList();
            var idInstrumento = diagnosticosMastitis.Select(t => t.iIdInstrumentoLeche).FirstOrDefault();
            //Eliminar los DiagnosticoMastitis borrados desde el front
            await _dbContext.PRONAT_InstrumentoLecheDiagnosticoMastitis
            .Where(p => !idsDiagnosticoMastitis.Contains(p.iIdInstrumentoLecheDiagnosticoMastitis) && p.iIdInstrumentoLeche == idInstrumento).ExecuteDeleteAsync();

            foreach (PRONAT_InstrumentoLecheDiagnosticoMastitisDTO itemTipo in diagnosticosMastitis)
            {
                var existeDiagnosticoMastitis = await _dbContext.PRONAT_InstrumentoLecheDiagnosticoMastitis.AnyAsync(p => p.iIdInstrumentoLecheDiagnosticoMastitis == itemTipo.iIdInstrumentoLecheDiagnosticoMastitis && p.iIdInstrumentoLeche == itemTipo.iIdInstrumentoLeche);
                if (!existeDiagnosticoMastitis)
                {
                    _dbContext.PRONAT_InstrumentoLecheDiagnosticoMastitis.Add(new PRONAT_InstrumentoLecheDiagnosticoMastitis { iIdInstrumentoLeche = itemTipo.iIdInstrumentoLeche, iIdDiagnosticoMastitis = itemTipo.iIdDiagnosticoMastitis, iIdInstrumentoLecheDiagnosticoMastitis = 0 });
                }
            }

            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ActualizarEnfermedadTrastorno(List<PRONAT_InstrumentoLecheEnfermedadTrastornoDTO> enfermedadesTrastornos)
        {
            var idsEnfermedadTrastorno = enfermedadesTrastornos.Select(t => t.iIdInstrumentoLecheEnfermedadTrastorno).ToList();
            var idInstrumento = enfermedadesTrastornos.Select(t => t.iIdInstrumentoLeche).FirstOrDefault();
            //Eliminar los EnfermedadTrastorno borrados desde el front
            await _dbContext.PRONAT_InstrumentoLecheEnfermedadTrastorno
            .Where(p => !idsEnfermedadTrastorno.Contains(p.iIdInstrumentoLecheEnfermedadTrastorno) && p.iIdInstrumentoLeche == idInstrumento).ExecuteDeleteAsync();
            foreach (PRONAT_InstrumentoLecheEnfermedadTrastornoDTO itemTipo in enfermedadesTrastornos)
            {
                var existeEnfermedadTrastorno = await _dbContext.PRONAT_InstrumentoLecheEnfermedadTrastorno.AnyAsync(p => p.iIdInstrumentoLecheEnfermedadTrastorno == itemTipo.iIdInstrumentoLecheEnfermedadTrastorno && p.iIdInstrumentoLeche == itemTipo.iIdInstrumentoLeche);
                if (!existeEnfermedadTrastorno)
                {
                    _dbContext.PRONAT_InstrumentoLecheEnfermedadTrastorno.Add(new PRONAT_InstrumentoLecheEnfermedadTrastorno { iIdInstrumentoLeche = itemTipo.iIdInstrumentoLeche, iIdEnfermedadTrastorno = itemTipo.iIdEnfermedadTrastorno, iIdInstrumentoLecheEnfermedadTrastorno = 0 });
                }
            }
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ActualizarInfraestructura(List<PRONAT_InstrumentoLecheInfraestructuraDTO> infraestructuras)
        {
            var idsInfraestructura = infraestructuras.Select(t => t.iIdInstrumentoLecheInfraestructura).ToList();
            var idInstrumento = infraestructuras.Select(t => t.iIdInstrumentoLeche).FirstOrDefault();
            //Eliminar los Infraestructura borrados desde el front
            await _dbContext.PRONAT_InstrumentoLecheInfraestructura
            .Where(p => !idsInfraestructura.Contains(p.iIdInstrumentoLecheInfraestructura) && p.iIdInstrumentoLeche == idInstrumento).ExecuteDeleteAsync();
            foreach (PRONAT_InstrumentoLecheInfraestructuraDTO itemTipo in infraestructuras)
            {
                var existeInfraestructura = await _dbContext.PRONAT_InstrumentoLecheInfraestructura.AnyAsync(p => p.iIdInstrumentoLecheInfraestructura == itemTipo.iIdInstrumentoLecheInfraestructura && p.iIdInstrumentoLeche == itemTipo.iIdInstrumentoLeche);
                if (!existeInfraestructura)
                {
                    _dbContext.PRONAT_InstrumentoLecheInfraestructura.Add(new PRONAT_InstrumentoLecheInfraestructura { iIdInstrumentoLeche = itemTipo.iIdInstrumentoLeche, iIdInfraestructura = itemTipo.iIdInfraestructura, iIdInstrumentoLecheInfraestructura = 0 });
                }
            }
            await _dbContext.SaveChangesAsync();
            return true;
        }
        public async Task<bool> ActualizarProducto(List<PRONAT_InstrumentoLecheProductoDTO> productos)
        {
            var idsProducto = productos.Select(t => t.iIdInstrumentoLecheProducto).ToList();
            var idInstrumento = productos.Select(t => t.iIdInstrumentoLeche).FirstOrDefault();
            //Eliminar los Producto borrados desde el front
            await _dbContext.PRONAT_InstrumentoLecheProducto
            .Where(p => !idsProducto.Contains(p.iIdInstrumentoLecheProducto) && p.iIdInstrumentoLeche == idInstrumento).ExecuteDeleteAsync();
            foreach (PRONAT_InstrumentoLecheProductoDTO itemTipo in productos)
            {
                var existeProducto = await _dbContext.PRONAT_InstrumentoLecheProducto.AnyAsync(p => p.iIdInstrumentoLecheProducto == itemTipo.iIdInstrumentoLecheProducto && p.iIdInstrumentoLeche == itemTipo.iIdInstrumentoLeche);
                if (!existeProducto)
                {
                    _dbContext.PRONAT_InstrumentoLecheProducto.Add(new PRONAT_InstrumentoLecheProducto { iIdInstrumentoLeche = itemTipo.iIdInstrumentoLeche, iIdProducto = itemTipo.iIdProducto, iIdInstrumentoLecheProducto = 0 });
                }
            }
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ActualizarTipoRegistro(List<PRONAT_InstrumentoLecheTipoRegistroDTO> tiposRegistro)
        {
            var idsTipoRegistro = tiposRegistro.Select(t => t.iIdInstrumentoLecheTipoRegistro).ToList();
            var idInstrumento = tiposRegistro.Select(t => t.iIdInstrumentoLeche).FirstOrDefault();
            //Eliminar los TipoRegistro borrados desde el front
            await _dbContext.PRONAT_InstrumentoLecheTipoRegistro
            .Where(p => !idsTipoRegistro.Contains(p.iIdInstrumentoLecheTipoRegistro) && p.iIdInstrumentoLeche == idInstrumento).ExecuteDeleteAsync();
            foreach (PRONAT_InstrumentoLecheTipoRegistroDTO itemTipo in tiposRegistro)
            {
                var existeTipoRegistro = await _dbContext.PRONAT_InstrumentoLecheTipoRegistro.AnyAsync(p => p.iIdInstrumentoLecheTipoRegistro == itemTipo.iIdInstrumentoLecheTipoRegistro && p.iIdInstrumentoLeche == itemTipo.iIdInstrumentoLeche);
                if (!existeTipoRegistro)
                {
                    _dbContext.PRONAT_InstrumentoLecheTipoRegistro.Add(new PRONAT_InstrumentoLecheTipoRegistro { iIdInstrumentoLeche = itemTipo.iIdInstrumentoLeche, iIdTipoRegistro = itemTipo.iIdTipoRegistro, iIdInstrumentoLecheTipoRegistro = 0 });
                }
            }
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ActualizarTipoSuplementacion(List<PRONAT_InstrumentoLecheTipoSuplementacionDTO> tiposSuplementacion)
        {
            var idsTipoSuplementacion = tiposSuplementacion.Select(t => t.iIdInstrumentoLecheTipoSuplementacion).ToList();
            var idInstrumento = tiposSuplementacion.Select(t => t.iIdInstrumentoLeche).FirstOrDefault();
            //Eliminar los TipoSuplementacion borrados desde el front
            await _dbContext.PRONAT_InstrumentoLecheTipoSuplementacion
            .Where(p => !idsTipoSuplementacion.Contains(p.iIdInstrumentoLecheTipoSuplementacion) && p.iIdInstrumentoLeche == idInstrumento).ExecuteDeleteAsync();
            foreach (PRONAT_InstrumentoLecheTipoSuplementacionDTO itemTipo in tiposSuplementacion)
            {
                var existeTipoSuplementacion = await _dbContext.PRONAT_InstrumentoLecheTipoSuplementacion.AnyAsync(p => p.iIdInstrumentoLecheTipoSuplementacion == itemTipo.iIdInstrumentoLecheTipoSuplementacion && p.iIdInstrumentoLeche == itemTipo.iIdInstrumentoLeche);
                if (!existeTipoSuplementacion)
                {
                    _dbContext.PRONAT_InstrumentoLecheTipoSuplementacion.Add(new PRONAT_InstrumentoLecheTipoSuplementacion { iIdInstrumentoLeche = itemTipo.iIdInstrumentoLeche, iIdTipoSuplementacion = itemTipo.iIdTipoSuplementacion, iIdInstrumentoLecheTipoSuplementacion = 0 });
                }
            }
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ActualizarPracticaOrdena(List<PRONAT_InstrumentoLechePracticaOrdenaDTO> practicasOrdena)
        {
            var idsPracticaOrdena = practicasOrdena.Select(t => t.iIdInstrumentoLechePracticaOrdena).ToList();
            var idInstrumento = practicasOrdena.Select(t => t.iIdInstrumentoLeche).FirstOrDefault();
            //Eliminar los PracticaOrdena borrados desde el front
            await _dbContext.PRONAT_InstrumentoLechePracticaOrdena
            .Where(p => !idsPracticaOrdena.Contains(p.iIdInstrumentoLechePracticaOrdena) && p.iIdInstrumentoLeche == idInstrumento).ExecuteDeleteAsync();
            foreach (PRONAT_InstrumentoLechePracticaOrdenaDTO itemTipo in practicasOrdena)
            {
                var existePracticaOrdena = await _dbContext.PRONAT_InstrumentoLechePracticaOrdena.AnyAsync(p => p.iIdInstrumentoLechePracticaOrdena == itemTipo.iIdInstrumentoLechePracticaOrdena && p.iIdInstrumentoLeche == itemTipo.iIdInstrumentoLeche);
                if (!existePracticaOrdena)
                {
                    _dbContext.PRONAT_InstrumentoLechePracticaOrdena.Add(new PRONAT_InstrumentoLechePracticaOrdena { iIdInstrumentoLeche = itemTipo.iIdInstrumentoLeche, iIdPracticaOrdena = itemTipo.iIdPracticaOrdena, iIdInstrumentoLechePracticaOrdena = 0 });
                }
            }
            await _dbContext.SaveChangesAsync();
            return true;
        }






        public async Task<PRONAT_InstrumentoMaiz> ObtenerInstrumentoMaiz(long iIdIntrumentoMaiz)
        {
            return await _dbContext.PRONAT_InstrumentoMaiz
                .Include(t => t.iIdTexturaNavigation)
                .Include(t => t.iIdCicloAgricolaNavigation)
                .Include(t => t.iIdSemillaNavigation)
                .Include(t => t.iIdColorSemillaNavigation)
                .Include(t => t.iIdRazaCultivoNavigation)
                .Include(t => t.iIdRegimenHidricoInstNavigation)
                .Include(t => t.iIdPorcentajeSiniestroNavigation)
                .Include(t => t.iIdDestinoProduccion1Navigation)
                .Include(t => t.iIdDestinoProduccion2Navigation)
                .Include(t => t.iIdDestinoProduccion3Navigation)
                .Include(t => t.PRONAT_EtapaPractica).ThenInclude(e => e.iIdEtapaNavigation)
                .Include(t => t.PRONAT_EtapaPractica).ThenInclude(t => t.iIdTipoManejoNavigation)
                .Include(t => t.PRONAT_EtapaPractica).ThenInclude(i => i.iIdInsumoNavigation)
                .Include(t => t.PRONAT_EtapaPractica).ThenInclude(m => m.iIdMesNavigation)
                .Include(t => t.PRONAT_EtapaPractica).ThenInclude(u => u.iIdUnidadNavigation)
                .Include(t => t.PRONAT_EtapaPractica).ThenInclude(p => p.iIdPracticaNavigation)
                .Include(s => s.PRONAT_InstrumentoMaizTiposSiniestro)
                .Include(s => s.PRONAT_GastosEtapaMaiz)
                .FirstOrDefaultAsync(i => i.iIdIntrumentoMaiz == iIdIntrumentoMaiz);

        }
        public async Task<bool> EliminarPracticaInstrumentoMaiz(List<PRONAT_EtapaPracticaDTO> practicas, long idInstrumento)
        {
            var idsEtapaPractica = practicas.Select(t => t.iIdEtapaPractica).ToList();
            await _dbContext.PRONAT_EtapaPractica
            .Where(p => !idsEtapaPractica.Contains(p.iIdEtapaPractica) && p.iIdInstrumentoMaiz == idInstrumento).ExecuteDeleteAsync();
            return true;
        }
        public async Task<bool> ActualizarPracticaInstrumentoMaiz(PRONAT_EtapaPractica item)
        {
            var existePractica = await _dbContext.PRONAT_EtapaPractica.AnyAsync(p => p.iIdInstrumentoMaiz == item.iIdInstrumentoMaiz && p.iIdEtapaPractica == item.iIdEtapaPractica);
            if (existePractica)
            {
                _dbContext.Entry(item).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            }
            else
            {
                item.iIdEtapaPractica = 0;
                _dbContext.PRONAT_EtapaPractica.Add(item);
            }

            await _dbContext.SaveChangesAsync();

            return true;
        }
        public async Task<bool> ActualizarGastosEtapaMaiz(PRONAT_GastosEtapaMaiz gasto)
        {
            var existePractica = await _dbContext.PRONAT_GastosEtapaMaiz.AsNoTracking().FirstOrDefaultAsync(p => p.iIdInstrumento == gasto.iIdInstrumento && p.iIdEtapa == gasto.iIdEtapa);
            if (existePractica != null)
            {
                gasto.iIdGastoEtapa = existePractica.iIdGastoEtapa;
                _dbContext.Entry(gasto).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            }
            else
            {
                gasto.iIdGastoEtapa = 0;
                _dbContext.PRONAT_GastosEtapaMaiz.Add(gasto);
            }

            await _dbContext.SaveChangesAsync();

            return true;
        }
        public async Task<bool> ActualizarInstrumentoMaiz(PRONAT_InstrumentoMaizDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();

                    // Parámetros obligatorios
                    parameters.Add("@iIdIntrumentoMaiz", item.iIdIntrumentoMaiz);


                    parameters.Add("@iIdCicloAgricola", item.iIdCicloAgricola);
                    parameters.Add("@iAvanceTranAgro", item.iAvanceTranAgro);
                    parameters.Add("@iIdTextura", item.iIdTextura);
                    parameters.Add("@fPendiente", item.fPendiente);
                    parameters.Add("@fPh", item.fPh);
                    parameters.Add("@fCe", item.fCe);
                    parameters.Add("@iOrp", item.iOrp);
                    parameters.Add("@fMateriaOrganica", item.fMateriaOrganica);
                    parameters.Add("@dFechaSiembra", item.dFechaSiembra);
                    parameters.Add("@dFechaCosecha", item.dFechaCosecha);
                    parameters.Add("@iIdSemilla", item.iIdSemilla);
                    parameters.Add("@iIdColorSemilla", item.iIdColorSemilla);
                    parameters.Add("@cNombreComercial", item.cNombreComercial);
                    parameters.Add("@cVariedad", item.cVariedad);
                    parameters.Add("@iIdRazaCultivo", item.iIdRazaCultivo);
                    parameters.Add("@iIdRegimenHidricoInst", item.iIdRegimenHidricoInst);
                    parameters.Add("@iIntegrantes", item.iIntegrantes);
                    parameters.Add("@iIdPorcentajeSiniestro", item.iIdPorcentajeSiniestro);
                    parameters.Add("@fSuperficieTransicion", item.fSuperficieTransicion);
                    parameters.Add("@fRendimientoTransicion", item.fRendimientoTransicion);
                    parameters.Add("@fCostoTransicion", item.fCostoTransicion);
                    parameters.Add("@fSuperficieConvencional", item.fSuperficieConvencional);
                    parameters.Add("@fRendimientoConvencional", item.fRendimientoConvencional);
                    parameters.Add("@fCostoConvencional", item.fCostoConvencional);
                    parameters.Add("@fInversionBioninsumos", item.fInversionBioninsumos);
                    parameters.Add("@fInversionAgroquimicos", item.fInversionAgroquimicos);
                    parameters.Add("@iIdDestinoProduccion1", item.iIdDestinoProduccion1);
                    parameters.Add("@fPorcentajeDestinoProduccion1", item.fPorcentajeDestinoProduccion1);
                    parameters.Add("@iIdDestinoProduccion2", item.iIdDestinoProduccion2);
                    parameters.Add("@fPorcentajeDestinoProduccion2", item.fPorcentajeDestinoProduccion2);
                    parameters.Add("@iIdDestinoProduccion3", item.iIdDestinoProduccion3);
                    parameters.Add("@fPorcentajeDestinoProduccion3", item.fPorcentajeDestinoProduccion3);
                    parameters.Add("@fPrecioVenta", item.fPrecioVenta);
                    parameters.Add("@fIngresosCultivo", item.fIngresosCultivo);
                    parameters.Add("@fPorcentajeSuperficieAgroecologico", item.fPorcentajeSuperficieAgroecologico);
                    parameters.Add("@fPrecioVentaDestino1", item.fPrecioVentaDestino1);
                    parameters.Add("@fPrecioVentaDestino2", item.fPrecioVentaDestino2);
                    parameters.Add("@fPrecioVentaDestino3", item.fPrecioVentaDestino3);


                    await connection.ExecuteAsync(
                        "[dbo].[PRONAT_ActualizarInstrumentoMaiz]",
                        parameters,
                        commandType: CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<bool> ActualizarInstrumentoProgramacion(ActualizarInstrumentoProgramacionDTO item)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionUtils.GetConnStr()))
                {
                    await connection.OpenAsync();

                    var setClauses = new List<string>();
                    var sqlParams = new DynamicParameters();
                    sqlParams.Add("@iCveInstrumentoProgramacion", item.iCveInstrumentoProgramacion);

                    if (item.iCveCultivoSistema.HasValue)
                    {
                        setClauses.Add("iCveCultivoSistema = @iCveCultivoSistema");
                        sqlParams.Add("@iCveCultivoSistema", item.iCveCultivoSistema.Value);
                    }
                    if (item.iAnio.HasValue)
                    {
                        setClauses.Add("iAnio = @iAnio");
                        sqlParams.Add("@iAnio", item.iAnio.Value);
                    }
                    if (item.iMes.HasValue)
                    {
                        setClauses.Add("iMes = @iMes");
                        sqlParams.Add("@iMes", item.iMes.Value);
                    }
                    if (item.bActivo.HasValue)
                    {
                        setClauses.Add("bActivo = @bActivo");
                        sqlParams.Add("@bActivo", item.bActivo.Value);
                    }

                    // iLimiteAsignaciones: if explicitly provided (including null), set accordingly
                    if (item.iLimiteAsignaciones.HasValue)
                    {
                        setClauses.Add("iLimiteAsignaciones = @iLimiteAsignaciones");
                        sqlParams.Add("@iLimiteAsignaciones", item.iLimiteAsignaciones);
                    }
                    else if (item.iLimiteAsignaciones == null)
                    {
                        setClauses.Add("iLimiteAsignaciones = NULL");
                    }

                    // dFechaLimiteCaptura: same logic
                    if (item.dFechaLimiteCaptura.HasValue)
                    {
                        setClauses.Add("dFechaLimiteCaptura = @dFechaLimiteCaptura");
                        sqlParams.Add("@dFechaLimiteCaptura", item.dFechaLimiteCaptura.Value);
                    }
                    else if (item.dFechaLimiteCaptura == null)
                    {
                        setClauses.Add("dFechaLimiteCaptura = NULL");
                    }

                    // Always set the updating user and timestamp when performing an update
                    setClauses.Add("iCveUsuarioUltimaActualizacion = @iCveUsuarioActualizacion");
                    sqlParams.Add("@iCveUsuarioActualizacion", item.iCveUsuarioActualizacion);
                    setClauses.Add("dFechaUltimaActualizacion = GETDATE()");

                    if (setClauses.Count == 0)
                    {
                        System.Console.WriteLine("[InstrumentoRepository] No hay campos para actualizar en UPDATE directo.");
                        return false;
                    }

                    var updateSql = $"UPDATE PRONAT_InstrumentoProgramacion SET {string.Join(", ", setClauses)} WHERE iCveInstrumentoProgramacion = @iCveInstrumentoProgramacion";
                    System.Console.WriteLine($"[InstrumentoRepository] Ejecutando UPDATE directo: {updateSql}");

                    var rows = await connection.ExecuteAsync(updateSql, sqlParams);
                    return rows > 0;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<bool> ActualizarTipoSiniestro(List<PRONAT_InstrumentoMaizTiposSiniestroDTO> tiposSiniestro)
        {
            var idsTipoSiniestro = tiposSiniestro.Select(t => t.iIdIntrumentoMaizTipoSiniestro).ToList();
            var idInstrumento = tiposSiniestro.Select(t => t.iIdIntrumentoMaiz).FirstOrDefault();
            //Eliminar los siniestros borrados desde el front
            await _dbContext.PRONAT_InstrumentoMaizTiposSiniestro
            .Where(p => !idsTipoSiniestro.Contains(p.iIdIntrumentoMaizTipoSiniestro) && p.iIdIntrumentoMaiz == idInstrumento).ExecuteDeleteAsync();

            foreach (PRONAT_InstrumentoMaizTiposSiniestroDTO itemTipo in tiposSiniestro)
            {
                var existeTipoSiniestro = await _dbContext.PRONAT_InstrumentoMaizTiposSiniestro.AnyAsync(p => p.iIdIntrumentoMaizTipoSiniestro == itemTipo.iIdIntrumentoMaizTipoSiniestro && p.iIdIntrumentoMaiz == itemTipo.iIdIntrumentoMaiz);
                /*
                if (existeTipoSiniestro != null)
                {
                    existeTipoSiniestro
                    _dbContext.Entry(existeTipoSiniestro).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                }
                else
                */
                if (!existeTipoSiniestro)
                {
                    _dbContext.PRONAT_InstrumentoMaizTiposSiniestro.Add(new PRONAT_InstrumentoMaizTiposSiniestro { iIdIntrumentoMaiz = itemTipo.iIdIntrumentoMaiz, iIdTipoSiniestro = itemTipo.iIdTipoSiniestro, iIdIntrumentoMaizTipoSiniestro = 0 });
                }
            }

            await _dbContext.SaveChangesAsync();

            return true;
        }





        public async Task<PRONAT_InstrumentoFrijol> ObtenerInstrumentoFrijol(long iIdIntrumentoFrijol)
        {
            return await _dbContext.PRONAT_InstrumentoFrijol
                .Include(t => t.iIdCicloAgricolaNavigation)
                .Include(t => t.iIdManejoNavigation)
                .Include(t => t.iIdTexturaNavigation)
                .Include(t => t.iIdEspecieNavigation)
                .Include(t => t.iIdSemillaNavigation)
                .Include(t => t.iIdCategoriaSemillaNavigation)
                .Include(t => t.iIdColorSemillaNavigation)
                .Include(t => t.iIdVariedadSemillaNavigation)
                .Include(t => t.iIdHabitoCrecimientoNavigation)
                .Include(t => t.iIdArregloSiembraNavigation)
                .Include(t => t.iIdRegimenHidricoNavigation)
                .Include(t => t.iIdPorcentajeSiniestroNavigation)
                .Include(t => t.iIdDestinoProduccion1Navigation)
                .Include(t => t.iIdDestinoProduccion2Navigation)
                .Include(t => t.iIdDestinoProduccion3Navigation)
                .Include(t => t.PRONAT_EtapaPracticaFrijol).ThenInclude(e => e.iIdEtapaNavigation)
                .Include(t => t.PRONAT_EtapaPracticaFrijol).ThenInclude(t => t.iIdTipoManejoNavigation)
                .Include(t => t.PRONAT_EtapaPracticaFrijol).ThenInclude(i => i.iIdInsumoNavigation)
                .Include(t => t.PRONAT_EtapaPracticaFrijol).ThenInclude(m => m.iIdMesNavigation)
                .Include(t => t.PRONAT_EtapaPracticaFrijol).ThenInclude(u => u.iIdUnidadNavigation)
                .Include(t => t.PRONAT_EtapaPracticaFrijol).ThenInclude(p => p.iIdPracticaNavigation)
                .Include(s => s.PRONAT_InstrumentoFrijolTiposSiniestro)
                .Include(s => s.PRONAT_GastosEtapaFrijol)
                .FirstOrDefaultAsync(i => i.iIdIntrumentoFrijol == iIdIntrumentoFrijol);

        }
        public async Task<bool> ActualizarInstrumentoFrijol(PRONAT_InstrumentoFrijol item)
        {
            try
            {
                _dbContext.Entry(item).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                var sas = ex.Message;
            }
            return true;
        }
        public async Task<bool> EliminarPracticaInstrumentoFrijol(List<PRONAT_EtapaPracticaFrijolDTO> practicas, long idInstrumento)
        {
            var idsEtapaPractica = practicas.Select(t => t.iIdEtapaPracticaFrijol).ToList();
            await _dbContext.PRONAT_EtapaPracticaFrijol
            .Where(p => !idsEtapaPractica.Contains(p.iIdEtapaPracticaFrijol) && p.iIdInstrumentoFrijol == idInstrumento).ExecuteDeleteAsync();
            return true;
        }
        public async Task<bool> ActualizarPracticaInstrumentoFrijol(PRONAT_EtapaPracticaFrijol item)
        {
            var existePractica = await _dbContext.PRONAT_EtapaPracticaFrijol.AnyAsync(p => p.iIdInstrumentoFrijol == item.iIdInstrumentoFrijol && p.iIdEtapaPracticaFrijol == item.iIdEtapaPracticaFrijol);
            if (existePractica)
            {
                _dbContext.Entry(item).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            }
            else
            {
                item.iIdEtapaPracticaFrijol = 0;
                _dbContext.PRONAT_EtapaPracticaFrijol.Add(item);
            }

            await _dbContext.SaveChangesAsync();

            return true;
        }
        public async Task<bool> ActualizarTipoSiniestroFrijol(List<PRONAT_InstrumentoFrijolTiposSiniestroDTO> tiposSiniestro)
        {
            var idsTipoSiniestro = tiposSiniestro.Select(t => t.iIdIntrumentoFrijolTipoSiniestro).ToList();
            var idInstrumento = tiposSiniestro.Select(t => t.iIdIntrumentoFrijol).FirstOrDefault();
            //Eliminar los siniestros borrados desde el front
            await _dbContext.PRONAT_InstrumentoFrijolTiposSiniestro
            .Where(p => !idsTipoSiniestro.Contains(p.iIdIntrumentoFrijolTipoSiniestro) && p.iIdIntrumentoFrijol == idInstrumento).ExecuteDeleteAsync();

            foreach (PRONAT_InstrumentoFrijolTiposSiniestroDTO itemTipo in tiposSiniestro)
            {
                var existeTipoSiniestro = await _dbContext.PRONAT_InstrumentoFrijolTiposSiniestro.AnyAsync(p => p.iIdIntrumentoFrijolTipoSiniestro == itemTipo.iIdIntrumentoFrijolTipoSiniestro && p.iIdIntrumentoFrijol == itemTipo.iIdIntrumentoFrijol);
                if (!existeTipoSiniestro)
                {
                    _dbContext.PRONAT_InstrumentoFrijolTiposSiniestro.Add(new PRONAT_InstrumentoFrijolTiposSiniestro { iIdIntrumentoFrijol = itemTipo.iIdIntrumentoFrijol, iIdTipoSiniestro = itemTipo.iIdTipoSiniestro, iIdIntrumentoFrijolTipoSiniestro = 0 });
                }
            }

            await _dbContext.SaveChangesAsync();

            return true;
        }
        public async Task<bool> ActualizarGastosEtapaFrijol(PRONAT_GastosEtapaFrijol gasto)
        {
            var existePractica = await _dbContext.PRONAT_GastosEtapaFrijol.AsNoTracking().FirstOrDefaultAsync(p => p.iIdInstrumento == gasto.iIdInstrumento && p.iIdEtapa == gasto.iIdEtapa);
            if (existePractica != null)
            {
                gasto.iIdGastoEtapa = existePractica.iIdGastoEtapa;
                _dbContext.Entry(gasto).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            }
            else
            {
                gasto.iIdGastoEtapa = 0;
                _dbContext.PRONAT_GastosEtapaFrijol.Add(gasto);
            }

            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> EliminarEspeciesInstrumentoMielMeliponiona(List<PRONAT_InstrumentoMielMeliponinaEspecieDTO> especies, long idInstrumento)
        {
            var idsEspecies = especies.Select(t => t.iIdMielMeliponinaEspecie).ToList();
            await _dbContext.PRONAT_InstrumentoMielMeliponinaEspecie
            .Where(p => !idsEspecies.Contains(p.iIdMielMeliponinaEspecie) && p.iIdMielMeliponina == idInstrumento).ExecuteDeleteAsync();
            return true;
        }

        public async Task<bool> ActualizarEspecieInstrumentoMielMeliponina(PRONAT_InstrumentoMielMeliponinaEspecie item)
        {
            var existePractica = await _dbContext.PRONAT_InstrumentoMielMeliponinaEspecie.AnyAsync(p => p.iIdMielMeliponina == item.iIdMielMeliponina && p.iIdMielMeliponinaEspecie == item.iIdMielMeliponinaEspecie);
            if (existePractica)
            {
                _dbContext.Entry(item).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            }
            else
            {
                item.iIdMielMeliponinaEspecie = 0;
                _dbContext.PRONAT_InstrumentoMielMeliponinaEspecie.Add(item);
            }

            await _dbContext.SaveChangesAsync();

            return true;
        }

        // ========== NUEVOS MÉTODOS PARA GESTIÓN DE INSTRUMENTOS DE PROGRAMACIÓN ==========

        public async Task<int> CrearInstrumentoProgramacion(CrearInstrumentoProgramacionDTO item)
        {
            try
            {
                using var connection = _dbContext.Database.GetDbConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@iCveCultivoSistema", item.iCveCultivoSistema);
                parameters.Add("@iAnio", item.iAnio);
                parameters.Add("@iMes", item.iMes);
                parameters.Add("@bActivo", item.bActivo);
                parameters.Add("@iCveUsuarioRegistro", item.iCveUsuarioRegistro);
                parameters.Add("@iLimiteAsignaciones", item.iLimiteAsignaciones);
                parameters.Add("@dFechaLimiteCaptura", item.dFechaLimiteCaptura);
                parameters.Add("@iCveInstrumentoProgramacion", dbType: DbType.Int32, direction: ParameterDirection.Output);

                await connection.ExecuteAsync(
                    "SP_PRONAT_CrearInstrumentoProgramacion",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return parameters.Get<int>("@iCveInstrumentoProgramacion");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear instrumento de programación: {ex.Message}", ex);
            }
        }

        public async Task<bool> ActualizarEstadoInstrumento(ActualizarEstadoInstrumentoDTO item)
        {
            try
            {
                using var connection = _dbContext.Database.GetDbConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@iCveInstrumentoProgramacion", item.iCveInstrumentoProgramacion);
                parameters.Add("@bActivo", item.bActivo);
                parameters.Add("@iCveUsuarioActualizacion", item.iCveUsuarioActualizacion);

                await connection.ExecuteAsync(
                    "SP_PRONAT_ActualizarEstadoInstrumento",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar estado del instrumento: {ex.Message}", ex);
            }
        }

        public async Task<object> ListarInstrumentosProgramacion(int? iCveCultivoSistema, int? iAnio, bool bSoloActivos)
        {
            try
            {
                using var connection = _dbContext.Database.GetDbConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@iCveCultivoSistema", iCveCultivoSistema);
                parameters.Add("@iAnio", iAnio);
                parameters.Add("@bSoloActivos", bSoloActivos);

                var result = await connection.QueryAsync<InstrumentoProgramacionListaDTO>(
                    "SP_PRONAT_ListarInstrumentosProgramacion",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al listar instrumentos de programación: {ex.Message}", ex);
            }
        }

        public async Task<List<InstrumentoAsignadoDTO>> ConsultarInstrumentosAsignados(FiltroInstrumentosAsignadosDTO filtro)
        {
            try
            {
                using var connection = _dbContext.Database.GetDbConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@iCveProductor", filtro.iCveProductor);
                parameters.Add("@iCveTecnico", filtro.iCveTecnico);
                parameters.Add("@iCveEca", filtro.iCveEca);
                parameters.Add("@bSoloActivos", filtro.bSoloActivos);

                var result = await connection.QueryAsync<InstrumentoAsignadoDTO>(
                    "SP_PRONAT_ConsultarInstrumentosAsignados",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al consultar instrumentos asignados: {ex.Message}", ex);
            }
        }

        
        public async Task<bool> InstrumentoCompletado(long iCveInstrumentoAsignacion)
        {
            var instrumentoActrual = _dbContext.PRONAT_InstrumentoAsignacion.FirstOrDefault(t => t.iCveInstrumentoProgramacion == iCveInstrumentoAsignacion);
            //_dbContext.Entry(item).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            await _dbContext.SaveChangesAsync();
            return true;
        }


        public async Task<PRONAT_InstrumentoMiel> ObtenerInstrumentoMiel(long iIdIntrumentoMiel)
        {
            return await _dbContext.PRONAT_InstrumentoMiel

                .Include(t => t.PRONAT_InstrumentoMiel_Apis)
                .Include(t => t.PRONAT_InstrumentoMiel_Meliponina)
                .Include(t => t.PRONAT_InstrumentoMielProductos)
                .Include(t => t.PRONAT_InstrumentoMielServicios)
                .Include(t => t.PRONAT_InstrumentoMiel_Apis).ThenInclude(a => a.PRONAT_InstrumentoMielApisMaterialAhumador)
                .Include(t => t.PRONAT_InstrumentoMiel_Apis).ThenInclude(a => a.PRONAT_InstrumentoMielApisPracticasAgroecologicas)
                .Include(t => t.PRONAT_InstrumentoMiel_Meliponina).ThenInclude(m => m.PRONAT_InstrumentoMielMeliponinaEspecie).ThenInclude(e => e.iIdCajaNavigation)
                .Include(t => t.PRONAT_InstrumentoMiel_Meliponina).ThenInclude(m => m.PRONAT_InstrumentoMielMeliponinaEspecie).ThenInclude(e => e.iIdPrimerColoniaNavigation)
                .Include(t => t.PRONAT_InstrumentoMiel_Meliponina).ThenInclude(m => m.PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas)
                .Include(t => t.PRONAT_InstrumentoMiel_Meliponina).ThenInclude(m => m.PRONAT_InstrMielMeliTratDentro)
                .Include(t => t.PRONAT_InstrumentoMiel_Meliponina).ThenInclude(m => m.PRONAT_InstrMielMeliTratFuera)
                /*
                .Include(t => t.iIdTexturaNavigation)
                .Include(t => t.iIdEspecieNavigation)
                .Include(t => t.iIdSemillaNavigation)
                .Include(t => t.iIdCategoriaSemillaNavigation)
                .Include(t => t.iIdColorSemillaNavigation)
                .Include(t => t.iIdVariedadSemillaNavigation)
                .Include(t => t.iIdHabitoCrecimientoNavigation)
                .Include(t => t.iIdArregloSiembraNavigation)
                .Include(t => t.iIdRegimenHidricoNavigation)
                .Include(t => t.iIdPorcentajeSiniestroNavigation)
                .Include(t => t.iIdDestinoProduccion1Navigation)
                .Include(t => t.iIdDestinoProduccion2Navigation)
                .Include(t => t.iIdDestinoProduccion3Navigation)
                .Include(t => t.PRONAT_EtapaPracticaFrijol).ThenInclude(e => e.iIdEtapaNavigation)
                .Include(t => t.PRONAT_EtapaPracticaFrijol).ThenInclude(t => t.iIdTipoManejoNavigation)
                .Include(t => t.PRONAT_EtapaPracticaFrijol).ThenInclude(i => i.iIdInsumoNavigation)
                .Include(t => t.PRONAT_EtapaPracticaFrijol).ThenInclude(m => m.iIdMesNavigation)
                .Include(t => t.PRONAT_EtapaPracticaFrijol).ThenInclude(u => u.iIdUnidadNavigation)
                .Include(t => t.PRONAT_EtapaPracticaFrijol).ThenInclude(p => p.iIdPracticaNavigation)
                .Include(s => s.PRONAT_InstrumentoFrijolTiposSiniestro)
                */
                .FirstOrDefaultAsync(i => i.iIdInstrumentoMiel == iIdIntrumentoMiel);

        }

        public async Task<bool> ActualizarInstrumentoMiel(PRONAT_InstrumentoMiel item)
        {
            try
            {
                _dbContext.Entry(item).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                var sas = ex.Message;
            }
            return true;
        }

        public async Task<bool> ActualizarInstrumentoMielApis(PRONAT_InstrumentoMiel_Apis item)
        {
            try
            {
                _dbContext.Entry(item).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                var sas = ex.Message;
            }
            return true;
        }

        public async Task<bool> ActualizarInstrumentoMielMeliponina(PRONAT_InstrumentoMiel_Meliponina item)
        {
            try
            {
                _dbContext.Entry(item).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                var sas = ex.Message;
            }
            return true;
        }

        public async Task<bool> ActualizarServiciosMiel(List<PRONAT_InstrumentoMielServiciosDTO> servicios)
        {
            var idsServicios = servicios.Select(t => t.iIdInstrumentoMielServicio).ToList();
            var idInstrumento = servicios.Select(t => t.iIdInstrumentoMiel).FirstOrDefault();
            //Eliminar los servicios borrados desde el front
            await _dbContext.PRONAT_InstrumentoMielServicios
            .Where(p => !idsServicios.Contains(p.iIdInstrumentoMielServicio) && p.iIdInstrumentoMiel == idInstrumento).ExecuteDeleteAsync();

            foreach (PRONAT_InstrumentoMielServiciosDTO itemTipo in servicios)
            {
                var existeServicio = await _dbContext.PRONAT_InstrumentoMielServicios.AnyAsync(p => p.iIdInstrumentoMielServicio == itemTipo.iIdInstrumentoMielServicio && p.iIdInstrumentoMiel == itemTipo.iIdInstrumentoMiel);
                if (!existeServicio)
                {
                    _dbContext.PRONAT_InstrumentoMielServicios.Add(new PRONAT_InstrumentoMielServicios { iIdInstrumentoMiel = itemTipo.iIdInstrumentoMiel, iIdServicio = itemTipo.iIdServicio, iIdInstrumentoMielServicio = 0 });
                }
            }

            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ActualizarProductosMiel(List<PRONAT_InstrumentoMielProductosDTO> productos)
        {
            var idsProductos = productos.Select(t => t.iIdInstrumentoMielProducto).ToList();
            var idInstrumento = productos.Select(t => t.iIdInstrumentoMiel).FirstOrDefault();
            //Eliminar los productos borrados desde el front
            await _dbContext.PRONAT_InstrumentoMielProductos
            .Where(p => !idsProductos.Contains(p.iIdInstrumentoMielProducto) && p.iIdInstrumentoMiel == idInstrumento).ExecuteDeleteAsync();

            foreach (PRONAT_InstrumentoMielProductosDTO itemTipo in productos)
            {
                var existeProducto = await _dbContext.PRONAT_InstrumentoMielProductos.AnyAsync(p => p.iIdInstrumentoMielProducto == itemTipo.iIdInstrumentoMielProducto && p.iIdInstrumentoMiel == itemTipo.iIdInstrumentoMiel);
                if (!existeProducto)
                {
                    _dbContext.PRONAT_InstrumentoMielProductos.Add(new PRONAT_InstrumentoMielProductos { iIdInstrumentoMiel = itemTipo.iIdInstrumentoMiel, iIdProducto = itemTipo.iIdProducto, iIdInstrumentoMielProducto = 0 });
                }
            }

            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ActualizarTratamientoDentroMeliponina(List<PRONAT_InstrMielMeliTratDentroDTO> tratDentro)
        {
            var idsTratamientos = tratDentro.Select(t => t.iIdInstMielMeliDentroCaja).ToList();
            var idInstrumento = tratDentro.Select(t => t.iIdInstrumentoMielMeli).FirstOrDefault();
            //Eliminar los tratamientos borrados desde el front
            await _dbContext.PRONAT_InstrMielMeliTratDentro
            .Where(p => !idsTratamientos.Contains(p.iIdInstMielMeliDentroCaja) && p.iIdInstrumentoMielMeli == idInstrumento).ExecuteDeleteAsync();

            foreach (PRONAT_InstrMielMeliTratDentroDTO itemTipo in tratDentro)
            {
                var existeTratamiento = await _dbContext.PRONAT_InstrMielMeliTratDentro.AnyAsync(p => p.iIdInstMielMeliDentroCaja == itemTipo.iIdInstMielMeliDentroCaja && p.iIdInstrumentoMielMeli == itemTipo.iIdInstrumentoMielMeli);
                if (!existeTratamiento)
                {
                    _dbContext.PRONAT_InstrMielMeliTratDentro.Add(new PRONAT_InstrMielMeliTratDentro { iIdInstrumentoMielMeli = itemTipo.iIdInstrumentoMielMeli, iIdTratamientoDentro = itemTipo.iIdTratamientoDentro, iIdInstMielMeliDentroCaja = 0 });
                }
            }

            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ActualizarTratamientoFueraMeliponina(List<PRONAT_InstrMielMeliTratFueraDTO> tratFuera)
        {
            var idsTratamientos = tratFuera.Select(t => t.iIdInstMielMeliFueraCaja).ToList();
            var idInstrumento = tratFuera.Select(t => t.iIdInstrumentoMielMeli).FirstOrDefault();
            //Eliminar los tratamientos borrados desde el front
            await _dbContext.PRONAT_InstrMielMeliTratFuera
            .Where(p => !idsTratamientos.Contains(p.iIdInstMielMeliFueraCaja) && p.iIdInstrumentoMielMeli == idInstrumento).ExecuteDeleteAsync();

            foreach (PRONAT_InstrMielMeliTratFueraDTO itemTipo in tratFuera)
            {
                var existeTratamiento = await _dbContext.PRONAT_InstrMielMeliTratFuera.AnyAsync(p => p.iIdInstMielMeliFueraCaja == itemTipo.iIdInstMielMeliFueraCaja && p.iIdInstrumentoMielMeli == itemTipo.iIdInstrumentoMielMeli);
                if (!existeTratamiento)
                {
                    _dbContext.PRONAT_InstrMielMeliTratFuera.Add(new PRONAT_InstrMielMeliTratFuera { iIdInstrumentoMielMeli = itemTipo.iIdInstrumentoMielMeli, iIdTratamientoFuera = itemTipo.iIdTratamientoFuera, iIdInstMielMeliFueraCaja = 0 });
                }
            }

            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ActualizarTratamientoDentroApis(List<PRONAT_InstrMielApisTratDentroDTO> tratDentro)
        {
            var idsTratamientos = tratDentro.Select(t => t.iIdInstMielApisDentroCaja).ToList();
            var idInstrumento = tratDentro.Select(t => t.iIdInstrumentoMielApis).FirstOrDefault();
            //Eliminar los tratamientos borrados desde el front
            await _dbContext.PRONAT_InstrMielApisTratDentro
            .Where(p => !idsTratamientos.Contains(p.iIdInstMielApisDentroCaja) && p.iIdInstrumentoMielApis == idInstrumento).ExecuteDeleteAsync();
            foreach (PRONAT_InstrMielApisTratDentroDTO itemTipo in tratDentro)
            {
                var existeTratamiento = await _dbContext.PRONAT_InstrMielApisTratDentro.AnyAsync(p => p.iIdInstMielApisDentroCaja == itemTipo.iIdInstMielApisDentroCaja && p.iIdInstrumentoMielApis == itemTipo.iIdInstrumentoMielApis);
                if (!existeTratamiento)
                {
                    _dbContext.PRONAT_InstrMielApisTratDentro.Add(new PRONAT_InstrMielApisTratDentro { iIdInstrumentoMielApis = itemTipo.iIdInstrumentoMielApis, iIdTratamientoDentro = itemTipo.iIdTratamientoDentro, iIdInstMielApisDentroCaja = 0 });
                }
            }

            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ActualizarTratamientoFueraApis(List<PRONAT_InstrMielApisTratFueraDTO> tratFuera)
        {
            var idsTratamientos = tratFuera.Select(t => t.iIdInstMielApisFueraCaja).ToList();
            var idInstrumento = tratFuera.Select(t => t.iIdInstrumentoMielApis).FirstOrDefault();
            //Eliminar los tratamientos borrados desde el front
            await _dbContext.PRONAT_InstrMielApisTratFuera
            .Where(p => !idsTratamientos.Contains(p.iIdInstMielApisFueraCaja) && p.iIdInstrumentoMielApis == idInstrumento).ExecuteDeleteAsync();
            foreach (PRONAT_InstrMielApisTratFueraDTO itemTipo in tratFuera)
            {
                var existeTratamiento = await _dbContext.PRONAT_InstrMielApisTratFuera.AnyAsync(p => p.iIdInstMielApisFueraCaja == itemTipo.iIdInstMielApisFueraCaja && p.iIdInstrumentoMielApis == itemTipo.iIdInstrumentoMielApis);
                if (!existeTratamiento)
                {
                    _dbContext.PRONAT_InstrMielApisTratFuera.Add(new PRONAT_InstrMielApisTratFuera { iIdInstrumentoMielApis = itemTipo.iIdInstrumentoMielApis, iIdTratamientoFuera = itemTipo.iIdTratamientoFuera, iIdInstMielApisFueraCaja = 0 });
                }
            }

            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ActualizarMaterialesMielApi(List<PRONAT_InstrumentoMielApisMaterialAhumadorDTO> materiales)
        {
            var idsMateriales = materiales.Select(t => t.iIdInstrumentoMielApisMaterialAhumador).ToList();
            var idInstrumento = materiales.Select(t => t.iIdInstrumentoMielApis).FirstOrDefault();
            //Eliminar los materiales borrados desde el front
            await _dbContext.PRONAT_InstrumentoMielApisMaterialAhumador
            .Where(p => !idsMateriales.Contains(p.iIdInstrumentoMielApisMaterialAhumador) && p.iIdInstrumentoMielApis == idInstrumento).ExecuteDeleteAsync();

            foreach (PRONAT_InstrumentoMielApisMaterialAhumadorDTO itemTipo in materiales)
            {
                var existeMaterial = await _dbContext.PRONAT_InstrumentoMielApisMaterialAhumador.AnyAsync(p => p.iIdInstrumentoMielApisMaterialAhumador == itemTipo.iIdInstrumentoMielApisMaterialAhumador && p.iIdInstrumentoMielApis == itemTipo.iIdInstrumentoMielApis);
                if (!existeMaterial)
                {
                    _dbContext.PRONAT_InstrumentoMielApisMaterialAhumador.Add(new PRONAT_InstrumentoMielApisMaterialAhumador { iIdInstrumentoMielApis = itemTipo.iIdInstrumentoMielApis, iIdMaterial = itemTipo.iIdMaterial, iIdInstrumentoMielApisMaterialAhumador = 0 });
                }
            }

            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ActualizarPracticasMielApi(List<PRONAT_InstrumentoMielApisPracticasAgroecologicasDTO> practicas)
        {
            var idsPracticas = practicas.Select(t => t.iIdIntMielApiPractica).ToList();
            var idInstrumento = practicas.Select(t => t.iIdIntMielApi).FirstOrDefault();
            //Eliminar las practicas borrados desde el front
            await _dbContext.PRONAT_InstrumentoMielApisPracticasAgroecologicas
            .Where(p => !idsPracticas.Contains(p.iIdIntMielApiPractica) && p.iIdIntMielApi == idInstrumento).ExecuteDeleteAsync();

            foreach (PRONAT_InstrumentoMielApisPracticasAgroecologicasDTO itemTipo in practicas)
            {
                var existePractica = await _dbContext.PRONAT_InstrumentoMielApisPracticasAgroecologicas.AnyAsync(p => p.iIdIntMielApiPractica == itemTipo.iIdIntMielApiPractica && p.iIdIntMielApi == itemTipo.iIdIntMielApi);
                if (!existePractica)
                {
                    _dbContext.PRONAT_InstrumentoMielApisPracticasAgroecologicas.Add(new PRONAT_InstrumentoMielApisPracticasAgroecologicas { iIdIntMielApi = itemTipo.iIdIntMielApi, iIdPractica = itemTipo.iIdPractica, iIdIntMielApiPractica = 0 });
                }
            }

            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ActualizarPracticasMielMeliponina(List<PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicasDTO> practicas)
        {
            var idsPracticas = practicas.Select(t => t.iIdIntMielMeliponinaPractica).ToList();
            var idInstrumento = practicas.Select(t => t.iIdIntMielMeliponina).FirstOrDefault();
            //Eliminar las practicas borrados desde el front
            await _dbContext.PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas
            .Where(p => !idsPracticas.Contains(p.iIdIntMielMeliponinaPractica) && p.iIdIntMielMeliponina == idInstrumento).ExecuteDeleteAsync();

            foreach (PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicasDTO itemTipo in practicas)
            {
                var existePractica = await _dbContext.PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas.AnyAsync(p => p.iIdIntMielMeliponinaPractica == itemTipo.iIdIntMielMeliponinaPractica && p.iIdIntMielMeliponina == itemTipo.iIdIntMielMeliponina);
                if (!existePractica)
                {
                    _dbContext.PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas.Add(new PRONAT_InstrumentoMielMeliponinaPracticasAgroecologicas { iIdIntMielMeliponina = itemTipo.iIdIntMielMeliponina, iIdPractica = itemTipo.iIdPractica, iIdIntMielMeliponinaPractica = 0 });
                }
            }
            try { 
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                var sas = ex.Message;
            }

            //await _dbContext.SaveChangesAsync();

            return true;
        }

        // ========== MÉTODOS PARA GESTIÓN DE ASIGNACIONES DE INSTRUMENTOS ==========

        public async Task<ValidarInstrumentoHijosResponseDTO> ValidarInstrumentoTieneHijos(ValidarInstrumentoHijosDTO item)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@iIdInstrumento", item.iIdInstrumento);
                parameters.Add("@iCveCultivoSistema", item.iCveCultivoSistema);
                parameters.Add("@totalRegistros", dbType: DbType.Int32, direction: ParameterDirection.Output);

                await connection.ExecuteAsync(
                    "SP_PRONAT_ValidarInstrumentoTieneHijos",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                int totalRegistros = parameters.Get<int>("@totalRegistros");

                return new ValidarInstrumentoHijosResponseDTO
                {
                    tieneHijos = totalRegistros > 0,
                    totalRegistros = totalRegistros,
                    mensaje = totalRegistros > 0 
                        ? $"El instrumento tiene {totalRegistros} registro(s) asociado(s)." 
                        : "El instrumento no tiene datos asociados y puede ser eliminado."
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al validar instrumento: {ex.Message}", ex);
            }
        }

        public async Task<bool> EliminarInstrumentoFisico(EliminarInstrumentoDTO item)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@iIdInstrumento", item.iIdInstrumento);
                parameters.Add("@iCveInstrumentoAsignacion", item.iCveInstrumentoAsignacion);
                parameters.Add("@iCveCultivoSistema", item.iCveCultivoSistema);
                parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion);
                parameters.Add("@forzarEliminacion", item.forzarEliminacion);

                await connection.ExecuteAsync(
                    "SP_PRONAT_EliminarInstrumentoFisico",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar instrumento: {ex.Message}", ex);
            }
        }

        public async Task<bool> CancelarInstrumento(CancelarInstrumentoDTO item)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@iCveInstrumentoAsignacion", item.iCveInstrumentoAsignacion);
                parameters.Add("@iCveUsuarioUltimaActualizacion", item.iCveUsuarioUltimaActualizacion);
                parameters.Add("@motivoCancelacion", item.motivoCancelacion);

                await connection.ExecuteAsync(
                    "SP_PRONAT_CancelarInstrumento",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al cancelar instrumento: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Obtener detalle de asignaciones para un instrumento de programación
        /// </summary>
        public async Task<List<InstrumentoAsignacionDetalleDTO>> ObtenerDetalleAsignacionesInstrumento(
            int iCveInstrumentoProgramacion,
            int? iCveCatEstatusAsignacion)
        {
            try
            {
                using var connection = new SqlConnection(ConnectionUtils.GetConnStr());
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@iCveInstrumentoProgramacion", iCveInstrumentoProgramacion);
                parameters.Add("@iCveCatEstatusAsignacion", iCveCatEstatusAsignacion);

                var resultado = await connection.QueryAsync<InstrumentoAsignacionDetalleDTO>(
                    "SP_PRONAT_ObtenerDetalleAsignacionesInstrumento",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return resultado.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener detalle de asignaciones: {ex.Message}", ex);
            }
        }
    }
}
