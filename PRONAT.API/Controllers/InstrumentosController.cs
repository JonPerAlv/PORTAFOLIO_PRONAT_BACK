using Microsoft.AspNetCore.Mvc;
using PRONAT.BLL.Servicios;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DTO;
using PRONAT.DTO.Instrumentos;
using PRONAT.Utility;

namespace PRONAT.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstrumentosController : ControllerBase
    {
        private readonly IInstrumentoService _instrumentoService;
        public InstrumentosController(IInstrumentoService instrumentoService)
        {
            _instrumentoService = instrumentoService;
        }

        // ========== NUEVOS ENDPOINTS PARA GESTIÓN DE INSTRUMENTOS ==========

        /// <summary>
        /// Crear un nuevo instrumento de programación
        /// </summary>
        [HttpPost]
        [Route("CrearInstrumentoProgramacion")]
        public async Task<IActionResult> CrearInstrumentoProgramacion([FromBody] CrearInstrumentoProgramacionDTO item)
        {
            var rsp = new Response<int>();
            try
            {
                rsp.status = true;
                rsp.msg = "Instrumento de programación creado exitosamente";
                rsp.value = await _instrumentoService.CrearInstrumentoProgramacion(item);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        /// <summary>
        /// Actualizar estado de un instrumento de programación
        /// </summary>
        [HttpPut]
        [Route("ActualizarEstadoInstrumento")]
        public async Task<IActionResult> ActualizarEstadoInstrumento([FromBody] ActualizarEstadoInstrumentoDTO item)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.status = true;
                rsp.msg = "Estado del instrumento actualizado exitosamente";
                rsp.value = await _instrumentoService.ActualizarEstadoInstrumento(item);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        /// <summary>
        /// Actualizar una programación existente (campos nuleables)
        /// </summary>
        [HttpPut]
        [Route("ActualizarInstrumentoProgramacion")]
        public async Task<IActionResult> ActualizarInstrumentoProgramacion([FromBody] ActualizarInstrumentoProgramacionDTO item)
        {
            var rsp = new Response<bool>();
            try
            {
                // Log incoming payload for debugging update vs create issues
                try
                {
                    var payload = System.Text.Json.JsonSerializer.Serialize(item);
                    System.Console.WriteLine($"[InstrumentosController] ActualizarInstrumentoProgramacion payload: {payload}");
                }
                catch { }

                rsp.status = true;
                rsp.msg = "Instrumento de programación actualizado exitosamente";
                rsp.value = await _instrumentoService.ActualizarInstrumentoProgramacion(item);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        /// <summary>
        /// Listar instrumentos de programación
        /// </summary>
        [HttpGet]
        [Route("ListarInstrumentosProgramacion")]
        public async Task<IActionResult> ListarInstrumentosProgramacion(
            [FromQuery] int? iCveCultivoSistema = null,
            [FromQuery] int? iAnio = null,
            [FromQuery] bool bSoloActivos = true)
        {
            var rsp = new Response<object>();
            try
            {
                rsp.status = true;
                rsp.msg = "Lista de instrumentos obtenida exitosamente";
                rsp.value = await _instrumentoService.ListarInstrumentosProgramacion(iCveCultivoSistema, iAnio, bSoloActivos);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        /// <summary>
        /// Consultar instrumentos asignados
        /// </summary>
        [HttpPost]
        [Route("ConsultarInstrumentosAsignados")]
        public async Task<IActionResult> ConsultarInstrumentosAsignados([FromBody] FiltroInstrumentosAsignadosDTO filtro)
        {
            var rsp = new Response<List<InstrumentoAsignadoDTO>>();
            try
            {
                rsp.status = true;
                rsp.msg = "Instrumentos asignados obtenidos exitosamente";
                rsp.value = await _instrumentoService.ConsultarInstrumentosAsignados(filtro);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        /// <summary>
        /// Obtener detalle de asignaciones para un instrumento de programación
        /// </summary>
        [HttpGet]
        [Route("ObtenerDetalleAsignacionesInstrumento")]
        public async Task<IActionResult> ObtenerDetalleAsignacionesInstrumento(
            [FromQuery] int iCveInstrumentoProgramacion,
            [FromQuery] int? iCveCatEstatusAsignacion = null)
        {
            var rsp = new Response<List<InstrumentoAsignacionDetalleDTO>>();
            try
            {
                rsp.status = true;
                rsp.msg = "Detalle de asignaciones obtenido exitosamente";
                rsp.value = await _instrumentoService.ObtenerDetalleAsignacionesInstrumento(iCveInstrumentoProgramacion, iCveCatEstatusAsignacion);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        [HttpGet]
        [Route("Leer_InstrumentoMaiz/{iIdIntrumentoMaiz:long}/asignacion/{iCveInstrumentoAsignacion:long}")]
        public async Task<IActionResult> Leer_InstrumentoMaiz([FromRoute] long iIdIntrumentoMaiz, long iCveInstrumentoAsignacion)
        {
            var rsp = new Response<InstrumentoMaizDatosGenerales>();
            try
            {
                rsp.status = true;
                rsp.msg = "PRONAT/Leer_InstrumentoMaiz Exitoso";
                rsp.value = await _instrumentoService.ObtenerInstrumentoMaiz(iIdIntrumentoMaiz, iCveInstrumentoAsignacion);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        [HttpPut]
        [Route("ActualizarInstrumentoMaiz/{iCveInstrumentoAsignacion:long}")]
        public async Task<IActionResult> ActualizarInstrumentoMaiz([FromBody] PRONAT_InstrumentoMaizDTO item, long iCveInstrumentoAsignacion)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.status = true;
                rsp.msg = "PRONAT/ActualizarInstrumentoMaiz Exitoso";
                rsp.value = await _instrumentoService.ActualizarInstrumentoMaiz(item, iCveInstrumentoAsignacion);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }




        [HttpGet]
        [Route("Leer_InstrumentoLeche/{iIdIntrumentoLeche:long}/asignacion/{iCveInstrumentoAsignacion:long}")]
        public async Task<IActionResult> Leer_InstrumentoLeche([FromRoute] long iIdIntrumentoLeche, long iCveInstrumentoAsignacion)
        {
            var rsp = new Response<InstrumentoLecheDatosGenerales>();
            try
            {
                rsp.status = true;
                rsp.msg = "PRONAT/Leer_InstrumentoLeche Exitoso";
                rsp.value = await _instrumentoService.ObtenerInstrumentoLeche(iIdIntrumentoLeche, iCveInstrumentoAsignacion);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        [HttpPut]
        [Route("ActualizarInstrumentoLeche/{iCveInstrumentoAsignacion:long}")]
        public async Task<IActionResult> ActualizarInstrumentoLeche([FromBody] PRONAT_InstrumentoLecheDTO item, long iCveInstrumentoAsignacion)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.status = true;
                rsp.msg = "PRONAT/ActualizarInstrumentoLeche Exitoso";
                rsp.value = await _instrumentoService.ActualizarInstrumentoLeche(item, iCveInstrumentoAsignacion);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        


        [HttpGet]
        [Route("Leer_InstrumentoFrijol/{iIdIntrumentoFrijol:long}/asignacion/{iCveInstrumentoAsignacion:long}")]
        public async Task<IActionResult> Leer_InstrumentoFrijol([FromRoute] long iIdIntrumentoFrijol, long iCveInstrumentoAsignacion)
        {
            var rsp = new Response<InstrumentoFrijolDatosGenerales>();
            try
            {
                rsp.status = true;
                rsp.msg = "PRONAT/Leer_InstrumentoFrijol Exitoso";
                rsp.value = await _instrumentoService.ObtenerInstrumentoFrijol(iIdIntrumentoFrijol, iCveInstrumentoAsignacion);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        [HttpPut]
        [Route("ActualizarInstrumentoFrijol/{iCveInstrumentoAsignacion:long}")]
        public async Task<IActionResult> ActualizarInstrumentoFrijol([FromBody] PRONAT_InstrumentoFrijolDTO item, long iCveInstrumentoAsignacion)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.status = true;
                rsp.msg = "PRONAT/ActualizarInstrumentoFrijol Exitoso";
                rsp.value = await _instrumentoService.ActualizarInstrumentoFrijol(item, iCveInstrumentoAsignacion);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        [HttpGet]
        [Route("PRONAT_DatosGeneralesInstrumento/tecnico/{iCveTecnico}/productor/{iCveProductor}/eca/{iCveEca}/predio/{iCvePredio}")]
        public async Task<IActionResult> PRONAT_DatosGeneralesInstrumento(int iCveTecnico, int iCveProductor, int iCveEca, int iCvePredio)
        {
            var rsp = new Response<object>();
            try
            {
                rsp.status = true;
                rsp.msg = "PRONAT/PRONAT_DatosGeneralesInstrumento Exitoso";
                rsp.value = await _instrumentoService.DatosGeneralesInstrumento(iCveTecnico, iCveProductor, iCveEca, iCvePredio);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }


        [HttpGet]
        [Route("Leer_InstrumentoMiel/{iIdIntrumentoMiel:long}/asignacion/{iCveInstrumentoAsignacion:long}")]
        public async Task<IActionResult> Leer_InstrumentoMiel([FromRoute] long iIdIntrumentoMiel, long iCveInstrumentoAsignacion)
        {
            var rsp = new Response<InstrumentoMielDatosGenerales>();
            try
            {
                rsp.status = true;
                rsp.msg = "PRONAT/Leer_InstrumentoMiel Exitoso";
                rsp.value = await _instrumentoService.ObtenerInstrumentoMielApi(iIdIntrumentoMiel, iCveInstrumentoAsignacion);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        [HttpGet]
        [Route("Leer_InstrumentoMielMeliponina/{iIdIntrumentoMiel:long}/asignacion/{iCveInstrumentoAsignacion:long}")]
        public async Task<IActionResult> Leer_InstrumentoMielMeliponina([FromRoute] long iIdIntrumentoMiel, long iCveInstrumentoAsignacion)
        {
            var rsp = new Response<InstrumentoMielDatosGenerales>();
            try
            {
                rsp.status = true;
                rsp.msg = "PRONAT/Leer_InstrumentoMielMeliponina Exitoso";
                rsp.value = await _instrumentoService.ObtenerInstrumentoMielMeliponina(iIdIntrumentoMiel, iCveInstrumentoAsignacion);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        [HttpPut]
        [Route("ActualizarInstrumentoMielApis/{iCveInstrumentoAsignacion:long}")]
        public async Task<IActionResult> ActualizarInstrumentoMielApis([FromBody] InstrumentoMielApis item, long iCveInstrumentoAsignacion)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.status = true;
                rsp.msg = "PRONAT/ActualizarInstrumentoMielApis Exitoso";
                rsp.value = await _instrumentoService.ActualizarInstrumentoMielApis(item, iCveInstrumentoAsignacion);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        [HttpPut]
        [Route("ActualizarInstrumentoMielMeliponina/{iCveInstrumentoAsignacion:long}")]
        public async Task<IActionResult> ActualizarInstrumentoMielMeliponina([FromBody] InstrumentoMielMeliponinas item, long iCveInstrumentoAsignacion)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.status = true;
                rsp.msg = "PRONAT/ActualizarInstrumentoMielMeliponina Exitoso";
                rsp.value = await _instrumentoService.ActualizarInstrumentoMielMeliponina(item, iCveInstrumentoAsignacion);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        // ========== ENDPOINTS PARA GESTIÓN DE ASIGNACIONES DE INSTRUMENTOS ==========

        /// <summary>
        /// Validar si un instrumento tiene datos en tablas hijas
        /// </summary>
        [HttpPost]
        [Route("ValidarInstrumentoTieneHijos")]
        public async Task<IActionResult> ValidarInstrumentoTieneHijos([FromBody] ValidarInstrumentoHijosDTO item)
        {
            var rsp = new Response<ValidarInstrumentoHijosResponseDTO>();
            try
            {
                rsp.status = true;
                rsp.msg = "Validación completada exitosamente";
                rsp.value = await _instrumentoService.ValidarInstrumentoTieneHijos(item);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        /// <summary>
        /// Eliminar un instrumento físicamente (con validación de datos hijos)
        /// </summary>
        [HttpDelete]
        [Route("EliminarInstrumentoFisico")]
        public async Task<IActionResult> EliminarInstrumentoFisico([FromBody] EliminarInstrumentoDTO item)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.status = true;
                rsp.msg = "Instrumento eliminado exitosamente";
                rsp.value = await _instrumentoService.EliminarInstrumentoFisico(item);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        /// <summary>
        /// Cancelar un instrumento (cambiar estatus sin eliminar datos)
        /// </summary>
        [HttpPut]
        [Route("CancelarInstrumento")]
        public async Task<IActionResult> CancelarInstrumento([FromBody] CancelarInstrumentoDTO item)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.status = true;
                rsp.msg = "Instrumento cancelado exitosamente";
                rsp.value = await _instrumentoService.CancelarInstrumento(item);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        [HttpPut]
        [Route("CompletarInstrumentoMaiz/{iCveInstrumentoAsignacion:long}")]
        public async Task<IActionResult> CompletarInstrumentoMaiz([FromBody] PRONAT_InstrumentoMaizDTO item, [FromRoute] long iCveInstrumentoAsignacion)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.status = true;
                rsp.msg = "Instrumento completado exitosamente";
                rsp.value = await _instrumentoService.CompletarInstrumentoAsignacionMaiz(item, iCveInstrumentoAsignacion);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        [HttpPut]
        [Route("CompletarInstrumentoFrijol/{iCveInstrumentoAsignacion:long}")]
        public async Task<IActionResult> CompletarInstrumentoFrijol([FromBody] PRONAT_InstrumentoFrijolDTO item, [FromRoute] long iCveInstrumentoAsignacion)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.status = true;
                rsp.msg = "Instrumento completado exitosamente";
                rsp.value = await _instrumentoService.CompletarInstrumentoAsignacionFrijol(item, iCveInstrumentoAsignacion);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        [HttpPut]
        [Route("CompletarInstrumentoLeche/{iCveInstrumentoAsignacion:long}")]
        public async Task<IActionResult> CompletarInstrumentoLeche([FromBody] PRONAT_InstrumentoLecheDTO item, [FromRoute] long iCveInstrumentoAsignacion)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.status = true;
                rsp.msg = "Instrumento completado exitosamente";
                rsp.value = await _instrumentoService.CompletarInstrumentoAsignacionLeche(item, iCveInstrumentoAsignacion);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        [HttpPut]
        [Route("CompletarInstrumentoMielApi/{iCveInstrumentoAsignacion:long}")]
        public async Task<IActionResult> CompletarInstrumentoMielApi([FromBody] InstrumentoMielApis item, [FromRoute] long iCveInstrumentoAsignacion)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.status = true;
                rsp.msg = "Instrumento completado exitosamente";
                rsp.value = await _instrumentoService.CompletarInstrumentoAsignacionMielApi(item, iCveInstrumentoAsignacion);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

        [HttpPut]
        [Route("CompletarInstrumentoMielMeliponina/{iCveInstrumentoAsignacion:long}")]
        public async Task<IActionResult> CompletarInstrumentoMielMeliponina([FromBody] InstrumentoMielMeliponinas item, [FromRoute] long iCveInstrumentoAsignacion)
        {
            var rsp = new Response<bool>();
            try
            {
                rsp.status = true;
                rsp.msg = "Instrumento completado exitosamente";
                rsp.value = await _instrumentoService.CompletarInstrumentoAsignacionMielMeliponinas(item, iCveInstrumentoAsignacion);
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
            }
            return Ok(rsp);
        }

    }
}
