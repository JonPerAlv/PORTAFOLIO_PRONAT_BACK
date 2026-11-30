using AutoMapper;
using PRONAT.BLL.Servicios.Contrato;
using PRONAT.DAL.Repositorios.Contrato;
using PRONAT.DTO;
using PRONAT.Model;
using PRONAT.Utility;

namespace PRONAT.BLL.Servicios
{
    public class AdminService : IAdminService
    {
        private readonly IGenericRepository<MIG_Usuarios> _usuariosRepo;
        private readonly IGenericRepository<V_UsuarioRolDetalle> _vUsuarioRolDetalleRepo;
        private readonly IGenericRepository<MIG_CatRol> _rolesRepo;
        private readonly IGenericRepository<V_MIG_RolPaginaPermisos> _permisosRepo;
        private readonly IGenericRepository<MIG_RolOperacion> _rolOperacionRepo;
        private readonly IGenericRepository<MIG_UsuariosAcceso> _usuariosAccesoRepo;
        private readonly IUsuariosRepository _usuariosRepository;
        private readonly IMapper _mapper;

        public AdminService(
            IGenericRepository<MIG_Usuarios> usuariosRepo,
            IGenericRepository<V_UsuarioRolDetalle> vUsuarioRolDetalleRepo,
            IGenericRepository<MIG_CatRol> rolesRepo,
            IGenericRepository<V_MIG_RolPaginaPermisos> permisosRepo,
            IGenericRepository<MIG_RolOperacion> rolOperacionRepo,
            IGenericRepository<MIG_UsuariosAcceso> usuariosAccesoRepo,
            IUsuariosRepository usuariosRepository,
            IMapper mapper)
        {
            _usuariosRepo = usuariosRepo;
            _vUsuarioRolDetalleRepo = vUsuarioRolDetalleRepo;
            _rolesRepo = rolesRepo;
            _permisosRepo = permisosRepo;
            _rolOperacionRepo = rolOperacionRepo;
            _usuariosAccesoRepo = usuariosAccesoRepo;
            _usuariosRepository = usuariosRepository;
            _mapper = mapper;
        }

        // ==================== GESTIÓN DE USUARIOS ====================

        public async Task<V_UsuarioRolDetalleDTO> ObtenerUsuarioDetallado(int iCveUsuario)
        {
            var usuario = await _vUsuarioRolDetalleRepo.Obtener(u => u.iCveUsuario == iCveUsuario);
            if (usuario == null)
                throw new TaskCanceledException($"Usuario con ID {iCveUsuario} no encontrado");

            return _mapper.Map<V_UsuarioRolDetalleDTO>(usuario);
        }

        public async Task<List<MIG_UsuariosListaDTO>> ObtenerListaUsuarios(MIG_UsuariosListaDTO? filtro)
        {
            var lista = await _usuariosRepository.ListaUsuarios(filtro ?? new MIG_UsuariosListaDTO());
            return _mapper.Map<List<MIG_UsuariosListaDTO>>(lista);
        }

        public async Task<bool> EditarUsuario(MIG_UsuariosDTO usuario)
        {
            var usuarioExistente = await _usuariosRepo.Obtener(u => u.iCveUsuario == usuario.iCveUsuario);
            if (usuarioExistente == null)
                throw new TaskCanceledException("Usuario no encontrado");

            // Actualizar solo campos permitidos
            usuarioExistente.cUsuario = usuario.cUsuario;
            usuarioExistente.cEmail = usuario.cEmail;
            usuarioExistente.iCveRol = usuario.iCveRol ?? usuarioExistente.iCveRol;
            usuarioExistente.iCveEntidadFederativa = usuario.iCveEntidadFederativa ?? usuarioExistente.iCveEntidadFederativa;
            usuarioExistente.iCveEstatus = usuario.iCveEstatus ?? usuarioExistente.iCveEstatus;
            usuarioExistente.dFechaUltimaActualizacion = DateTime.Now;

            return await _usuariosRepo.Editar(usuarioExistente);
        }

        public async Task<bool> CambiarPasswordAdmin(int iCveUsuario, string cNuevaPassword, int iCveUsuarioAdmin)
        {
            var usuario = await _usuariosRepo.Obtener(u => u.iCveUsuario == iCveUsuario);
            if (usuario == null)
                throw new TaskCanceledException("Usuario no encontrado");

            // Encriptar nueva contraseña
            usuario.cPassword = Encrypt.GetSHA256(cNuevaPassword);
            usuario.dFechaUltimaActualizacion = DateTime.Now;

            return await _usuariosRepo.Editar(usuario);
        }

