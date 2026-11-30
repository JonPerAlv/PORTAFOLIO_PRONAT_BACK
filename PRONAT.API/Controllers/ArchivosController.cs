using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PRONAT.BLL.Servicios;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DTO;
using PRONAT.Utility;

namespace PRONAT.API.Controllers
{


    [ApiController]
    [Route("api/[controller]")]
    public class ArchivosController : BaseApiController
    {
        private readonly IArchivosService _iArchivosService;

        public ArchivosController(IArchivosService iArchivosService)
        {
            _iArchivosService = iArchivosService;
        }


     


        [HttpPost("UploadFile")]
        public async Task<IActionResult> UploadFile([FromForm] ArchivosDTO datosArchivo)
        {
            if (datosArchivo == null)
                return BadRequest("El objeto datosArchivo no puede ser nulo");

            if (datosArchivo.file == null || datosArchivo.file.Length == 0)
                return BadRequest("No se ha enviado ningún archivo o está vacío");

            return await HandleAsync(async () => await _iArchivosService.UploadFile(datosArchivo), "Archivos/UploadFile Exitoso");
        }
        //[HttpGet("image/{productoId}")]
        //public IActionResult GetImage(int productoId)
        //{
        //    var producto = 1;//_context.Productos.Find(productoId);
        //    if (producto == null || string.IsNullOrEmpty(producto.ImagenUrl))
        //        return NotFound();

        //    var imagePath = Path.Combine(_env.ContentRootPath, producto.ImagenUrl.TrimStart('/'));

        //    if (!System.IO.File.Exists(imagePath))
        //        return NotFound();

        //    var imageFileStream = System.IO.File.OpenRead(imagePath);
        //    return File(imageFileStream, $"image/{Path.GetExtension(imagePath).Replace(".", "")}");
        //}
    }
}