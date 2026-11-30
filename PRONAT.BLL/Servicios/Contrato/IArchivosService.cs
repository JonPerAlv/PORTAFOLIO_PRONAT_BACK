using Microsoft.AspNetCore.Mvc;
using PRONAT.DTO;
using PRONAT.Model;

namespace PRONAT.BLL.Servicios.Contrato
{
    public interface IArchivosService
    {
        Task<bool> UploadFile(ArchivosDTO? datosArchivo);
    }
}