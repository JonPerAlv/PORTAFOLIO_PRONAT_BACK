using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using PRONAT.Model;

namespace PRONAT.BLL.Servicios
{
    public class ArchivosService : IArchivosService
    {

        private readonly IMapper _mapper;
        private readonly IGenericRepository<MIG_EstatusPage> _mIG_EstatusPage;
        private readonly IGenericRepository<Cat_PerfilAcademico> _iCat_PerfilAcademico;





        public ArchivosService(
            IGenericRepository<MIG_EstatusPage> mIG_EstatusPage,
                      IGenericRepository<Cat_PerfilAcademico> iCat_PerfilAcademico,

            IMapper mapper)
        {
            _mIG_EstatusPage = mIG_EstatusPage;
            _iCat_PerfilAcademico = iCat_PerfilAcademico;

            _mapper = mapper;

        }



        public async Task<bool> UploadFile(ArchivosDTO datosArchivo)
        {
            if (datosArchivo.file == null || datosArchivo.file.Length == 0)
                return false;

            // Validaciones
            if (datosArchivo.iTipoArchivo == null || (datosArchivo.iTipoArchivo != 1 && datosArchivo.iTipoArchivo != 2))
                throw new ArgumentException("Tipo de archivo no válido");

            if (string.IsNullOrWhiteSpace(datosArchivo.cCURP))
                throw new ArgumentException("La CURP no puede estar vacía");

            try
            {
                string baseFolder = datosArchivo.iTipoArchivo switch
                {
                    1 => @"C:\FilesPRONAT\Fotos",
                    2 => @"C:\FilesPRONAT\Evidencias",
                    _ => throw new ArgumentException("Tipo de archivo no soportado")
                };

                string userFolder = Path.Combine(baseFolder, datosArchivo.cCURP);
                string fileExtension = Path.GetExtension(datosArchivo.file.FileName);
                string originalFileName = $"{datosArchivo.cCURP}{fileExtension}";
                string finalFilePath = Path.Combine(userFolder, originalFileName);

                EnsureDirectoryExists(baseFolder);
                EnsureDirectoryExists(userFolder);

                finalFilePath = HandleExistingFile(finalFilePath);

                // Guardar en BD (implementa según tus entidades)
                await GuardarEnBaseDeDatos(datosArchivo, finalFilePath);

                await SaveFileToDisk(datosArchivo.file, finalFilePath);

                return true;
            }
            catch (Exception ex)
            {
                // Loggear el error
                return false;
            }
        }

        private async Task GuardarEnBaseDeDatos(ArchivosDTO datos, string rutaArchivo)
        {
            //var archivoEntity = new Archivo
            //{
            //    CURP = datos.cCURP,
            //    Ruta = rutaArchivo,
            //    TipoArchivo = datos.iTipoArchivo,
            //    FechaRegistro = DateTime.Now
            //};

            //await _dbContext.Archivos.AddAsync(archivoEntity);
            //await _dbContext.SaveChangesAsync();
        }
        // Función reutilizable para verificar/crear directorios
        private void EnsureDirectoryExists(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }

        // Función reutilizable para manejar archivos existentes
        private string HandleExistingFile(string filePath)
        {
            if (System.IO.File.Exists(filePath))
            {
                string directory = Path.GetDirectoryName(filePath);
                string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filePath);
                string extension = Path.GetExtension(filePath);
                string timestamp = DateTime.Now.ToString("yyMMddHHmm");

                string newFileName = $"{fileNameWithoutExtension}_{timestamp}{extension}";
                return Path.Combine(directory, newFileName);
            }
            return filePath;
        }

        // Función reutilizable para guardar en BD
        private async Task SaveFileToDatabase(ArchivosDTO datosArchivo, string filePath)
        {
            // Implementa tu lógica específica para guardar en BD aquí
            // Ejemplo:
            /*
            var archivoEntity = new Archivo
            {
                Curp = datosArchivo.cCURP,
                RutaArchivo = filePath,
                TipoArchivo = datosArchivo.iTipoArchivo,
                FechaRegistro = DateTime.Now
            };

            await _dbContext.Archivos.AddAsync(archivoEntity);
            await _dbContext.SaveChangesAsync();
            */

            // Simulando una operación de BD
            await Task.Delay(100);
        }

        // Función reutilizable para guardar en disco (versión con IFormFile)
        private async Task SaveFileToDisk(IFormFile file, string filePath)
        {
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
        }
    }
}
