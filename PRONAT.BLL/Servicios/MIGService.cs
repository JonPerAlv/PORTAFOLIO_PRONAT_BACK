using AutoMapper;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DAL.Repositorios;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using PRONAT.Model;

namespace PRONAT.BLL.Servicios
{
    public class MIGService : IMIGService
    {
       
        private readonly IMapper _mapper;
        private readonly IGenericRepository<MIG_EstatusPage> _mIG_EstatusPage;
        private readonly IGenericRepository<Cat_PerfilAcademico> _iCat_PerfilAcademico;
        private readonly IMIG_Repository _iMIG_Repository;


        public MIGService(
                        IMIG_Repository iMIG_Repository,

            IGenericRepository<MIG_EstatusPage> mIG_EstatusPage,
                      IGenericRepository<Cat_PerfilAcademico> iCat_PerfilAcademico,

            IMapper mapper)
        {
            _iMIG_Repository= iMIG_Repository;
            _mIG_EstatusPage = mIG_EstatusPage;
            _iCat_PerfilAcademico = iCat_PerfilAcademico;

            _mapper = mapper;

        }

        public async Task<bool> Editar_Cat_PerfilAcademico(Cat_PerfilAcademicoDTO item)
        {
            try
            {
                var elementoOriginal = await _iCat_PerfilAcademico.Obtener(c => c.iCvePerfilAcademico == item.iCvePerfilAcademico);
                if (elementoOriginal != null)
                {
                    elementoOriginal.cDescPerfilAcademico = item.cDescPerfilAcademico;
                    elementoOriginal.bActivo = (bool)item.bActivo;

                    await _iCat_PerfilAcademico.Editar(elementoOriginal);

                    return true;
                }
            }
            catch
            {
                throw;
            }
            return false;
        }


        public async Task<bool> Editar_MIG_CatEstatusPage(MIG_CatEstatusPageDTO item)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> Editar_MIG_CatEstatusRol(MIG_CatEstatusRolDTO item)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> Editar_MIG_CatEstatusUsuarios(MIG_CatEstatusUsuariosDTO item)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> Editar_MIG_CatHerramienta(MIG_CatHerramientaDTO item)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> Editar_MIG_CatPagina(MIG_CatPaginaDTO item)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> Editar_MIG_CatRol(MIG_CatRolDTO item)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Cat_PerfilAcademicoDTO>> Leer_Cat_PerfilAcademico()
        {
            try
            {
                var qry = await _iCat_PerfilAcademico.Consultar(); // Cambiar a _iCat_PerfilAcademico según corresponda
                var resultado = qry.ToList().OrderBy(r => r.cDescPerfilAcademico);
                return _mapper.Map<List<Cat_PerfilAcademicoDTO>>(resultado);
            }
            catch
            {
                throw;
            }
        }


        public async Task<List<MIG_CatEstatusPageDTO>> Leer_MIG_CatEstatusPage()
        {
            throw new NotImplementedException();
        }

        public async Task<List<MIG_CatEstatusRolDTO>> Leer_MIG_CatEstatusRol()
        {
            throw new NotImplementedException();
        }

        public async Task<List<MIG_CatEstatusUsuariosDTO>> Leer_MIG_CatEstatusUsuarios()
        {
            throw new NotImplementedException();
        }

        public async Task<List<MIG_CatHerramientaDTO>> Leer_MIG_CatHerramienta()
        {
            throw new NotImplementedException();
        }

        public async Task<List<MIG_CatPaginaDTO>> Leer_MIG_CatPagina()
        {
            throw new NotImplementedException();
        }

        public async Task<List<MIG_CatRolDTO>> Leer_MIG_CatRol()
        {
            throw new NotImplementedException();
        }

        public async Task<List<GeoEstadosDTO>?> PRONAT_LeerGeography(PRONAT_CatRegionEntidadDTO? item)
        {
            var result = await _iMIG_Repository.PRONAT_LeerGeography(item);
            return result;
        }

        public async Task<bool> RegistroCat_PerfilAcademico(Cat_PerfilAcademicoDTO item)
        {
            try
            {
                var qry = await _iCat_PerfilAcademico.Consultar();
                var elementos = qry.ToList();

                // Verificar si ya existe un perfil con la misma descripción (comparación case-insensitive)
                bool existePerfil = elementos.Any(p =>
                    p.cDescPerfilAcademico.Equals(item.cDescPerfilAcademico, StringComparison.OrdinalIgnoreCase));

                if (existePerfil)
                {
                    // Puedes lanzar una excepción personalizada o retornar false
                    throw new InvalidOperationException($"El perfil académico '{item.cDescPerfilAcademico}' ya existe");
                    // return false;
                }

               
                Cat_PerfilAcademico regIn = new Cat_PerfilAcademico
                {
                    cDescPerfilAcademico = item.cDescPerfilAcademico,
                    bActivo = (bool)item.bActivo
                };

                await _iCat_PerfilAcademico.Crear(regIn);
                return true;
            }
            catch (InvalidOperationException)
            {
                throw; // Relanzamos excepciones de validación
            }
            catch (Exception ex)
            {
                // Log del error (puedes implementar un logger aquí)
                // Logger.Error($"Error al crear perfil académico: {ex.Message}", ex);
                throw new Exception("Ocurrió un error al intentar crear el perfil académico", ex);
            }
        }


        public async Task<bool> RegistroMIG_CatEstatusPage(MIG_CatEstatusPageDTO item)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> RegistroMIG_CatEstatusRol(MIG_CatEstatusRolDTO item)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> RegistroMIG_CatEstatusUsuarios(MIG_CatEstatusUsuariosDTO item)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> RegistroMIG_CatHerramienta(MIG_CatHerramientaDTO item)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> RegistroMIG_CatPagina(MIG_CatPaginaDTO item)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> RegistroMIG_CatRol(MIG_CatRolDTO item)
        {
            throw new NotImplementedException();
        }

    

        public async Task<MIG_EstatusPageDTO> VerificarEstatusBD_Page()
        {
            try
            {
                var qry = await _mIG_EstatusPage.Obtener(c => c.bActivo == true);
                return _mapper.Map<MIG_EstatusPageDTO>(qry);
            }
            catch
            {
                throw;
            }
        }
    }
}