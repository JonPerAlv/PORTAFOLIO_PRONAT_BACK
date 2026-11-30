using Dapper;
using Microsoft.Data.SqlClient;
using PRONAT.DAL.DBContext;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using PRONAT.DTO.Instrumentos;
using PRONAT.Utility;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace PRONAT.DAL.Repositorios
{
    public class Reportes_Repository : IReportesRepository
    {
        public Reportes_Repository(admin_PRONATContext context)
        {
        }

        public async Task<List<PRONAT_ReporteProductorDTO>> Leer_PRONAT_ReporteProductor()
        {
            List<PRONAT_ReporteProductorDTO> lista = new List<PRONAT_ReporteProductorDTO>();

            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                IEnumerable<PRONAT_ReporteProductorDTO> lst = await cn.QueryAsync<PRONAT_ReporteProductorDTO>(
                        "dbo.Leer_PRONAT_ReporteProductor",
                        commandType: CommandType.StoredProcedure
                    );

                lista = lst.ToList();
            }
            return lista;
        }

        public async Task<object> SP_PRONAT_ProductoresConVerificacion_Detalle(PRONAT_TecnicoDTO item)
        {
            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                var result = await cn.QueryAsync(
                        "dbo.SP_PRONAT_ProductoresConVerificacion_Detalle",
                        new { item.iCveEntidadFederativa, item.iCveTecnico, item.iCveUsuarioUltimaActualizacion },
                        commandType: CommandType.StoredProcedure
                    );

                return result;
            }
        }

        public async Task<object> SP_PRONAT_ProductoresConVerificacion_Resumen(PRONAT_TecnicoDTO item)
        {
            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                var result = await cn.QueryAsync(
                        "dbo.SP_PRONAT_ProductoresConVerificacion_Resumen",
                        new { item.iCveEntidadFederativa, item.iCveTecnico, item.iCveUsuarioUltimaActualizacion },
                        commandType: CommandType.StoredProcedure
                    );

                return result;
            }
        }

        public async Task<object> SP_PRONAT_ProductoresConAsignacion_Resumen(PRONAT_TecnicoDTO item)
        {
            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                var result = await cn.QueryAsync(
                        "dbo.SP_PRONAT_ProductoresConAsignacion_Resumen",
                        new { 
                            item.iCveEntidadFederativa, 
                            item.iCveTecnico, 
                            item.iCveUsuarioUltimaActualizacion,
                            iCveInstrumentoProgramacion = item.iCveInstrumentoProgramacion,
                            item.cFiltroTecnico,
                            item.cFiltroProductor,
                            item.cFiltroEstado,
                            item.cFiltroMunicipio,
                            item.iAnioCiclo,
                            item.iMesCiclo,
                            item.cFiltroCultivo,
                            item.cFiltroAsignacion
                        },
                        commandType: CommandType.StoredProcedure
                    );

                return result;
            }
        }

        public async Task<object> SP_PRONAT_ProductoresConAsignacion_Detalle(PRONAT_TecnicoDTO item)
        {
            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                
                // Si no hay paginación, devolver modo legacy (todos los registros)
                if (item.iStartRow == null || item.iPageSize == null)
                {
                    var resultLegacy = await cn.QueryAsync(
                            "dbo.SP_PRONAT_ProductoresConAsignacion_Detalle",
                            new {
                                item.iCveEntidadFederativa,
                                item.iCveTecnico,
                                item.iCveUsuarioUltimaActualizacion,
                                iCveInstrumentoProgramacion = item.iCveInstrumentoProgramacion,
                                iCveCultivoFiltro = item.iCveCultivoSistema,
                                iCveMunicipio = item.iCveMunicipio,
                                iCveCatEstatusAsignacion = item.iCveCatEstatusAsignacion,
                                iStartRow = 0,
                                iPageSize = 999999
                            },
                            commandType: CommandType.StoredProcedure
                        );
                    return resultLegacy;
                }

                // Modo paginado: el SP devuelve TotalRecords en cada fila
                var result = await cn.QueryAsync<dynamic>(
                        "dbo.SP_PRONAT_ProductoresConAsignacion_Detalle",
                        new {
                            item.iCveEntidadFederativa,
                            item.iCveTecnico,
                            item.iCveUsuarioUltimaActualizacion,
                            iCveInstrumentoProgramacion = item.iCveInstrumentoProgramacion,
                            iCveCultivoFiltro = item.iCveCultivoSistema,
                            iCveMunicipio = item.iCveMunicipio,
                            iCveCatEstatusAsignacion = item.iCveCatEstatusAsignacion,
                            // Paginación y ordenamiento
                            iStartRow = item.iStartRow,
                            iPageSize = item.iPageSize,
                            sSortColumn = item.sSortColumn,
                            sSortDirection = item.sSortDirection,
                            // Filtros adicionales
                            cFiltroTecnico = item.cFiltroTecnico,
                            cFiltroProductor = item.cFiltroProductor,
                            cFiltroEstado = item.cFiltroEstado,
                            cFiltroMunicipio = item.cFiltroMunicipio,
                            iAnioCiclo = item.iAnioCiclo,
                            iMesCiclo = item.iMesCiclo,
                            cFiltroCultivo = item.cFiltroCultivo,
                            cFiltroAsignacion = item.cFiltroAsignacion
                        },
                        commandType: CommandType.StoredProcedure
                    );

                var items = result.ToList();
                int totalRecords = items.Count > 0 ? (int)items[0].TotalRecords : 0;

                // Devolver objeto con estructura { items, totalRecords } para el frontend
                return new 
                {
                    items = items,
                    totalRecords = totalRecords
                };
            }
        }

        // Método optimizado para KPIs - Solo devuelve contadores
        public async Task<object> SP_PRONAT_ProductoresConAsignacion_KPIs(PRONAT_TecnicoDTO item)
        {
            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                var result = await cn.QueryFirstOrDefaultAsync(
                        "dbo.SP_PRONAT_ProductoresConAsignacion_KPIs",
                        new {
                            item.iCveEntidadFederativa,
                            item.iCveTecnico,
                            item.iCveUsuarioUltimaActualizacion,
                            iCveInstrumentoProgramacion = item.iCveInstrumentoProgramacion,
                            iCveCultivoFiltro = item.iCveCultivoSistema,
                            iCveMunicipio = item.iCveMunicipio,
                            iCveCatEstatusAsignacion = item.iCveCatEstatusAsignacion,
                            // Filtros adicionales
                            cFiltroTecnico = item.cFiltroTecnico,
                            cFiltroProductor = item.cFiltroProductor,
                            cFiltroEstado = item.cFiltroEstado,
                            cFiltroMunicipio = item.cFiltroMunicipio,
                            iAnioCiclo = item.iAnioCiclo,
                            iMesCiclo = item.iMesCiclo,
                            cFiltroCultivo = item.cFiltroCultivo,
                            cFiltroAsignacion = item.cFiltroAsignacion
                        },
                        commandType: CommandType.StoredProcedure
                    );
                return result;
            }
        }

        // ========== NUEVOS MÉTODOS PARA REPORTES DE INSTRUMENTOS ==========

        public async Task<List<ProductorColmenasGanadoDTO>> ReporteProductoresColmenasGanado(FiltroReporteColmenasGanadoDTO filtro)
        {
            List<ProductorColmenasGanadoDTO> lista = new List<ProductorColmenasGanadoDTO>();

            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                IEnumerable<ProductorColmenasGanadoDTO> lst = await cn.QueryAsync<ProductorColmenasGanadoDTO>(
                        "dbo.SP_PRONAT_ReporteProductoresColmenasGanado",
                        new { 
                            filtro.iCveEntidadFederativa, 
                            filtro.iCveMunicipio, 
                            filtro.iTipoReporte 
                        },
                        commandType: CommandType.StoredProcedure
                    );

                lista = lst.ToList();
            }
            return lista;
        }

        public async Task<List<ResumenProductorColmenasGanadoDTO>> ResumenProductoresColmenasGanado()
        {
            List<ResumenProductorColmenasGanadoDTO> lista = new List<ResumenProductorColmenasGanadoDTO>();

            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                IEnumerable<ResumenProductorColmenasGanadoDTO> lst = await cn.QueryAsync<ResumenProductorColmenasGanadoDTO>(
                        "dbo.SP_PRONAT_ResumenProductoresColmenasGanado",
                        commandType: CommandType.StoredProcedure
                    );

                lista = lst.ToList();
            }
            return lista;
        }

        public async Task<List<object>> ReporteGeneralInstrumentosCSV()
        {
            List<object> lista = new List<object>();

            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                IEnumerable<dynamic> lst = await cn.QueryAsync<dynamic>(
                        "SELECT * FROM V_ReporteGeneralInstrumentos",
                        commandType: CommandType.Text
                    );

                lista = lst.Cast<object>().ToList();
            }
            return lista;
        }

        public async Task<List<object>> PadronGeneral()
        {
            List<object> lista = new List<object>();

            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                IEnumerable<dynamic> lst = await cn.QueryAsync<dynamic>(
                        "dbo.SP_PRONAT_PadronGeneral",
                        commandType: CommandType.StoredProcedure
                    );

                lista = lst.Cast<object>().ToList();
            }
            return lista;
        }

        // ========== EXPORTACIÓN DE TABLAS COMPLETAS ==========

        public async Task<List<object>> TablaProductores()
        {
            List<object> lista = new List<object>();

            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                IEnumerable<dynamic> lst = await cn.QueryAsync<dynamic>(
                        "SELECT * FROM PRONAT_Productor",
                        commandType: CommandType.Text
                    );

                lista = lst.Cast<object>().ToList();
            }
            return lista;
        }

        public async Task<List<object>> TablaTecnicos()
        {
            List<object> lista = new List<object>();

            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                IEnumerable<dynamic> lst = await cn.QueryAsync<dynamic>(
                        "SELECT * FROM PRONAT_Tecnico",
                        commandType: CommandType.Text
                    );

                lista = lst.Cast<object>().ToList();
            }
            return lista;
        }

        public async Task<List<object>> TablaECAs()
        {
            List<object> lista = new List<object>();

            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                IEnumerable<dynamic> lst = await cn.QueryAsync<dynamic>(
                        "SELECT * FROM PRONAT_ECA",
                        commandType: CommandType.Text
                    );

                lista = lst.Cast<object>().ToList();
            }
            return lista;
        }

        public async Task<List<object>> TablaPredios()
        {
            List<object> lista = new List<object>();

            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                IEnumerable<dynamic> lst = await cn.QueryAsync<dynamic>(
                        "SELECT * FROM PRONAT_Predio",
                        commandType: CommandType.Text
                    );

                lista = lst.Cast<object>().ToList();
            }
            return lista;
        }

        public async Task<List<object>> RelacionTecnicoProductor()
        {
            List<object> lista = new List<object>();

            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                IEnumerable<dynamic> lst = await cn.QueryAsync<dynamic>(
                        "SELECT * FROM PRONAT_Tecnico_Productor",
                        commandType: CommandType.Text
                    );

                lista = lst.Cast<object>().ToList();
            }
            return lista;
        }

        public async Task<List<object>> RelacionECAProductor()
        {
            List<object> lista = new List<object>();

            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                IEnumerable<dynamic> lst = await cn.QueryAsync<dynamic>(
                        "SELECT * FROM PRONAT_ECA_PRODUCTOR",
                        commandType: CommandType.Text
                    );

                lista = lst.Cast<object>().ToList();
            }
            return lista;
        }

        public async Task<List<object>> RelacionTecnicoECA()
        {
            List<object> lista = new List<object>();

            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                IEnumerable<dynamic> lst = await cn.QueryAsync<dynamic>(
                        "SELECT * FROM PRONAT_Tecnico_ECA",
                        commandType: CommandType.Text
                    );

                lista = lst.Cast<object>().ToList();
            }
            return lista;
        }

        public async Task<List<object>> RelacionProductorPredio()
        {
            List<object> lista = new List<object>();

            using (var cn = new SqlConnection(ConnectionUtils.GetConnStr()))
            {
                await cn.OpenAsync();
                IEnumerable<dynamic> lst = await cn.QueryAsync<dynamic>(
                        "SELECT * FROM PRONAT_Productor_Predio",
                        commandType: CommandType.Text
                    );

                lista = lst.Cast<object>().ToList();
            }
            return lista;
        }
    }
}