        public async Task<bool> DeshabilitarUsuario(int iCveUsuario, int iCveUsuarioAdmin)
        {
            var usuario = await _usuariosRepo.Obtener(u => u.iCveUsuario == iCveUsuario);
            if (usuario == null)
                throw new TaskCanceledException("Usuario no encontrado");

            // Estatus 3 = Deshabilitado
            usuario.iCveEstatus = 3;
            usuario.dFechaUltimaActualizacion = DateTime.Now;

            return await _usuariosRepo.Editar(usuario);
        }

        public async Task<bool> HabilitarUsuario(int iCveUsuario, int iCveUsuarioAdmin)
        {
            var usuario = await _usuariosRepo.Obtener(u => u.iCveUsuario == iCveUsuario);
            if (usuario == null)
                throw new TaskCanceledException("Usuario no encontrado");

            // Estatus 1 = Activo
            usuario.iCveEstatus = 1;
            usuario.dFechaUltimaActualizacion = DateTime.Now;

            return await _usuariosRepo.Editar(usuario);
        }

        // ==================== GESTIÓN DE ROLES ====================

        public async Task<List<MIG_CatRolDTO>> ObtenerRoles()
        {
            var roles = await _rolesRepo.Consultar(r => r.iCveEstatus == 1);
            return _mapper.Map<List<MIG_CatRolDTO>>(roles.ToList());
        }

        public async Task<List<V_MIG_RolPaginaPermisosDTO>> ObtenerPermisosPorRol(int iCveRol)
        {
            var permisos = await _permisosRepo.Consultar(p => 
                p.iCveRol == iCveRol && 
                p.iCveEstatusRol == 1 &&
                p.bActivoHerramienta == true &&
                p.bActivoPagina == true);

            return _mapper.Map<List<V_MIG_RolPaginaPermisosDTO>>(permisos.ToList());
        }

        public async Task<bool> ActualizarPermiso(MIG_RolOperacionDTO permiso)
        {
            var permisoExistente = await _rolOperacionRepo.Obtener(p => 
                p.iCveRol == permiso.iCveRol && 
                p.iCvePagina == permiso.iCvePagina);

            if (permisoExistente == null)
            {
                // Crear nuevo permiso
                var nuevoPermiso = _mapper.Map<MIG_RolOperacion>(permiso);
                nuevoPermiso.dFechaUltimaActualizacion = DateTime.Now;
                await _rolOperacionRepo.Crear(nuevoPermiso);
                return true;
            }
            else
            {
                // Actualizar permiso existente
                permisoExistente.bAcceso = permiso.bAcceso;
                permisoExistente.bConsulta = permiso.bConsulta;
                permisoExistente.bRegistro = permiso.bRegistro;
                permisoExistente.bActualizacion = permiso.bActualizacion;
                permisoExistente.bObservaciones = permiso.bObservaciones;
                permisoExistente.bReportes = permiso.bReportes;
                permisoExistente.dFechaUltimaActualizacion = DateTime.Now;

                return await _rolOperacionRepo.Editar(permisoExistente);
            }
        }

        // ==================== ESTADÍSTICAS ====================

        public async Task<dynamic> ObtenerEstadisticasGenerales()
        {
            var totalUsuarios = await _usuariosRepo.Consultar();
            var usuariosActivos = totalUsuarios.Count(u => u.iCveEstatus == 1);
            var usuariosInactivos = totalUsuarios.Count(u => u.iCveEstatus == 2);
            var usuariosDeshabilitados = totalUsuarios.Count(u => u.iCveEstatus == 3);

            var roles = await _rolesRepo.Consultar();
            var totalRoles = roles.Count();

            return new
            {
                totalUsuarios = totalUsuarios.Count(),
                usuariosActivos,
                usuariosInactivos,
                usuariosDeshabilitados,
                totalRoles,
                fechaConsulta = DateTime.Now
            };
        }

        public async Task<List<MIG_UsuariosAccesoDTO>> ObtenerHistorialAccesos(int? iCveUsuario, int top = 50)
        {
            IQueryable<MIG_UsuariosAcceso> query;

            if (iCveUsuario.HasValue)
            {
                query = await _usuariosAccesoRepo.Consultar(a => a.iCveUsuario == iCveUsuario.Value);
            }
            else
            {
                query = await _usuariosAccesoRepo.Consultar();
            }

            var accesos = query
                .OrderByDescending(a => a.dFechaUltimoAcceso)
                .Take(top)
                .ToList();

            return _mapper.Map<List<MIG_UsuariosAccesoDTO>>(accesos);
        }
    }
}
